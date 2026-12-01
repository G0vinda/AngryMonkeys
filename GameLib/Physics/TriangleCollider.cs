using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class TriangleCollider(Vector2 a, Vector2 b, Vector2 c) : PolygonCollider
{
    public override float InertiaFactor => _inertiaFactor;

    private readonly float _inertiaFactor = 1f / 36 * (PhysicsWorld.PixelToMeter(b - a).LengthSquared() +
                                                       PhysicsWorld.PixelToMeter(c - b).LengthSquared() +
                                                       PhysicsWorld.PixelToMeter(a - c).LengthSquared());
        
    public override Vector2[] GetCorners()
    {
        var rotatedA = Position + Vector2.Rotate(a, GameObject.Rotation);
        var rotatedB = Position + Vector2.Rotate(b, GameObject.Rotation);
        var rotatedC = Position + Vector2.Rotate(c, GameObject.Rotation);
        
        return [rotatedA, rotatedB, rotatedC];
    }
}