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

            throw new Exception($"Can't calculate direction from 2 same points! From: {from.ToString()} | To: {to.ToString()}");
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

            throw new Exception($"Can't calculate direction from zero vector! {vector}");
        }
        public static (Direction dir1, Direction dir2) VectorTo2Directions(Vector2Int vector)
        {
            Direction dir1 = default, dir2 = default;
            bool setYForX = false;
            switch (vector.x)
            {
                case > 0: dir1 = Direction.Right; break;
                case < 0: dir1 = Direction.Left; break;
                default: setYForX = true; break;
            }
            switch (vector.y)
            {
                case > 0: dir2 = Direction.Up; break;
                case < 0: dir2 = Direction.Down; break;
                default: dir2 = dir1; break;
            }
            if (setYForX) dir1 = dir2;
            
            return (dir1, dir2);
        }

        public static (Direction xDir, Direction yDir) VectorToSidedDirections(Vector2Int vector)
        {
            Direction xDir = default;
            Direction yDir = default;
            switch (vector.x)
            {
                case > 0: xDir = Direction.Right; break;
                case < 0: xDir = Direction.Left;  break;
            }
            switch (vector.y)
            {
                case > 0: yDir = Direction.Up;   break;
                case < 0: yDir = Direction.Down; break;
            }

            return (xDir, yDir);
        }

        public static (Direction mDir, Direction sDir) VectorToDirections(Vector2Int vector)
        {
            var dirs = VectorToSidedDirections(vector);
            Vector2Int absVec = VectorUtils.Abs(vector);
            
            if (absVec.x >= absVec.y)
                return (dirs.xDir, dirs.yDir);
            else
                return (dirs.yDir, dirs.xDir);
        }
        public static (Direction mDir, Direction sDir) PrioritizeDirsByVector((Direction xDir, Direction yDir) dirs, Vector2Int vector)
        {
            Vector2Int absVec = VectorUtils.Abs(vector);
            
            if (absVec.x >= absVec.y)
                return (dirs.xDir, dirs.yDir);
            else
                return (dirs.yDir, dirs.xDir);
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
        public static Vector2 DirectionToVectorF(Direction direction)
        {
            switch (direction)
            {
                case Direction.Right: return Vector2.right;
                case Direction.Up:    return Vector2.up;
                case Direction.Down:  return Vector2.down;
                case Direction.Left:  return Vector2.left;
                default:              return Vector2.zero;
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

        public static int GetAxisFromDirection(Direction direction, Vector2Int vector)
        {
            switch (direction)
            {
                case Direction.Right: return vector.x;
                case Direction.Up:    return vector.y;
                case Direction.Down:  return -vector.y;
                case Direction.Left:  return -vector.x;
                default:              return default;
            }
        }

        public static (Vector2Int a, Vector2Int b) AssignVectorsFromMainDir(Vector2Int a, Vector2Int b, Direction dir)
        {
            if (dir.IsHorizontal())
                return a.y >= b.y ? (Vector2Int.up, Vector2Int.down) : (Vector2Int.down, Vector2Int.up);
            else
                return a.x >= b.x ? (Vector2Int.right, Vector2Int.left) : (Vector2Int.left, Vector2Int.right);
        }
        public static (Vector2 a, Vector2 b) AssignVectorFsFromMainDir(Vector2Int a, Vector2Int b, Direction dir)
        {
            if (a != b)
            {
                if (dir.IsHorizontal())
                    return a.y > b.y ? (Vector2.up, Vector2.down) : (Vector2.down, Vector2.up);
                else
                    return a.x > b.x ? (Vector2.right, Vector2.left) : (Vector2.left, Vector2.right);
            }
            else
            {
                switch (dir)
                {
                    case Direction.Right: return (Vector2.up, Vector2.down);
                    case Direction.Up: return (Vector2.right, Vector2.left);
                    case Direction.Down: return (Vector2.left, Vector2.right);
                    case Direction.Left: return (Vector2.down, Vector2.up);
                    default: return default;
                }
            }
        }
    }
}