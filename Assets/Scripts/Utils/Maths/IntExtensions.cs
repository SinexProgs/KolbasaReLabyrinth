namespace SinexProgs.Utils.Maths
{
    public static class IntExtensions
    {
        public static int Squared(this int i) => i * i;
        public static int Cubed(this int i) => i * i * i;

        public static bool IsNegative(this int i) => i < 0;
        public static bool IsPositive(this int i) => i >= 0;
    }
}