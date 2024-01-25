using UnityEngine;

namespace SinexProgs.Utils.Random
{
    public static class AdvRandom
    {
        private const bool CallRandomOn0100Default = true;
        
        public static bool GetBool(float probability = 0.5f, bool callRandomOn0100 = CallRandomOn0100Default)
        {
            float dummy;
            switch (probability)
            {
                case <= 0f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return false;
                case >= 1f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return true;
                default:    return UnityEngine.Random.value < probability;
            }
        }
        public static bool GetBool(System.Random random, float probability = 0.5f)
        {
            return random.NextDouble() < probability;
        }
        
        public static bool GetBool(byte probability = 128) => 
            UnityEngine.Random.Range(byte.MinValue, byte.MaxValue) < probability;

        public static bool GetBool(System.Random random, byte probability = 128) =>
            random.Next() % byte.MaxValue < probability;

        public static float Range(Vector2 range) => UnityEngine.Random.Range(range.x, range.y);
        public static int Range(Vector2Int range) => UnityEngine.Random.Range(range.x, range.y + 1);
        public static int RangeEx(Vector2Int range) => UnityEngine.Random.Range(range.x, range.y);

        public static float Range(System.Random random, Vector2 range) => (float)(random.NextDouble() * (range.y - range.x) + range.x);
        public static int Range(System.Random random, Vector2Int range) => random.Next(range.x, range.y + 1);
        public static int RangeEx(System.Random random, Vector2Int range) => random.Next(range.x, range.y);
    }
}