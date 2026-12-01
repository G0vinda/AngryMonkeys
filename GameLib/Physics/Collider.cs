using System;
using GameLib.Engine;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// Abstract Components that represents the form of a GameObject.
/// Handles Collisions.
/// </summary>
public abstract class Collider : Component
{
    public RigidBody RigidBody { get; private set; }
    public float Elasticity { get; set; } = 0.1f;
    public byte CollisionLayer { get; set; } = 1;
    public byte CollisionMask { get; set; } = byte.MaxValue;
    public Vector2 Position => GameObject.Position;

    public abstract float InertiaFactor { get;  }
    
    public float StaticFriction { get; set; } = 0.5f;
    public float DynamicFriction { get; set; } = 0.5f;
    
    public abstract BoundingBox GetAABB();
    
    public Action<Collider> Collided;
    
    public void TriggerCollisionWith(Collider other) => Collided?.Invoke(other);

    public override void Connect(GameObject gameObject)
    {
        base.Connect(gameObject);
        RigidBody = GameObject.GetComponent<RigidBody>();
        PhysicsWorld.ActiveColliders.Add(this);
    }

    public override void Destroy()
    {
        PhysicsWorld.ActiveColliders.Remove(this);
    }
}