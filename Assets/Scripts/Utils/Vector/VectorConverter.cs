using System;
using UnityEngine;

namespace SinexProgs.Utils.Vector
{
    public enum Vec2Comp { X, Y, Value, Zero }
    public enum Vec3Comp { X, Y, Z, Value, Zero }
    public static class VectorConverter
    {

        public static Vector3 ToVector3(this Vector2 vector,
                                        Vec2Comp x = Vec2Comp.X,
                                        Vec2Comp y = Vec2Comp.Zero,
                                        Vec2Comp z = Vec2Comp.Y,
                                        float value = 0f)
        {
            Vector3 result = Vector3.zero;
            switch (x)
            {
                case Vec2Comp.X:     result.x = vector.x; break;
                case Vec2Comp.Y:     result.x = vector.y; break;
                case Vec2Comp.Value: result.x = value;    break;
            }
            switch (y)
            {
                case Vec2Comp.X:     result.y = vector.x; break;
                case Vec2Comp.Y:     result.y = vector.y; break;
                case Vec2Comp.Value: result.y = value;    break;
            }
            switch (z)
            {
                case Vec2Comp.X:     result.z = vector.x; break;
                case Vec2Comp.Y:     result.z = vector.y; break;
                case Vec2Comp.Value: result.z = value;    break;
            }

            return result;
        }
        public static Vector3Int ToVector3Int(this Vector2Int vector,
                                        Vec2Comp x = Vec2Comp.X,
                                        Vec2Comp y = Vec2Comp.Zero,
                                        Vec2Comp z = Vec2Comp.Y,
                                        int value = 0)
        {
            Vector3Int result = Vector3Int.zero;
            switch (x)
            {
                case Vec2Comp.X:     result.x = vector.x; break;
                case Vec2Comp.Y:     result.x = vector.y; break;
                case Vec2Comp.Value: result.x = value;    break;
            }
            switch (y)
            {
                case Vec2Comp.X:     result.y = vector.x; break;
                case Vec2Comp.Y:     result.y = vector.y; break;
                case Vec2Comp.Value: result.y = value;    break;
            }
            switch (z)
            {
                case Vec2Comp.X:     result.z = vector.x; break;
                case Vec2Comp.Y:     result.z = vector.y; break;
                case Vec2Comp.Value: result.z = value;    break;
            }

            return result;
        }

        public static Vector2 ToVector2(this Vector3 vector,
                                        Vec3Comp x = Vec3Comp.X,
                                        Vec3Comp y = Vec3Comp.Y,
                                        float value = 0f)
        {
            Vector2 result = Vector2.zero;
            switch (x)
            {
                case Vec3Comp.X:     result.x = vector.x; break;
                case Vec3Comp.Y:     result.x = vector.y; break;
                case Vec3Comp.Z:     result.x = vector.z; break;
                case Vec3Comp.Value: result.x = value;    break;
            }
            switch (y)
            {
                case Vec3Comp.X:     result.y = vector.x; break;
                case Vec3Comp.Y:     result.y = vector.y; break;
                case Vec3Comp.Z:     result.y = vector.z; break;
                case Vec3Comp.Value: result.y = value;    break;
            }

            return result;
        }
        public static Vector2Int ToVector2Int(this Vector3Int vector,
                                        Vec3Comp x = Vec3Comp.X,
                                        Vec3Comp y = Vec3Comp.Y,
                                        int value = 0)
        {
            Vector2Int result = Vector2Int.zero;
            switch (x)
            {
                case Vec3Comp.X:     result.x = vector.x; break;
                case Vec3Comp.Y:     result.x = vector.y; break;
                case Vec3Comp.Z:     result.x = vector.z; break;
                case Vec3Comp.Value: result.x = value;    break;
            }
            switch (y)
            {
                case Vec3Comp.X:     result.y = vector.x; break;
                case Vec3Comp.Y:     result.y = vector.y; break;
                case Vec3Comp.Z:     result.y = vector.z; break;
                case Vec3Comp.Value: result.y = value;    break;
            }

            return result;
        }
    }
}