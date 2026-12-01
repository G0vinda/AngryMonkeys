namespace GameLib.Physics
{
    /// <summary>
    /// Struct that defines an Axis-Aligned BoundingBox by its axis minima and maxima.
    /// </summary>
    /// <param name="minX"></param>
    /// <param name="minY"></param>
    /// <param name="maxX"></param>
    /// <param name="maxY"></param>
    public readonly struct BoundingBox(float minX, float minY, float maxX, float maxY)
    {
        public readonly float MinX = minX;
        public readonly float MinY = minY;
        public readonly float MaxX = maxX;
        public readonly float MaxY = maxY;

        public bool OverlapsOnX(BoundingBox other) => !VectorUtils.AreRangesSeparate([MinX, MaxX], [other.MinX, other.MaxX]);
        public bool OverlapsOnY(BoundingBox other) => !VectorUtils.AreRangesSeparate([MinY, MaxY], [other.MinY, other.MaxY]); 
    }
}