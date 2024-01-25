using System;
using SinexProgs.Utils.Maths;
using UnityEngine;

namespace SinexProgs.Utils.Vector
{
    public static class VectorUtils
    {
        public static Vector2 SwapAxes(Vector2 vector)       => new (vector.y, vector.x);
        public static Vector2Int SwapAxes(Vector2Int vector) => new (vector.y, vector.x);

        public static Vector2 Abs(Vector2 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y));
        public static Vector2Int Abs(Vector2Int vector) => new (Math.Abs(vector.x), Math.Abs(vector.y));
        public static Vector3 Abs(Vector3 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        public static Vector3Int Abs(Vector3Int vector) => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z));
        public static Vector4 Abs(Vector4 vector)       => new (Math.Abs(vector.x), Math.Abs(vector.y), Math.Abs(vector.z), Math.Abs(vector.w));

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