using SinexProgs.Utils.Maths;
using UnityEngine;

namespace SinexProgs.Utils.Vector
{
    public static class VectorExtensions
    {
        public static float GetMinComponent(this Vector2 vector)  => Mathf.Min(vector.x, vector.y);
        public static int GetMinComponent(this Vector2Int vector) => Mathf.Min(vector.x, vector.y);
        public static float GetMinComponent(this Vector3 vector)  => AdvMathf.Min(vector.x, vector.y, vector.z);
        public static int GetMinComponent(this Vector3Int vector) => AdvMathf.Min(vector.x, vector.y, vector.z);
        public static float GetMinComponent(this Vector4 vector)  => AdvMathf.Min(vector.x, vector.y, vector.z, vector.w);
        
        public static float GetMaxComponent(this Vector2 vector)  => Mathf.Max(vector.x, vector.y);
        public static int GetMaxComponent(this Vector2Int vector) => Mathf.Max(vector.x, vector.y);
        public static float GetMaxComponent(this Vector3 vector)  => AdvMathf.Max(vector.x, vector.y, vector.z);
        public static int GetMaxComponent(this Vector3Int vector) => AdvMathf.Max(vector.x, vector.y, vector.z);
        public static float GetMaxComponent(this Vector4 vector)  => AdvMathf.Max(vector.x, vector.y, vector.z, vector.w);

        public static void SwapAxes(this Vector2 vector)
        {
            float tempX = vector.x;
            vector.x = vector.y;
            vector.y = tempX;
        }
        public static void SwapAxes(this Vector2Int vector)
        {
            int tempX = vector.x;
            vector.x = vector.y;
            vector.y = tempX;
        }

        public static Vector2 AxesSwapped(this Vector2 vector)       => new Vector2   (vector.y, vector.x);
        public static Vector2Int AxesSwapped(this Vector2Int vector) => new Vector2Int(vector.y, vector.x);
        
        public static void ClampManhattan(this Vector2Int vector, int maxLength)
        {
            if (vector.x > maxLength)  vector.x = maxLength;
            else if (vector.x < -maxLength) vector.x = -maxLength;
            if (vector.y > maxLength)  vector.y = maxLength;
            else if (vector.y < -maxLength) vector.y = -maxLength;
        }
        public static void ClampManhattan(this Vector3Int vector, int maxLength)
        {
            if (vector.x > maxLength)  vector.x = maxLength;
            else if (vector.x < -maxLength) vector.x = -maxLength;
            if (vector.y > maxLength)  vector.y = maxLength;
            else if (vector.y < -maxLength) vector.y = -maxLength;
            if (vector.z > maxLength)  vector.z = maxLength;
            else if (vector.z < -maxLength) vector.z = -maxLength;
        }
    }
}