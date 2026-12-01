using System.Numerics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace GameLib.Physics;

public struct Edge 
{
    public Vector2[] Corners;
    public PolygonCollider Collider;
    public Vector2 Normal;

    public Edge(Vector2 corner1, Vector2 corner2)
    {
        Corners = new Vector2[2];
        Corners[0] = corner1;
        Corners[1] = corner2;
        var tangent = Vector2.Normalize(corner2 - corner1);
        Normal = new Vector2(tangent.Y, -tangent.X);
    }

    public Edge ClipToOtherEdge(Edge otherEdge)
    {
        var clippedEdge = new Edge(Corners[0], Corners[1]);
        
        var t0 = Vector2.Normalize(otherEdge.Corners[0] - otherEdge.Corners[1]);
        var offset0 = Vector2.Dot(otherEdge.Corners[0], t0);
        
        var t1 = Vector2.Normalize(otherEdge.Corners[1] - otherEdge.Corners[0]);
        var offset1 = Vector2.Dot(otherEdge.Corners[1], t1);

        for (var i = 0; i < 2; i++)
        {
            var cornerOnT0 = Vector2.Dot(Corners[i], t0);
            var cornerOnT1 = Vector2.Dot(Corners[i], t1);
            var otherCorner = Corners[(i + 1) % 2];
            if (cornerOnT0 > offset0)
            {
                var delta = cornerOnT0 - offset0;
                var otherCornerOnT0 = Vector2.Dot(otherCorner, t0);
                var deltaOther = otherCornerOnT0 - offset0; 
                clippedEdge.Corners[i] = Corners[i] + delta / (delta - deltaOther) * (otherCorner - Corners[i]);
            } 
            else if (cornerOnT1 > offset1)
            {
                var delta = cornerOnT1 - offset1;
                var otherCornerOnT1 = Vector2.Dot(otherCorner, t1);
                var deltaOther = otherCornerOnT1 - offset1;
                clippedEdge.Corners[i] = Corners[i] + delta / (delta - deltaOther) * (otherCorner - Corners[i]);
            }
        }
        
        return clippedEdge;
    }
}