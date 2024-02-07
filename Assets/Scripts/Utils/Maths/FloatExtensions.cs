namespace SinexProgs.Utils.Maths
{
    public static class FloatExtensions
    {
        public static float Squared(this float f) => f * f;
        public static float Cubed(this float f) => f * f * f;
        
        public static bool IsNegative(this float f) => f < 0f;
        public static bool IsPositive(this float f) => f >= 0f;
    }
}