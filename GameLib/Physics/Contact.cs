using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class Contact
{
    public Vector2 Point { get; }
    public Collider[] Colliders { get; private set; } = new Collider[2];
    public Vector2 Normal { get; private set; }
    public Vector2 Tangent { get; private set; }
    public Vector2 RelativeVelocity { get; set; }
    public float SeparatingVelocity { get; set; }
    public float Elasticity { get; private set; }
    public float StaticFriction { get; private set; }
    public float DynamicFriction { get; private set; }
    
    public Vector2 RPerpIncident { get; private set; }
    public Vector2 RPerpReference { get; private set; }

    public Contact(Vector2 point, Vector2 normal, Collider incidentCollider, Collider referenceCollider)
    {
        Point = point;
        Colliders[0] = incidentCollider;
        Colliders[1] = referenceCollider;
        Normal = normal; 
        Elasticity = (referenceCollider.Elasticity + incidentCollider.Elasticity) * 0.5f;
        StaticFriction = (referenceCollider.StaticFriction + incidentCollider.StaticFriction) * 0.5f;
        DynamicFriction = (referenceCollider.DynamicFriction + incidentCollider.DynamicFriction) * 0.5f;

        var rIncident = PhysicsWorld.PixelToMeter(point - incidentCollider.Position); 
        RPerpIncident = new Vector2(-rIncident.Y, rIncident.X);
        var rReference = PhysicsWorld.PixelToMeter(point - referenceCollider.Position);
        RPerpReference = new Vector2(-rReference.Y, rReference.X);
        
        CalculateVelocities();
        CalculateTangent();
    }

    public void CalculateVelocities()
    {
        var incidentVelocity = Colliders[0].RigidBody?.Velocity ?? Vector2.Zero;
        var incidentAngularVelocity = Colliders[0].RigidBody?.AngularVelocity ?? 0;
        var referenceVelocity = Colliders[1].RigidBody?.Velocity ?? Vector2.Zero;
        var referenceAngularVelocity = Colliders[1].RigidBody?.AngularVelocity ?? 0;
        RelativeVelocity = incidentVelocity + incidentAngularVelocity * RPerpIncident - (referenceVelocity + referenceAngularVelocity * RPerpReference);
        SeparatingVelocity = Vector2.Dot(Normal, RelativeVelocity);
    }

    public void CalculateTangent()
    {
        var tangentInput = RelativeVelocity - SeparatingVelocity * Normal;
        Tangent = tangentInput.LengthSquared() > float.Epsilon
            ? Vector2.Normalize(tangentInput)
            : Vector2.Zero;
    }
}