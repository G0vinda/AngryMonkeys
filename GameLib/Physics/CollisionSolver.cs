using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    public static void ResolveCollisions(List<Collider> activeColliders)
    {
        var contacts = CollisionDetection.FindCollisions(activeColliders);
        foreach (var contact in contacts)
        {
            if (contact.SeparatingVelocity > 0 )
                continue;
            
            contact.Colliders[0].TriggerCollisionWith(contact.Colliders[1]);
            contact.Colliders[1].TriggerCollisionWith(contact.Colliders[0]);
            ResolveContact(contact);
        }
    }

    private static void ResolveContact(Contact contact)
    {
        var incidentRigidbody = contact.Colliders[0].RigidBody;
        var referenceRigidbody = contact.Colliders[1].RigidBody;
        var invertedMassSum = (incidentRigidbody?.InvertedMass ?? 0) + (referenceRigidbody?.InvertedMass ?? 0);
        
        var rDotIncN = Vector2.Dot(contact.RPerpIncident, contact.Normal);
        var rDotRefN = Vector2.Dot(contact.RPerpReference, contact.Normal);
        
        var rDotIncT = Vector2.Dot(contact.RPerpIncident, contact.Tangent);
        var rDotRefT = Vector2.Dot(contact.RPerpReference, contact.Tangent);

        var invertedInertiaRDotIncN = 0f;
        var invertedInertiaRDotRefN = 0f;
        var invertedInertiaRDotIncT = 0f;
        var invertedInertiaRDotRefT = 0f;
        
        if (incidentRigidbody != null)
        {
            invertedInertiaRDotIncN = MathF.Pow(rDotIncN, 2) * incidentRigidbody.InvertedInertia;
            invertedInertiaRDotIncT = MathF.Pow(rDotIncT, 2) * incidentRigidbody.InvertedInertia;
        }
        if (referenceRigidbody != null)
        {
            invertedInertiaRDotRefN = MathF.Pow(rDotRefN, 2) * referenceRigidbody.InvertedInertia;
            invertedInertiaRDotRefT = MathF.Pow(rDotRefT, 2) * referenceRigidbody.InvertedInertia;
        }
        
        var impulseMagnitude = -(1 + contact.Elasticity) * contact.SeparatingVelocity /
                               (invertedMassSum + invertedInertiaRDotIncN + invertedInertiaRDotRefN);
        
        incidentRigidbody?.AddImpulse(contact.Normal, impulseMagnitude);
        referenceRigidbody?.AddImpulse(-contact.Normal, impulseMagnitude);
        
        incidentRigidbody?.AddRotationImpulse(impulseMagnitude * rDotIncN);
        referenceRigidbody?.AddRotationImpulse(-impulseMagnitude * rDotRefN);

        if (contact.Tangent.LengthSquared() <= float.Epsilon)
            return;
        
        var frictionImpulseMagnitude = - Vector2.Dot(contact.RelativeVelocity, contact.Tangent) / 
                                       (invertedMassSum + invertedInertiaRDotIncT + invertedInertiaRDotRefT);

        if (frictionImpulseMagnitude < impulseMagnitude * contact.StaticFriction)
        {
            frictionImpulseMagnitude = -impulseMagnitude * contact.DynamicFriction;
        }
        
        incidentRigidbody?.AddImpulse(contact.Tangent, frictionImpulseMagnitude);
        referenceRigidbody?.AddImpulse(-contact.Tangent, frictionImpulseMagnitude);
        incidentRigidbody?.AddRotationImpulse(frictionImpulseMagnitude * rDotIncT);
        referenceRigidbody?.AddRotationImpulse(-frictionImpulseMagnitude * rDotRefT);
    }
}