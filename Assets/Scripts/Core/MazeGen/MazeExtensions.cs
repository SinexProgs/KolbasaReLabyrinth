using System;
using KRL.Core.MazeGen.Enums;
using UnityEngine;

namespace KRL.Core.MazeGen
{
    public static class MazeExtensions
    {
        private static Vector2Int _undefV2 = -Vector2Int.one;
        
        public static Vector2Int GetNextPointInDir(this Maze maze, Vector2Int curPoint, Vector2Int direction)
        {
            if (direction == Vector2Int.zero) return default;
            int x = curPoint.x, y = curPoint.y;
            var sidedDirs = DirectionUtils.VectorToSidedDirections(direction);
            var dirs = DirectionUtils.PrioritizeDirsByVector(sidedDirs, direction);
            int cost = 0;
            float dist = 0f;
            int dirXSign = Math.Sign(direction.x);
            int dirYSign = Math.Sign(direction.y);
            Direction wall = dirs.mDir;
            if (direction.x == direction.y)
            {
                do
                {
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    MazeCell curCell = maze.Cells[x, y];
                    if ((x != curPoint.x && y != curPoint.y) && curCell.PPoint != null)
                    {
                        return curCell.Position;
                    }
                    if (CheckWallC(curCell, dirs.mDir) || CheckWallC(curCell, dirs.sDir) || CheckWallP(x + dirXSign, y, dirs.sDir) || CheckWallP(x, y + dirYSign, dirs.mDir))
                    {
                        return _undefV2;
                    }
                    x += dirXSign;
                    y += dirYSign;
                    cost += CellConsts.DiagonalCost;
                    dist += CellConsts.DiagonalDist;
                } while (x >= 0 && x < maze.Width && y >= 0 && y < maze.Height);
            }
            else if (direction.x == 0 || direction.y == 0)
            {
                return GetNextPointInDir(maze, curPoint, dirs.mDir);
            }
            else
            {
                int mStep = DirectionUtils.GetAxisFromDirection(dirs.mDir, direction);
                int sStep = DirectionUtils.GetAxisFromDirection(dirs.sDir, direction);
                bool mHoriz = dirs.mDir.IsHorizontal();
                int sPos = 0;
                do
                {
                    sPos += sStep;
                    bool sChanged = false;
                    if (sPos >= mStep)
                    {
                        sPos -= mStep;
                        sChanged = true;
                    }
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    MazeCell curCell = maze.Cells[x, y];
                    if ((x != curPoint.x && y != curPoint.y) && curCell.PPoint != null)
                    {
                        return curCell.Position;
                    }
                    if (CheckWallC(curCell, dirs.mDir) || (sChanged && (CheckWallC(curCell, dirs.sDir) || CheckWallP(x + dirXSign, y, sidedDirs.yDir) || CheckWallP(x, y + dirYSign, sidedDirs.xDir))))
                    {
                        return _undefV2;
                    }
                    if (mHoriz) x += dirXSign; else y += dirYSign;
                    if (sChanged)
                    {
                        if (mHoriz) y += dirYSign; else x += dirXSign;
                        cost += CellConsts.DiagonalCost;
                        dist += CellConsts.DiagonalDist;
                    }
                    else
                    {
                        cost += CellConsts.StraightCost;
                        dist += CellConsts.StraightDist;
                    }
                } while (x >= 0 && x < maze.Width && y >= 0 && y < maze.Height);
            }

            return _undefV2;

            bool CheckWallC(MazeCell cell, Direction dir)
            {
                if (cell[dir])
                {
                    wall = dir;
                    return true;
                }
                return false;
            }
            bool CheckWallP(int x, int y, Direction dir)
            {
                if (x < 0 || x >= maze.Width || y < 0 || y >= maze.Height) return false;
                if (maze.Cells[x, y][dir])
                {
                    wall = dir;
                    return true;
                }
                return false;
            }
        }
        
        public static Vector2Int GetNextPointInDir(this Maze maze, Vector2Int curPoint, Direction direction)
        {
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            int cost = 0;
            float dist = 0f;
            if (dirVector.y == 0) // Horizontal direction
            {
                for (int i = curPoint.x; i < maze.Width && i >= 0; i += dirVector.x)
                {
                    MazeCell curCell = maze.Cells[i, curPoint.y];
                    if (i != curPoint.x && curCell.PPoint != null)
                    {
                        return curCell.Position;
                    }
                    if (curCell[direction])
                    {
                        return _undefV2;
                    }
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            else // Vertical direction
            {
                for (int i = curPoint.y; i < maze.Height && i >= 0; i += dirVector.y)
                {
                    MazeCell curCell = maze.Cells[curPoint.x, i];
                    if (i != curPoint.y && curCell.PPoint != null)
                    {
                        return curCell.Position;
                    }
                    if (curCell[direction])
                    {
                        return _undefV2;
                    }
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            return _undefV2;
        }
    }
}