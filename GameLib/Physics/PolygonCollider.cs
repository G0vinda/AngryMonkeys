using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// Abstract Components that represents the form of a GameObject.
/// Handles Collisions.
/// </summary>
public abstract class PolygonCollider : Collider
{
    public abstract Vector2[] GetCorners();

    public Edge[] GetEdges()
    {
        var corners = GetCorners();
        var edges = new Edge[corners.Length];
        for (var i = 0; i < corners.Length; i++)
        {
            edges[i] = new Edge(corners[i], corners[(i + 1) % corners.Length]);
        }
        return edges;
    }
    
    public override BoundingBox GetAABB()
    {
        var corners = GetCorners();
        var maxX = float.MinValue;
        var maxY = float.MinValue;
        var minX = float.MaxValue;
        var minY = float.MaxValue;

        foreach (var corner in corners)
        {
            maxX = Math.Max(corner.X, maxX);
            minX = Math.Min(corner.X, minX);
            maxY = Math.Max(corner.Y, maxY);
            minY = Math.Min(corner.Y, minY);
        }

        return new BoundingBox(minX, minY, maxX, maxY);
    }
}