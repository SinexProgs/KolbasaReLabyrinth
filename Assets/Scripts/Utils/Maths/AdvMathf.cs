namespace SinexProgs.Utils.Maths
{
    public static class AdvMathf
    {
        #region Min

        public static float Min(float a, float b, float c)
        {
            float ab = a < b ? a : b;
            return    ab < c ? ab : c;
        }
        
        public static int Min(int a, int b, int c)
        {
            int ab = a < b ? a : b;
            return  ab < c ? ab : c;
        }
        
        public static float Min(float a, float b, float c, float d)
        {
            float ab = a < b ? a : b;
            float cd = c < d ? c : d;
            return   ab < cd ? ab : cd;
        }
        
        public static int Min(int a, int b, int c, int d)
        {
            int ab = a < b ? a : b;
            int cd = c < d ? c : d;
            return ab < cd ? ab : cd;
        }
        
        #endregion

        #region Max

        public static float Max(float a, float b, float c)
        {
            float ab = a > b ? a : b;
            return    ab > c ? ab : c;
        }
        
        public static int Max(int a, int b, int c)
        {
            int ab = a > b ? a : b;
            return  ab > c ? ab : c;
        }
        
        public static float Max(float a, float b, float c, float d)
        {
            float ab = a > b ? a : b;
            float cd = c > d ? c : d;
            return   ab > cd ? ab : cd;
        }
        
        public static int Max(int a, int b, int c, int d)
        {
            int ab = a > b ? a : b;
            int cd = c > d ? c : d;
            return ab > cd ? ab : cd;
        }

        #endregion

        public static int CeilDivision(int a, int b) => (a - 1) / b + 1;
    }
}