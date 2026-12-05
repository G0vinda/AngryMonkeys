using System;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class Contact
{
    public Vector2 Point { get; }
    public Collider IncidentCollider { get; }
    public Collider ReferenceCollider { get; }
    public Vector2 Normal { get; }
    public Vector2 Tangent { get; }
    public Vector2 RelativeVelocity { get; private set; }
    public float SeparatingVelocity { get; private set; }
    public float Elasticity { get; }
    public float StaticFriction { get; }
    public float DynamicFriction { get; }
    public float EffectiveMassN { get; }
    public float EffectiveMassT { get; }
    
    public float RPerpIncDotN { get; }
    public float RPerpRefDotN { get; }
    public float RPerpIncDotT { get; }
    public float RPerpRefDotT { get; }
    
    public float AccumulatedNormalImpulse { get; set; }
    public float AccumulatedTangentImpulse { get; set; }
    public float TargetSeparatingVelocity { get; }
    
    public float CollisionDepth { get; }
    
    private readonly Vector2 _rPerpInc;
    private readonly Vector2 _rPerpRef;

    private const float RestitutionThreshold = 0.5f;
    
    public Contact(Vector2 point, float collisionDepth, Vector2 normal, Collider incidentCollider, Collider referenceCollider)
    {
        Point = point;
        CollisionDepth = collisionDepth;
        Normal = normal;
        Tangent = new Vector2(normal.Y, -normal.X);
        IncidentCollider = incidentCollider;
        ReferenceCollider = referenceCollider; 
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) * 0.5f;
        StaticFriction = (referenceCollider.StaticFriction + incidentCollider.StaticFriction) * 0.5f;
        DynamicFriction = (referenceCollider.DynamicFriction + incidentCollider.DynamicFriction) * 0.5f;
        
        var rIncident = PhysicsWorld.PixelToMeter(Point - IncidentCollider.Position); 
        _rPerpInc = new Vector2(-rIncident.Y, rIncident.X);
        RPerpIncDotN = Vector2.Dot(_rPerpInc, Normal);
        RPerpIncDotT = Vector2.Dot(_rPerpInc, Tangent);
            
        var rReference = PhysicsWorld.PixelToMeter(Point - ReferenceCollider.Position);
        _rPerpRef = new Vector2(-rReference.Y, rReference.X);
        RPerpRefDotN = Vector2.Dot(_rPerpRef, Normal);
        RPerpRefDotT = Vector2.Dot(_rPerpRef, Tangent);
        
        var invertedMassSum = (incidentCollider.RigidBody?.InvertedMass ?? 0) + (referenceCollider.RigidBody?.InvertedMass ?? 0);
        var invertedInertiaSumN = (incidentCollider.RigidBody?.InvertedInertia * RPerpIncDotN * RPerpIncDotN ?? 0) +
                                  (referenceCollider.RigidBody?.InvertedInertia * RPerpRefDotN * RPerpRefDotN ?? 0);
        EffectiveMassN = 1 / (invertedMassSum + invertedInertiaSumN);
        
        var invertedInertiaSumT = (incidentCollider.RigidBody?.InvertedInertia * RPerpIncDotT * RPerpIncDotT ?? 0) +
                                 (referenceCollider.RigidBody?.InvertedInertia * RPerpRefDotT * RPerpRefDotT ?? 0);
        EffectiveMassT = 1 / (invertedMassSum + invertedInertiaSumT);

        CalculateVelocities();
        
        //TargetSeparatingVelocity = MathF.Max(0, -Elasticity * SeparatingVelocity);
        TargetSeparatingVelocity = SeparatingVelocity < -RestitutionThreshold
            ? -Elasticity * SeparatingVelocity
            : 0f;

        if (!PhysicsWorld.DoSeparatingVelocityDampening) 
            return;
        
        var incidentAcceleration = incidentCollider.RigidBody?.Acceleration ?? Vector2.Zero;
        var referenceAcceleration = referenceCollider.RigidBody?.Acceleration ?? Vector2.Zero;
        var relativeAcceleration = incidentAcceleration - referenceAcceleration;
        var separatingAcceleration = Vector2.Dot(relativeAcceleration, Normal);
        
        var acceleratedSeparatingVelocity = MathF.Min(0f, separatingAcceleration * PhysicsWorld.DeltaTime);
        TargetSeparatingVelocity = MathF.Max(0f, TargetSeparatingVelocity + Elasticity * acceleratedSeparatingVelocity);
    }

    public void CalculateVelocities()
    {
        var incidentVelocity = IncidentCollider.RigidBody?.Velocity ?? Vector2.Zero;
        var incidentAngularVelocity = IncidentCollider.RigidBody?.AngularVelocity ?? 0;
        var referenceVelocity = ReferenceCollider.RigidBody?.Velocity ?? Vector2.Zero;
        var referenceAngularVelocity = ReferenceCollider.RigidBody?.AngularVelocity ?? 0;
        
        RelativeVelocity = incidentVelocity + incidentAngularVelocity * _rPerpInc - 
                                (referenceVelocity + referenceAngularVelocity * _rPerpRef);
        SeparatingVelocity = Vector2.Dot(Normal, RelativeVelocity);
    }
}