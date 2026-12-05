using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public static class CollisionSolver
{
    private const int SolverIterations = 8;
    
    public static void ResolveCollisions(List<Collider> activeColliders)
    {
        var contacts = CollisionDetection.FindCollisions(activeColliders);
        foreach (var contact in contacts)
        {
            contact.IncidentCollider.TriggerCollisionWith(contact.ReferenceCollider);
            contact.ReferenceCollider.TriggerCollisionWith(contact.IncidentCollider);
        }
        
        for (var i = 0; i < SolverIterations; i++)
        {
            foreach (var contact in contacts)
            {
                ResolveContact(contact);
            }
        }
    }

    private static void ResolveContact(Contact contact)
    {
        // Normal velocities
        contact.CalculateVelocities();
        
        var incrementalNormalImpulseMagnitude =
            (contact.TargetSeparatingVelocity - contact.SeparatingVelocity) * contact.EffectiveMassN;
        
        var oldNormalImpulse = contact.AccumulatedNormalImpulse;
        contact.AccumulatedNormalImpulse = MathF.Max(0f, oldNormalImpulse + incrementalNormalImpulseMagnitude);
        incrementalNormalImpulseMagnitude = contact.AccumulatedNormalImpulse - oldNormalImpulse;
        
        ApplyImpulse(contact, incrementalNormalImpulseMagnitude, contact.Normal, contact.RPerpIncDotN, contact.RPerpRefDotN);
        
        // Friction
        contact.CalculateVelocities(); // Chatty sagt es ist besser Friction nach einem Velocity Update zu machen (?)
        
        var incrementalTangentImpulseMagnitude = -Vector2.Dot(contact.RelativeVelocity, contact.Tangent) * contact.EffectiveMassT;
        
        var maxStaticFriction = contact.AccumulatedNormalImpulse * contact.StaticFriction;
        var maxDynamicFriction = contact.AccumulatedNormalImpulse * contact.DynamicFriction;

        var oldTangentImpulse = contact.AccumulatedTangentImpulse;
        var candidateTangentImpulseMagnitude = incrementalTangentImpulseMagnitude + oldTangentImpulse;

        if (MathF.Abs(candidateTangentImpulseMagnitude) <= maxStaticFriction) // could be unstable (?)
        {
            contact.AccumulatedTangentImpulse = candidateTangentImpulseMagnitude;
        }
        else
        {
            contact.AccumulatedTangentImpulse = Math.Clamp(
                candidateTangentImpulseMagnitude,
                -maxDynamicFriction, 
                maxDynamicFriction);    
        }
        
        incrementalTangentImpulseMagnitude = contact.AccumulatedTangentImpulse - oldTangentImpulse;
        
        ApplyImpulse(contact, incrementalTangentImpulseMagnitude, contact.Tangent, contact.RPerpIncDotT, contact.RPerpRefDotT);
        
        // Old way to determine what friction to use
        // if (tangentImpulseMagnitude < incrementalNormalImpulseMagnitude * contact.StaticFriction)
        // {
        //     tangentImpulseMagnitude = -incrementalNormalImpulseMagnitude * contact.DynamicFriction;
        // }
    }

    private static void ApplyImpulse(Contact contact, float magnitude, Vector2 dir, float rPerpIncDotDir, float rPerpRefDotDir)
    {
        var impulse = magnitude * dir;
        contact.IncidentCollider.RigidBody?.AddImpulse(impulse);
        contact.IncidentCollider.RigidBody?.AddRotationImpulse(magnitude * rPerpIncDotDir);
        contact.ReferenceCollider.RigidBody?.AddImpulse(-impulse);
        contact.ReferenceCollider.RigidBody?.AddRotationImpulse(-magnitude * rPerpRefDotDir);
    }
}