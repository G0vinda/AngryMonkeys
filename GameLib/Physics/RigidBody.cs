using GameLib.Engine;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// Component that represents a gameobjects physical presence in the world.
/// Does not define size or bounds of the object. 
/// Handles Mass and Force Application.
/// </summary>
/// <param name="mass"></param>
public class RigidBody(float mass) : Component
{
    public Vector2 Velocity { get; set; } = Vector2.Zero;
    public float AngularVelocity { get; set; }
    public Vector2 Force { get; private set; } = Vector2.Zero;
    public Vector2 Acceleration { get; private set; } = Vector2.Zero;
    public float AngularAcceleration { get; private set; }
    public float AngularDrag { get; private set; } = 3f;
    
    public float Mass { get; } = mass;
    public float InvertedMass { get; } = 1 / mass;
    public float Inertia { get; private set; }
    public float InvertedInertia { get; private set; } 

    public void Update(double deltaTime)
    {
        var fDeltaTime = (float)deltaTime;
        Acceleration = Force / Mass;

        AngularVelocity -= AngularDrag * AngularVelocity * fDeltaTime;
        GameObject.Position = PositionFromKinematicEquation(fDeltaTime);
        GameObject.Rotation = RotationFromKinematicEquation(fDeltaTime);
        Velocity += Acceleration * fDeltaTime;
        AngularVelocity += AngularAcceleration * fDeltaTime;
        
        Force = Vector2.Zero;
    }

    public void AddImpulse(Vector2 impulseDirection, float magnitude)
    {
        magnitude *= InvertedMass;
        Velocity += impulseDirection * magnitude;
    }

    public void AddImpulse(Vector2 impulse)
    {
        Velocity += impulse * InvertedMass;
    }

    public void AddForce(Vector2 forceDirection, float magnitude)
    {
        AddForce(forceDirection * magnitude);
    }

    public void AddRotationImpulse(float magnitude)
    {
        magnitude /= Inertia;
        AngularVelocity += magnitude;
    }

    private void AddForce(Vector2 newtonForce)
    {
        Force += newtonForce;
    }

    private Vector2 PositionFromKinematicEquation(float deltaTime)
    {
        var acceleratedMoveDistance = 0.5f * Acceleration * deltaTime * deltaTime;
        var velocityMoveDistance = Velocity * deltaTime;
        return PhysicsWorld.MeterToPixel(acceleratedMoveDistance + velocityMoveDistance) + GameObject.Position;
    }

    private float RotationFromKinematicEquation(float deltaTime)
    {
        var acceleratedRotateDistance = 0.5f * AngularAcceleration * deltaTime * deltaTime;
        var velocityRotateDistance = AngularVelocity * deltaTime;
        return acceleratedRotateDistance + velocityRotateDistance + GameObject.Rotation;
    }

    public override void Connect(GameObject gameObject)
    {
        PhysicsWorld.RigidBodies.Add(this);
        var collider = gameObject.GetComponent<Collider>();
        Inertia = collider.InertiaFactor * Mass;
        InvertedInertia = 1 / Inertia;
        base.Connect(gameObject);
    }

    public override void Destroy()
    {
        PhysicsWorld.RigidBodies.Remove(this);
    }
}