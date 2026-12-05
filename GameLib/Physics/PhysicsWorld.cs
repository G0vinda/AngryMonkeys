using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// The Core of the Physics Engine. Handles Collisions and updates RigidBodies every frame.
/// </summary>
public class PhysicsWorld()
{
    public static readonly List<Collider> ActiveColliders = [];
    public static readonly List<RigidBody> RigidBodies = [];
    
    private const float GravitationalAcceleration = 9.81f;
    public const float DeltaTime = 0.01666f;

    public const bool DoSeparatingVelocityDampening = true;
    public const float BaumgarteStabilizationFactor = 1f;
    public const int PgsIterations = 8;
    
    
    public void Update(double deltaTime)
    {
        var dt = (float)deltaTime;
        foreach (var g in RigidBodies)
        {
            g.AddForce(new Vector2(0, 1), g.Mass * GravitationalAcceleration);
            g.Update(dt);
        }
    
        CollisionSolver.ResolveCollisions(ActiveColliders);
    }

    public static float PixelToMeter(int pixels)
    {
        return pixels / 100f;
    }

    public static float PixelToMeter(float pixels)
    {
        return pixels / 100f;
    }

    public static int MeterToPixel(float meters)
    {
        return (int)(meters * 100f);
    }

    public static Vector2 MeterToPixel(Vector2 meters)
    {
        return new Vector2(
            x: MeterToPixel(meters.X),
            y: MeterToPixel(meters.Y)
            );
    }

    public static Vector2 PixelToMeter(Vector2 pixels)
    {
        return new Vector2(
            x: PixelToMeter(pixels.X),
            y: PixelToMeter(pixels.Y)
        );
    }
}
