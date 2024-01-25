using System;
using UnityEngine;

namespace SinexProgs.Utils.Random
{
    [Serializable]
    public struct BytePercent
    {
        private const float PercentToByte = byte.MaxValue / 100f;
        private const float ByteToPercent = 100f / byte.MaxValue;
        private const float ByteMaxValue = byte.MaxValue;
        private const float InvByteMaxValue = 1f / byte.MaxValue;
        
        public byte Value;
        
        public BytePercent(float percent)  => Value = (byte)(percent * PercentToByte);
        public BytePercent(int percent)    => Value = (byte)(percent * PercentToByte);
        public BytePercent(byte byteValue) => Value = byteValue;
        public BytePercent(float progress, float total) => Value = (byte)(progress / total * ByteMaxValue);
        public BytePercent(int progress, int total)     => Value = (byte)((float)progress / total * ByteMaxValue);
        public BytePercent(byte progress, byte total)   => Value = (byte)((float)progress / total * ByteMaxValue);
        
        public void SetPercent(float percent) => Value = (byte)(percent * PercentToByte);
        public float GetPercent()             => Value * ByteToPercent;

        public bool RandomBool() => UnityEngine.Random.Range(byte.MinValue, byte.MaxValue) < Value;
        public bool RandomBool(System.Random random) => random.Next() % byte.MaxValue < Value;

        public T RandomObject<T>(T pass, T fail)
        {
            return UnityEngine.Random.Range(byte.MinValue, byte.MaxValue) < Value ? pass : fail;
        }
        public T RandomObject<T>(System.Random random, T pass, T fail)
        {
            return random.Next() % byte.MaxValue < Value ? pass : fail;
        }

        #region Operators

        public static BytePercent operator +(BytePercent a, BytePercent b) => new((byte)(a.Value + b.Value));
        public static BytePercent operator -(BytePercent a, BytePercent b) => new((byte)(a.Value - b.Value));
        
        public static BytePercent operator *(BytePercent a, BytePercent b) => new((byte)(a.Value * (b.Value / ByteMaxValue)));
        public static BytePercent operator /(BytePercent a, BytePercent b) => new((byte)(a.Value / b.Value));

        public static explicit operator BytePercent(Percent percent) => new ((byte)(percent.Value * ByteMaxValue));
        public static explicit operator Percent(BytePercent percent) => new (){Value = percent.Value * InvByteMaxValue};
        
        public static bool operator ==(BytePercent a, BytePercent b) => a.Value == b.Value;
        public static bool operator !=(BytePercent a, BytePercent b) => a.Value != b.Value;
        
        public static bool operator < (BytePercent a, BytePercent b) => a.Value <  b.Value;
        public static bool operator > (BytePercent a, BytePercent b) => a.Value <  b.Value;
        public static bool operator <=(BytePercent a, BytePercent b) => a.Value <= b.Value;
        public static bool operator >=(BytePercent a, BytePercent b) => a.Value <= b.Value;
        
        public bool Equals(BytePercent other)
        {
            return Value.Equals(other.Value);
        }
        public override bool Equals(object obj)
        {
            return obj is BytePercent other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
        
        #endregion
    }
}