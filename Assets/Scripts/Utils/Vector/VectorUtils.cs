using System;
using SinexProgs.Utils.Maths;
using UnityEngine;

namespace SinexProgs.Utils.Vector
{
    public static class VectorUtils
    {
        public static Vector2 SwapAxes(Vector2 vector)       => new (vector.y, vector.x);
        public static Vector2Int SwapAxes(Vector2Int vector) => new (vector.y, vector.x);

        #region Sum Of Values

        public static float SumOfValues(Vector2 vector)  => vector.x + vector.y;
        public static int SumOfValues(Vector2Int vector) => vector.x + vector.y;
        public static float SumOfValues(Vector3 vector)  => vector.x + vector.y + vector.z;
        public static int SumOfValues(Vector3Int vector) => vector.x + vector.y + vector.z;
        public static float SumOfValues(Vector4 vector)  => vector.x + vector.y + vector.z + vector.w;

        #endregion
        
        #region Round, Floor, Ceil

        public static Vector2Int Round(Vector2 vector) => new((int)MathF.Round(vector.x), (int)MathF.Round(vector.y));
        public static Vector3Int Round(Vector3 vector) => new((int)MathF.Round(vector.x), (int)MathF.Round(vector.y), (int)MathF.Round(vector.z));
        public static Vector2Int Floor(Vector2 vector) => new((int)MathF.Floor(vector.x), (int)MathF.Floor(vector.y));
        public static Vector3Int Floor(Vector3 vector) => new((int)MathF.Floor(vector.x), (int)MathF.Floor(vector.y), (int)MathF.Floor(vector.z));
        public static Vector2Int Ceiling(Vector2 vector) => new((int)MathF.Ceiling(vector.x), (int)MathF.Ceiling(vector.y));
        public static Vector3Int Ceiling(Vector3 vector) => new((int)MathF.Ceiling(vector.x), (int)MathF.Ceiling(vector.y), (int)MathF.Ceiling(vector.z));

        #endregion
        
        #region Abs
        
        public static Vector2 Abs(Vector2 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y));
        public static Vector2Int Abs(Vector2Int vector) => new (Math.Abs(vector.x), Math.Abs(vector.y));
        public static Vector3 Abs(Vector3 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        public static Vector3Int Abs(Vector3Int vector) => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        public static Vector4 Abs(Vector4 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z), Math.Abs(vector.w));
        
        #endregion

        #region SqrDistance

        public static float SqrDistance(Vector2 a, Vector2 b)
        {
            float diffX = a.x - b.x, diffY = a.y - b.y;
            return diffX.Squared() + diffY.Squared();
        }
        public static int SqrDistance(Vector2Int a, Vector2Int b)
        {
            int diffX = a.x - b.x, diffY = a.y - b.y;
            return diffX.Squared() + diffY.Squared();
        }
        public static float SqrDistance(Vector3 a, Vector3 b)
        {
            float diffX = a.x - b.x, diffY = a.y - b.y, diffZ = a.z - b.z;
            return diffX.Squared() + diffY.Squared() + diffZ.Squared();
        }
        public static int SqrDistance(Vector3Int a, Vector3Int b)
        {
            int diffX = a.x - b.x, diffY = a.y - b.y, diffZ = a.z - b.z;
            return diffX.Squared() + diffY.Squared() + diffZ.Squared();
        }
        public static float SqrDistance(Vector4 a, Vector4 b)
        {
            float diffX = a.x - b.x, diffY = a.y - b.y, diffZ = a.z - b.z, diffW = a.w - b.w;
            return diffX.Squared() + diffY.Squared() + diffZ.Squared() + diffW.Squared();
        }

        #endregion
    }
}