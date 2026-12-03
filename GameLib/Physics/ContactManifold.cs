using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class ContactManifold
{
    public Vector2[] Points { get; private set; } = new Vector2[2];
    public Collider[] Colliders { get; private set; } = new Collider[2];
    public Vector2 Normal { get; private set; }
    public Vector2 Tangent { get; private set; }
    public Vector2[] Tangents { get; private set; } = new Vector2[2];
    public Vector2 RelativeVelocity { get; set; }
    public Vector2[] RelativeVelocities { get; private set; } = new Vector2[2];
    public float SeparatingVelocity { get; set; }
    public float[] SeparatingVelocities { get; private set; } = new float[2];
    public float Elasticity { get; private set; }
    public float StaticFriction { get; private set; }
    public float DynamicFriction { get; private set; }
    
    public Vector2 RPerpIncident { get; private set; }
    public Vector2[] RPerpIncidents { get; private set; } = new Vector2[2];
    public Vector2 RPerpReference { get; private set; }
    public Vector2[] RPerpReferences { get; private set; } = new Vector2[2];
    
    public int NumberOfContacts { get; private set; }

    public ContactManifold(Vector2 point, Vector2 normal, Collider incidentCollider, Collider referenceCollider)
    {
        NumberOfContacts = 1;
        Points[0] = point;
        Colliders[0] = incidentCollider;
        Colliders[1] = referenceCollider;
        Normal = normal; 
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) * 0.5f;
        StaticFriction = (referenceCollider.StaticFriction + incidentCollider.StaticFriction) * 0.5f;
        DynamicFriction = (referenceCollider.DynamicFriction + incidentCollider.DynamicFriction) * 0.5f;

        var rIncident = PhysicsWorld.PixelToMeter(point - incidentCollider.Position); 
        RPerpIncidents[0] = new Vector2(-rIncident.Y, rIncident.X);
        var rReference = PhysicsWorld.PixelToMeter(point - referenceCollider.Position);
        RPerpReferences[0] = new Vector2(-rReference.Y, rReference.X);
        
        CalculateVelocities();
        CalculateTangent();
    }

    public ContactManifold(List<Vector2> points, Vector2 normal, Collider incidentCollider, Collider referenceCollider)
    {
        NumberOfContacts = 2;
        Points = [.. points];
        Colliders[0] = incidentCollider;
        Colliders[1] = referenceCollider;
        Normal = normal; 
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) * 0.5f;
        StaticFriction = (referenceCollider.StaticFriction + incidentCollider.StaticFriction) * 0.5f;
        DynamicFriction = (referenceCollider.DynamicFriction + incidentCollider.DynamicFriction) * 0.5f;

        for (var i = 0; i < NumberOfContacts; i++)
        {
            var rIncident = PhysicsWorld.PixelToMeter(Points[i] - incidentCollider.Position); 
            RPerpIncidents[i] = new Vector2(-rIncident.Y, rIncident.X);
            var rReference = PhysicsWorld.PixelToMeter(Points[i] - referenceCollider.Position);
            RPerpReferences[i] = new Vector2(-rReference.Y, rReference.X);
        }
        
        CalculateVelocities();
        CalculateTangent();
    }

    public void CalculateVelocities()
    {
        var incidentVelocity = Colliders[0].RigidBody?.Velocity ?? Vector2.Zero;
        var incidentAngularVelocity = Colliders[0].RigidBody?.AngularVelocity ?? 0;
        var referenceVelocity = Colliders[1].RigidBody?.Velocity ?? Vector2.Zero;
        var referenceAngularVelocity = Colliders[1].RigidBody?.AngularVelocity ?? 0;
        for (var i = 0; i < NumberOfContacts; i++)
        {
            RelativeVelocities[i] = incidentVelocity + incidentAngularVelocity * RPerpIncidents[i] - 
                                    (referenceVelocity + referenceAngularVelocity * RPerpReferences[i]);
            SeparatingVelocities[i] = Vector2.Dot(Normal, RelativeVelocities[i]);
        }
    }

    public void CalculateTangent()
    {
        for (var i = 0; i < NumberOfContacts; i++)
        {
            //TODO FACT CHECK OB ANGULAR HIER WIRKLICH MIT REINSPIELEN SOLLTE
            var tangentInput = RelativeVelocities[i] - SeparatingVelocities[i] * Normal;
            Tangents[i] = tangentInput.LengthSquared() > float.Epsilon
                ? Vector2.Normalize(tangentInput)
                : Vector2.Zero;
        }
        
    }
}