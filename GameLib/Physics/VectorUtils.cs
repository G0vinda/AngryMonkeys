using System;
using Microsoft.Xna.Framework;

namespace GameLib.Physics
{
    /// <summary>
    /// Utils Class for Mathematical Equations relating to Vectors.
    /// </summary>
    public static class VectorUtils
    {
        public static bool AreRangesSeparate(float[] rangeA, float[] rangeB)
        {
            return rangeA[1] < rangeB[0] || rangeA[0] > rangeB[1];
        }
    }
}