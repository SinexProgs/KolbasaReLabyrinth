using System;
using SinexProgs.Utils.Vector;
using UnityEngine;

namespace KRL.Core.MazeGen.Enums
{
    public enum Direction : byte
    {
        Right,
        Up,
        Down,
        Left
    }

    public static class DirectionExtensions
    {
        public static Direction GetOppositeDir(this Direction dir) => 3 - dir; // Left - Current
        public static Direction GetNeighborDir(this Direction dir) => dir + 2 & Direction.Left; // (Current + 2) % 4

        public static bool IsHorizontal(this Direction dir) => dir is Direction.Right or Direction.Left;
        public static bool IsVertical(this Direction dir) => dir is Direction.Up or Direction.Down;

        public static bool IsMin(this Direction dir) => dir is Direction.Left or Direction.Down;
        public static bool IsMax(this Direction dir) => dir is Direction.Right or Direction.Up;

    }

    public static class DirectionUtils
    {
        public static Direction GetDirection2Pos(Vector2Int from, Vector2Int to)
        {
            int xDiff = to.x - from.x;
            int yDiff = to.y - from.y;

            /*if (xDiff > 1 || xDiff < -1 || yDiff > 1 || yDiff < -1)
                throw new Exception("ВСТАВАЙ ТЫ ОБОСРАЛСЯ! " + from.ToString() + " " + to.ToString());*/
            
            switch (xDiff)
            {
                case > 0: return Direction.Right;
                case < 0: return Direction.Left;
            }
            switch (yDiff)
            {
                case > 0: return Direction.Up;
                case < 0: return Direction.Down;
            }

            throw new Exception($"Can't calculate direction from non-straight path! From: {from.ToString()} | To: {to.ToString()}");
        }
        public static Direction VectorToDirection(Vector2Int vector)
        {
            switch (vector.x)
            {
                case > 0: return Direction.Right;
                case < 0: return Direction.Left;
            }
            switch (vector.y)
            {
                case > 0: return Direction.Up;
                case < 0: return Direction.Down;
            }

            throw new Exception($"Can't calculate direction from non-straight vector! {vector}");
        }
        public static Vector2Int DirectionToVector(Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return Vector2Int.right;
                case Direction.Up:    return Vector2Int.up;
                case Direction.Down:  return Vector2Int.down;
                case Direction.Left:  return Vector2Int.left;
                default:              return Vector2Int.zero;
            }
        }
        public static float DirectionToAngleDeg(Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return 90f;
                case Direction.Up:    return 0f;
                case Direction.Down:  return 180f;
                case Direction.Left:  return 270f;
                default:              return float.NaN;
            }
        }
        public static float DirectionToAngleRad(Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return MathF.PI / 2f;
                case Direction.Up:    return 0f;
                case Direction.Down:  return MathF.PI;
                case Direction.Left:  return MathF.PI * 3f / 2f;
                default:              return float.NaN;
            }
        }
        
        public static Vector2 RotateVectorToDir(Vector2 vector, Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return new Vector2(vector.y, -vector.x);
                case Direction.Up:    return vector;
                case Direction.Down:  return -vector;
                case Direction.Left:  return new Vector2(-vector.y, vector.x);
                default:              return vector;
            }
        }
        public static Vector2Int RotateVectorToDir(Vector2Int vector, Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return new Vector2Int(vector.y, -vector.x);
                case Direction.Up:    return vector;
                case Direction.Down:  return -vector;
                case Direction.Left:  return new Vector2Int(-vector.y, vector.x);
                default:              return vector;
            }
        }
        public static Vector2Int RotateSizeToDir(Vector2Int size, Direction direction)
        {
            return direction.IsHorizontal() ? VectorUtils.SwapAxes(size) : size;
        }
        
        
        public static T DirectionSwitchCase<T>(Direction direction, T up, T right, T down, T left)
        {
            switch (direction)
            {
                case Direction.Right: return right;
                case Direction.Up:    return up;
                case Direction.Down:  return down;
                case Direction.Left:  return left;
                default:              return default;
            }
        }
    }
}