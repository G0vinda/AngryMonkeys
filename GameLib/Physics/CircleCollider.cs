namespace GameLib.Physics;

public class CircleCollider(float radius) : Collider
{
    public float Radius { get; } = radius;

    public override float InertiaFactor => _inertiaFactor;

    private readonly float _inertiaFactor = 1f / 2 * PhysicsWorld.PixelToMeter(radius) * PhysicsWorld.PixelToMeter(radius);

    public override BoundingBox GetAABB()
    {
        var maxX = Position.X + Radius;
        var maxY = Position.Y + Radius;
        var minX = Position.X - Radius;
        var minY = Position.Y - Radius;
        
        return new BoundingBox(minX, minY, maxX, maxY);
    }
}
