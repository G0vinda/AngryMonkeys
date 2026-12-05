using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace GameLib.Physics;

/// <summary>
/// Detects Collisions amongst a set of Colliders
/// </summary>
public static class CollisionDetection
{
    public static List<Contact> FindCollisions(List<Collider> activeColliders)
    {
        var broadCollisionPairs = FindBroadCollisionPairs(activeColliders);

        var contacts = new List<Contact>();
        foreach (var broadCollisionPair in broadCollisionPairs)
        {
            if (TryFindNarrowCollisionContacts(broadCollisionPair.a, broadCollisionPair.b, out var contactManifold))
            {
                if (contactManifold.ContactA != null)
                    contacts.Add(contactManifold.ContactA);
                if (contactManifold.ContactB != null)
                    contacts.Add(contactManifold.ContactB);
            }
        }

        return contacts;
    }

    private static List<(Collider a, Collider b)> FindBroadCollisionPairs(List<Collider> activeColliders)
    {
        var collidersSortedByY = activeColliders.OrderBy(collider => collider.GetAABB().MinY).ToArray();
        var collisionPairs = new List<(Collider a, Collider b)>();
        
        for (var i = 0; i < collidersSortedByY.Length - 1; i++)
        {
            var a = collidersSortedByY[i];
            for (var j = i + 1; j < collidersSortedByY.Length; j++)
            {
                var b = collidersSortedByY[j];
                if (a.RigidBody == null && b.RigidBody == null)
                    continue;

                if ((a.CollisionLayer & b.CollisionMask) == 0 || (a.CollisionMask & b.CollisionLayer) == 0)
                    continue;
                
                if (b.GetAABB().MinY < a.GetAABB().MaxY)
                {
                    if (b.GetAABB().MinX < a.GetAABB().MaxX && b.GetAABB().MaxX > a.GetAABB().MinX)
                        collisionPairs.Add((a, b));
                }
                else
                {
                    break;
                }
            }
        }
        
        return collisionPairs;
    }

    private static bool TryFindNarrowCollisionContacts(Collider a, Collider b, out ContactManifold contacts)
    {
        var foundContact = (a, b) switch
        {
            (CircleCollider colA, CircleCollider colB) => FindNarrowCollisionContactCircleCircle(colA, colB),
            (CircleCollider colA, PolygonCollider colB) => FindNarrowCollisionContactCirclePolygon(colA, colB),
            (PolygonCollider colA, CircleCollider colB) => FindNarrowCollisionContactCirclePolygon(colB, colA),
            (PolygonCollider colA, PolygonCollider colB) => FindNarrowCollisionContactPolygonPolygon(colA, colB),
            _ => throw new ArgumentException(
                $"There is not FindNarrowCollisionContact method for {a.GetType().Name}, {b.GetType().Name}!")
        };

        if (foundContact.HasValue)
        {
            contacts = foundContact.Value;
            return true;
        }

        contacts = default;
        return false;
    }

    private static ContactManifold? FindNarrowCollisionContactCircleCircle(CircleCollider circleA, CircleCollider circleB)
    {
        var radSum = circleA.Radius + circleB.Radius;
        var distance = Vector2.Distance(circleA.Position, circleB.Position);
        var collisionDepth = radSum - distance;
        if (collisionDepth < 0) 
            return null;
        
        var normal = Vector2.Normalize(circleA.Position - circleB.Position);
        var contactPoint = circleB.Position + normal * circleB.Radius;
        var contact = new Contact(contactPoint, collisionDepth, normal, circleA, circleB);
        return new ContactManifold(contact);
    }

    private static ContactManifold? FindNarrowCollisionContactCirclePolygon(CircleCollider circle, PolygonCollider polygon)
    {
        Collider referenceCollider = polygon;
        Collider incidentCollider = circle;
        var contactPoint = new Vector2();
        var minCollisionDepth = float.MaxValue;
        var mtv = Vector2.Zero;
        
        var polygonCorners = polygon.GetCorners();
        var polygonEdges = polygon.GetEdges();
        for (var i = 0; i < polygonEdges.Length; i++)
        {
            var edge = polygonEdges[i];
            var maxPolygon = Vector2.Dot(edge.Normal, polygonCorners[i]);
            var minCircle = Vector2.Dot(edge.Normal, circle.Position) - circle.Radius;
            var collisionDepth = maxPolygon - minCircle;
            if (collisionDepth < 0)
                return null;

            if (collisionDepth < minCollisionDepth)
            {
                minCollisionDepth = collisionDepth;
                mtv = edge.Normal;
                contactPoint = circle.Position - edge.Normal * collisionDepth;
            }
        }

        var closestCornerToCircle = polygonCorners.MinBy(corner => Vector2.DistanceSquared(corner, circle.Position));
        var circleNormal = Vector2.Normalize(closestCornerToCircle - circle.Position);
        var maxCircle = Vector2.Dot(circleNormal, circle.Position) + circle.Radius;
        var minPolygon = Vector2.Dot(circleNormal, closestCornerToCircle);
        var circleCollisionDepth = maxCircle - minPolygon;

        if (circleCollisionDepth >= 0 && circleCollisionDepth < minCollisionDepth)
        {
            mtv = circleNormal;
            referenceCollider = circle;
            incidentCollider = polygon;
            contactPoint = closestCornerToCircle;
            minCollisionDepth = circleCollisionDepth;
        }

        var contact = new Contact(contactPoint, minCollisionDepth, mtv, incidentCollider, referenceCollider);
        return new ContactManifold(contact);
    }

    private static ContactManifold? FindNarrowCollisionContactPolygonPolygon(PolygonCollider polygonA, PolygonCollider polygonB)
    {
        PolygonCollider referenceCollider = null;
        PolygonCollider incidentCollider = null;
        var referenceEdge = new Edge();
        var minCollisionDepth = float.MaxValue;
        var mtv = Vector2.Zero;
        
        var aCorners = polygonA.GetCorners();
        var bCorners = polygonB.GetCorners();
        var aEdges = polygonA.GetEdges();
        var bEdges = polygonB.GetEdges();
        
        for (var i = 0; i < aEdges.Length; i++)
        {
            var edge = aEdges[i];
            var maxA = Vector2.Dot(edge.Normal, aCorners[i]);
            var minB = GetMinOnAxis(edge.Normal, bCorners);
            var collisionDepth = maxA - minB;
            if (collisionDepth < 0)
                return null;

            if (collisionDepth < minCollisionDepth)
            {
                minCollisionDepth = collisionDepth;
                mtv = edge.Normal;
                referenceEdge = edge;
                referenceCollider = polygonA;
                incidentCollider = polygonB;
            }
        }

        for (var i = 0; i < bEdges.Length; i++)
        {
            var edge = bEdges[i];
            var maxB = Vector2.Dot(edge.Normal, bCorners[i]);
            var minA = GetMinOnAxis(edge.Normal, aCorners);
            var collisionDepth = maxB - minA;
            if (collisionDepth < 0)
                return null;
            
            if (collisionDepth < minCollisionDepth)
            {
                minCollisionDepth = collisionDepth;
                mtv = edge.Normal;
                referenceEdge = edge;
                referenceCollider = polygonB;
                incidentCollider = polygonA;
            }
        }

        var incidentEdges = incidentCollider!.GetEdges();
        var incidentCollisionEdge = incidentEdges.MinBy(e => Vector2.Dot(e.Normal, mtv));
        var clippedIncidentEdge = incidentCollisionEdge.ClipToOtherEdge(referenceEdge);
        var referencePoint = Vector2.Dot(referenceEdge.Corners[0], mtv);
        var contacts = new List<Contact>();
        for (var i = 0; i < 2; i++)
        {
            var incidentPoint = Vector2.Dot(clippedIncidentEdge.Corners[i], mtv);
            var collisionDepth = referencePoint - incidentPoint;
            if (collisionDepth >= 0)
            {
                var contactPoint = clippedIncidentEdge.Corners[i];
                contacts.Add(new Contact(contactPoint, collisionDepth, mtv, incidentCollider, referenceCollider));
            }
        }

        ContactManifold? contactManifold = contacts.Count switch
        {
            2 => new ContactManifold(contacts[0], contacts[1]),
            1 => new ContactManifold(contacts[0]),
            0 => throw new Exception("No contact points found"),
            _ => null
        };

        return contactManifold;
    }

    private static float GetMinOnAxis(Vector2 axis, Vector2[] coordinates)
    {
        var minDotProduct = float.MaxValue;

        foreach (var coordinate in coordinates)
        {
            var dotProduct = Vector2.Dot(axis, coordinate);
            if (dotProduct < minDotProduct)
            {
                minDotProduct = dotProduct;
            }
        }
        return minDotProduct;
    }
}