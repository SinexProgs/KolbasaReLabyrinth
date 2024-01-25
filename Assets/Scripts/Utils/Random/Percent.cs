using System;

namespace SinexProgs.Utils.Random
{
    [Serializable]
    public struct Percent
    {
        private const bool CallRandomOn0100Default = true;
        
        public float Value;

        public Percent(float percent) => Value = percent / 100f;
        public Percent(int percent)   => Value = percent / 100f;
        public Percent(int progress, int total)     => Value = (float)progress / total;
        public Percent(float progress, float total) => Value = progress / total;
        
        public void SetPercent(float percent) => Value = percent / 100f;
        public float GetPercent()             => Value * 100f;

        
        public bool RandomBool(bool callRandomOn0100 = CallRandomOn0100Default)
        {
            float dummy;
            switch (Value)
            {
                case <= 0f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return false;
                case >= 1f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return true;
                default:    return UnityEngine.Random.value < Value;
            }
        }
        public bool RandomBool(System.Random random)
        {
            return random.NextDouble() < Value;
        }

        public T RandomObject<T>(T pass, T fail, bool callRandomOn0100 = CallRandomOn0100Default)
        {
            float dummy;
            switch (Value)
            {
                case <= 0f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return fail;
                case >= 1f: if (callRandomOn0100) dummy = UnityEngine.Random.value; return pass;
                default:    return UnityEngine.Random.value < Value ? pass : fail;
            }
        }
        public T RandomObject<T>(System.Random random, T pass, T fail)
        {
            return random.NextDouble() < Value ? pass : fail;
        }

        #region Operators

        public static Percent operator +(Percent a, Percent b) => new(){Value = a.Value + b.Value};
        public static Percent operator -(Percent a, Percent b) => new(){Value = a.Value - b.Value};
        
        public static Percent operator *(Percent a, Percent b) => new(){Value = a.Value * b.Value};
        public static Percent operator /(Percent a, Percent b) => new(){Value = a.Value / b.Value};
        
        public static bool operator ==(Percent a, Percent b) => a.Value == b.Value;
        public static bool operator !=(Percent a, Percent b) => a.Value != b.Value;
        
        public static bool operator < (Percent a, Percent b) => a.Value <  b.Value;
        public static bool operator > (Percent a, Percent b) => a.Value <  b.Value;
        public static bool operator <=(Percent a, Percent b) => a.Value <= b.Value;
        public static bool operator >=(Percent a, Percent b) => a.Value <= b.Value;
        
        public bool Equals(Percent other)
        {
            return Value.Equals(other.Value);
        }
        public override bool Equals(object obj)
        {
            return obj is Percent other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
        
        #endregion
    }
}