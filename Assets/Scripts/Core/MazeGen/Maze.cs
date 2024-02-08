using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Vector;

namespace KRL.Core.MazeGen
{
    public class Maze
    {
        public MazeCell[,] Cells { get; private set; }
        //public (MazeCell, MazeCell, WallSide) exit;
        public List<Vector2Int> KeyPositions { get; private set; }
        public List<Vector2Int> NavPoints { get; private set; }
        public MazeExitResult Exit { get; private set; }
        
        public int Width { get; private set; }
        public int Height { get; private set; }

        public Maze(int width, int height)
        {
            Cells = new MazeCell[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Cells[x, y] = new MazeCell(x, y);
                }
            }
            Width = width;
            Height = height;
        }
        
        public void SetExit(MazeExitResult exitResult) => Exit = exitResult;
        
        public void ScanKeyPositions(MazeMiscParameters parameters)
        {
            int keysNeeded = parameters.Keys;
            if (keysNeeded <= 0) return;
            KeyPositions = new List<Vector2Int>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    ref MazeCell curCell = ref Cells[x, y];
                    if (curCell.GetShape() == MazeCell.CellShape.DeadEnd && curCell.Connectable)
                        KeyPositions.Add(new Vector2Int(x, y));
                }
            }

            if (KeyPositions.Count < keysNeeded)
            {
                int keysLeft = keysNeeded - KeyPositions.Count;
                for (int i = 0; i < keysLeft; i++)
                {
                    Vector2Int prevPos = Vector2Int.zero;
                    int prevDist = 0;
                    for (int x = 0; x < Width; x++)
                    {
                        for (int y = 0; y < Height; y++)
                        {
                            ref MazeCell curCell = ref Cells[x, y];
                            if (curCell.GetShape() == MazeCell.CellShape.Corner && curCell.Connectable)
                            {
                                Vector2Int curPoint = new Vector2Int(x, y);
                                if (KeyPositions.Contains(curPoint)) continue;
                                int cumulativeDist = 0;
                                foreach (var keyPos in KeyPositions)
                                {
                                    cumulativeDist += VectorUtils.SqrDistance(curPoint, keyPos);
                                }
                                if (cumulativeDist > prevDist)
                                {
                                    prevPos = curPoint;
                                    prevDist = cumulativeDist;
                                }
                            }
                        }
                    }
                    KeyPositions.Add(prevPos);
                }
            }
        }
        public void GenerateNavigation()
        {
            NavPoints = new List<Vector2Int>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    MazeCell curCell = Cells[x, y];
                    if (curCell.GetShape() != MazeCell.CellShape.Straight && curCell.Connectable)
                        NavPoints.Add(new Vector2Int(x, y));
                }
            }
        }

        #region Raycast
        
        public MazeRaycastHit Raycast(Vector2Int origin, Vector2Int direction)
        {
            if (direction == Vector2Int.zero) return default;
            int x = origin.x, y = origin.y;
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
                    MazeCell curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, dirs.sDir, ref wall) || CheckWallP(x, y + dirYSign, dirs.mDir, ref wall))
                    {
                        return new MazeRaycastHit(curCell, wall, cost, dist);
                    }
                    x += dirXSign;
                    y += dirYSign;
                    cost += CellConsts.DiagonalCost;
                    dist += CellConsts.DiagonalDist;
                } while (IsValidPosition(x, y));
            }
            else if (direction.x == 0 || direction.y == 0)
            {
                return Raycast(origin, dirs.mDir);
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
                    MazeCell curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || (sChanged &&
                       (CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, sidedDirs.yDir, ref wall) ||
                        CheckWallP(x, y + dirYSign, sidedDirs.xDir, ref wall))))
                    {
                        return new MazeRaycastHit(curCell, wall, cost, dist);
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
                } while (IsValidPosition(x, y));
            }

            return new MazeRaycastHit(null, wall, cost, dist);
        }
        public MazeRaycastHit Raycast(Vector2Int origin, Direction direction)
        {
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            int cost = 0;
            float dist = 0f;
            if (dirVector.y == 0) // Horizontal direction
            {
                for (int i = origin.x; i < Width && i >= 0; i += dirVector.x)
                {
                    MazeCell curCell = Cells[i, origin.y];
                    if (curCell[direction])
                    {
                        return new MazeRaycastHit(curCell, direction, cost, dist);
                    }
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            else // Vertical direction
            {
                for (int i = origin.y; i < Height && i >= 0; i += dirVector.y)
                {
                    MazeCell curCell = Cells[origin.x, i];
                    if (curCell[direction])
                    {
                        return new MazeRaycastHit(curCell, direction, cost, dist);
                    }
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            return new MazeRaycastHit(null, direction, cost, dist);
        }
        
        public bool Raycast(Vector2Int origin, Vector2Int direction, int maxCost, out MazeRaycastHit result)
        {
            if (direction == Vector2Int.zero)
            {
                result = default;
                return false;
            }
            int x = origin.x, y = origin.y;
            var sidedDirs = DirectionUtils.VectorToSidedDirections(direction);
            var dirs = DirectionUtils.PrioritizeDirsByVector(sidedDirs, direction);
            int cost = 0;
            float dist = 0f;
            int dirXSign = Math.Sign(direction.x);
            int dirYSign = Math.Sign(direction.y);
            Direction wall = dirs.mDir;
            MazeCell curCell = null;
            if (direction.x == direction.y)
            {
                do
                {
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, dirs.sDir, ref wall) || CheckWallP(x, y + dirYSign, dirs.mDir, ref wall))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
                    }
                    if (dist >= maxCost) break;
                    x += dirXSign;
                    y += dirYSign;
                    cost += CellConsts.DiagonalCost;
                    dist += CellConsts.DiagonalDist;
                } while (IsValidPosition(x, y));
            }
            else if (direction.x == 0 || direction.y == 0)
            {
                return Raycast(origin, dirs.mDir, maxCost, out result);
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
                    if (dist >= maxCost) break;
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || (sChanged && (CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, sidedDirs.yDir, ref wall) || CheckWallP(x, y + dirYSign, sidedDirs.xDir, ref wall))))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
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
                } while (IsValidPosition(x, y));
            }

            result = new MazeRaycastHit(curCell, wall, cost, dist);
            return false;
        }
        public bool Raycast(Vector2Int origin, Direction direction, int maxCost, out MazeRaycastHit result)
        {
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            int cost = 0;
            float dist = 0f;
            MazeCell curCell = null;
            if (dirVector.y == 0) // Horizontal direction
            {
                for (int i = origin.x; i < Width && i >= 0; i += dirVector.x)
                {
                    curCell = Cells[i, origin.y];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }
                    if (dist >= maxCost) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            else // Vertical direction
            {
                for (int i = origin.y; i < Height && i >= 0; i += dirVector.y)
                {
                    curCell = Cells[origin.x, i];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }
                    if (dist >= maxCost) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            result = new MazeRaycastHit(curCell, direction, cost, dist);
            return false;
        }
        
        public bool Raycast(Vector2Int origin, Vector2Int direction, float maxDistance, out MazeRaycastHit result)
        {
            if (direction == Vector2Int.zero)
            {
                result = default;
                return false;
            }
            int x = origin.x, y = origin.y;
            var sidedDirs = DirectionUtils.VectorToSidedDirections(direction);
            var dirs = DirectionUtils.PrioritizeDirsByVector(sidedDirs, direction);
            int cost = 0;
            float dist = 0f;
            int dirXSign = Math.Sign(direction.x);
            int dirYSign = Math.Sign(direction.y);
            Direction wall = dirs.mDir;
            MazeCell curCell = null;
            if (direction.x == direction.y)
            {
                do
                {
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, dirs.sDir, ref wall) || CheckWallP(x, y + dirYSign, dirs.mDir, ref wall))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
                    }
                    if (dist >= maxDistance) break;
                    x += dirXSign;
                    y += dirYSign;
                    cost += CellConsts.DiagonalCost;
                    dist += CellConsts.DiagonalDist;
                } while (IsValidPosition(x, y));
            }
            else if (direction.x == 0 || direction.y == 0)
            {
                return Raycast(origin, dirs.mDir, maxDistance, out result);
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
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || (sChanged && (CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, sidedDirs.yDir, ref wall) || CheckWallP(x, y + dirYSign, sidedDirs.xDir, ref wall))))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
                    }
                    if (dist >= maxDistance) break;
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
                } while (IsValidPosition(x, y));
            }

            result = new MazeRaycastHit(curCell, wall, cost, dist);
            return false;
        }
        public bool Raycast(Vector2Int origin, Direction direction, float maxDistance, out MazeRaycastHit result)
        {
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            int cost = 0;
            float dist = 0f;
            MazeCell curCell = null;
            if (dirVector.y == 0) // Horizontal direction
            {
                for (int i = origin.x; i < Width && i >= 0; i += dirVector.x)
                {
                    curCell = Cells[i, origin.y];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }
                    if (dist >= maxDistance) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            else // Vertical direction
            {
                for (int i = origin.y; i < Height && i >= 0; i += dirVector.y)
                {
                    curCell = Cells[origin.x, i];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }
                    if (dist >= maxDistance) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            result = new MazeRaycastHit(curCell, direction, cost, dist);
            return false;
        }
        
        public bool Linecast(Vector2Int start, Vector2Int end, out MazeRaycastHit result)
        {
            if (start == end)
            {
                result = default;
                return false;
            }
            Vector2Int direction = end - start;
            int x = start.x, y = start.y;
            var sidedDirs = DirectionUtils.VectorToSidedDirections(direction);
            var dirs = DirectionUtils.PrioritizeDirsByVector(sidedDirs, direction);
            int cost = 0;
            float dist = 0f;
            int dirXSign = Math.Sign(direction.x);
            int dirYSign = Math.Sign(direction.y);
            Direction wall = dirs.mDir;
            MazeCell curCell = null;
            if (direction.x == direction.y)
            {
                do
                {
                    Debug.DrawRay(new Vector3(x, 0f, y), Vector3.up, Color.magenta, 10f);
                    if (x == end.x && y == end.y) break;
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, dirs.sDir, ref wall) || CheckWallP(x, y + dirYSign, dirs.mDir, ref wall))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
                    }
                    x += dirXSign;
                    y += dirYSign;
                    cost += CellConsts.DiagonalCost;
                    dist += CellConsts.DiagonalDist;
                } while (IsValidPosition(x, y));
            }
            else if (direction.x == 0 || direction.y == 0)
            {
                return Linecast(start, end, dirs.mDir, out result);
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
                    if (x == end.x && y == end.y) break;
                    curCell = Cells[x, y];
                    if (CheckWallC(curCell, dirs.mDir, ref wall) || (sChanged && (CheckWallC(curCell, dirs.sDir, ref wall) || CheckWallP(x + dirXSign, y, sidedDirs.yDir, ref wall) || CheckWallP(x, y + dirYSign, sidedDirs.xDir, ref wall))))
                    {
                        result = new MazeRaycastHit(curCell, wall, cost, dist);
                        return true;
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
                } while (IsValidPosition(x, y));
            }

            result = new MazeRaycastHit(curCell, wall, cost, dist);
            return false;

            
        }
        private bool Linecast(Vector2Int start, Vector2Int end, Direction direction, out MazeRaycastHit result)
        {
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            int cost = 0;
            float dist = 0f;
            MazeCell curCell = null;
            if (dirVector.y == 0) // Horizontal direction
            {
                for (int i = start.x; i < Width && i >= 0; i += dirVector.x)
                {
                    curCell = Cells[i, start.y];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }
                    if (i == end.x) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            else // Vertical direction
            {
                for (int i = start.y; i < Height && i >= 0; i += dirVector.y)
                {
                    curCell = Cells[start.x, i];
                    if (curCell[direction])
                    {
                        result = new MazeRaycastHit(curCell, direction, cost, dist);
                        return true;
                    }

                    if (i == end.y) break;
                    cost += CellConsts.StraightCost;
                    dist += CellConsts.StraightDist;
                }
            }
            result = new MazeRaycastHit(curCell, direction, cost, dist);
            return false;
        }
        
        private bool CheckWallC(MazeCell cell, Direction dir, ref Direction wallSet)
        {
            if (cell[dir])
            {
                wallSet = dir;
                return true;
            }
            return false;
        }
        private bool CheckWallP(int x, int y, Direction dir, ref Direction wallSet)
        {
            if (IsInvalidPosition(x, y)) return false;
            if (Cells[x, y][dir])
            {
                wallSet = dir;
                return true;
            }
            return false;
        }
        
        #endregion

        public bool IsValidPosition(Vector2Int pos) => pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height;
        public bool IsValidPosition(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
        
        public bool IsInvalidPosition(Vector2Int pos) => pos.x < 0 || pos.x >= Width || pos.y < 0 || pos.y >= Height;
        public bool IsInvalidPosition(int x, int y) => x < 0 || x >= Width || y < 0 || y >= Height;
        
        public bool IsPointOnEdge(Vector2Int pos) => pos.x == 0 || pos.x == Width - 1 || pos.y == 0 || pos.y == Height - 1;
        public bool IsPointOnEdge(int x, int y) => x == 0 || x == Width - 1 || y == 0 || y == Height - 1;
    }

    public struct MazeRaycastHit
    {
        public MazeCell Cell { get; private set; }
        public Vector2Int Point => Cell.Position;
        public Direction Wall1 { get; private set; }
        public Vector2Int WallsDir => DirectionUtils.DirectionToVector(Wall1);
        public int Cost { get; private set; }
        public float Distance { get; private set; }

        public MazeRaycastHit(MazeCell cell, Direction wall, int cost, float distance)
        {
            Cell = cell;
            Wall1 = wall;
            Cost = cost;
            Distance = distance;
        }
    }
}
