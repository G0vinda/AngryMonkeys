using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    public static void ResolveCollisions(List<Collider> activeColliders)
    {
        var contactManifolds = CollisionDetection.FindCollisions(activeColliders);
        foreach (var contactManifold in contactManifolds)
        {
            contactManifold.Colliders[0].TriggerCollisionWith(contactManifold.Colliders[1]);
            contactManifold.Colliders[1].TriggerCollisionWith(contactManifold.Colliders[0]);
            ResolveContactManifold(contactManifold);
        }
    }

    private static void ResolveContactManifold(ContactManifold contactManifold)
    {
        var incidentRigidbody = contactManifold.Colliders[0].RigidBody;
        var referenceRigidbody = contactManifold.Colliders[1].RigidBody;
        var inverseMassSum = (incidentRigidbody?.InvertedMass ?? 0) + (referenceRigidbody?.InvertedMass ?? 0);

        var incNormalImpulsesLinear = new Vector2[2];
        var refNormalImpulsesLinear = new Vector2[2];
        var incNormalImpulsesAngular = new float[2];
        var refNormalImpulsesAngular = new float[2];
        
        var incTangentImpulsesLinear = new Vector2[2];
        var refTangentImpulsesLinear = new Vector2[2];
        var incTangentImpulsesAngular = new float[2];
        var refTangentImpulsesAngular = new float[2];
        
        for (var i = 0; i < contactManifold.NumberOfContacts; i++)
        {
            if (contactManifold.SeparatingVelocities[i] > 0)
                continue;
            
            var rPerpIncDotN = Vector2.Dot(contactManifold.RPerpIncidents[i], contactManifold.Normal);
            var rPerpRefDotN = Vector2.Dot(contactManifold.RPerpReferences[i], contactManifold.Normal);


            var inverseInertiaIncidentN = MathF.Pow(rPerpIncDotN, 2) * incidentRigidbody?.InvertedInertia ?? 0;
            var inverseInertiaReferenceN = MathF.Pow(rPerpRefDotN, 2) * referenceRigidbody?.InvertedInertia ?? 0;
            var inverseInertiaSumN = inverseInertiaIncidentN + inverseInertiaReferenceN;

            var normalImpulseMagnitude = -(1 + contactManifold.Elasticity) * contactManifold.SeparatingVelocities[i] /
                                         (inverseMassSum + inverseInertiaSumN);

            incNormalImpulsesLinear[i] = contactManifold.Normal * normalImpulseMagnitude;
            refNormalImpulsesLinear[i] = -contactManifold.Normal * normalImpulseMagnitude;
            incNormalImpulsesAngular[i] = normalImpulseMagnitude * rPerpIncDotN;
            refNormalImpulsesAngular[i] = -normalImpulseMagnitude * rPerpRefDotN;

            if (contactManifold.Tangents[i].LengthSquared() <= float.Epsilon)
            {
                continue;
            }
            
            var rPerpIncDotT = Vector2.Dot(contactManifold.RPerpIncidents[i], contactManifold.Tangents[i]);
            var rPerpRefDotT = Vector2.Dot(contactManifold.RPerpReferences[i], contactManifold.Tangents[i]);
            
            var inverseInertiaIncidentT = MathF.Pow(rPerpIncDotT, 2) * incidentRigidbody?.InvertedInertia ?? 0;
            var inverseInertiaReferenceT = MathF.Pow(rPerpRefDotT, 2) * referenceRigidbody?.InvertedInertia ?? 0;
            var inverseInertiaSumT = inverseInertiaIncidentT + inverseInertiaReferenceT;
            
            var tangentImpulseMagnitude = -Vector2.Dot(contactManifold.RelativeVelocities[i], contactManifold.Tangents[i]) /
                                           (inverseMassSum + inverseInertiaSumT);

            if (tangentImpulseMagnitude < normalImpulseMagnitude * contactManifold.StaticFriction)
            {
                tangentImpulseMagnitude = -normalImpulseMagnitude * contactManifold.DynamicFriction;
            }

            incTangentImpulsesLinear[i] = contactManifold.Tangents[i] * tangentImpulseMagnitude;
            refTangentImpulsesLinear[i] = -contactManifold.Tangents[i] * tangentImpulseMagnitude;
            incTangentImpulsesAngular[i] = tangentImpulseMagnitude * rPerpIncDotT;
            refTangentImpulsesAngular[i] = -tangentImpulseMagnitude * rPerpRefDotT;
        }


        //Habe diesen Aufbau gewählt, damit man gut debuggen kann.
        //Bei einem gerade fallenden Objekt mit symmetrischen Kontaktpunkte sollte sich so der RotationImpulse auscanceln
        for (var i = 0; i < contactManifold.NumberOfContacts; i++)
        {
            incidentRigidbody?.AddImpulse(incNormalImpulsesLinear[i] + incTangentImpulsesLinear[i]);
            incidentRigidbody?.AddRotationImpulse(incNormalImpulsesAngular[i] + incTangentImpulsesAngular[i]);

            referenceRigidbody?.AddImpulse(refNormalImpulsesLinear[i] + refTangentImpulsesLinear[i]);
            referenceRigidbody?.AddRotationImpulse(refNormalImpulsesAngular[i] + refTangentImpulsesAngular[i]);
        }
    }
}