using System;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public class BoxCollider(float width, float height) : PolygonCollider
{
    public float Width { get; private set; } = width;
    public float Height { get; private set; } = height;

    public override float InertiaFactor => _inertiaFactor;

    private readonly float _inertiaFactor = 1f / 12 *
                                            (PhysicsWorld.PixelToMeter(width) * PhysicsWorld.PixelToMeter(width) +
                                             PhysicsWorld.PixelToMeter(height) * PhysicsWorld.PixelToMeter(height));
    
    public override Vector2[] GetCorners()
    {
        var rotatedRight = Vector2.UnitX;
        rotatedRight.Rotate(GameObject.Rotation);

        var rotatedDown = Vector2.UnitY;
        rotatedDown.Rotate(GameObject.Rotation);

        var halfWidth = Width / 2;
        var halfHeight = Height / 2;

        var northCorner = Position - halfWidth * rotatedRight - halfHeight * rotatedDown;
        var eastCorner = Position + halfWidth * rotatedRight - halfHeight * rotatedDown;
        var southCorner = Position + halfWidth * rotatedRight + halfHeight * rotatedDown;
        var westCorner = Position - halfWidth * rotatedRight + halfHeight * rotatedDown;

        return [northCorner, eastCorner, southCorner, westCorner];
    }
}
