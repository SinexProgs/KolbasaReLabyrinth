using System;
using System.Collections.Generic;
using KRL.Core.MazeGen;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Vector;
using UnityEngine;
using static KRL.Core.MazeGen.CellConsts;

namespace KRL.Core.Pathfinding
{
    public static class Pathfinding
    {
        private static PathfindingHeap _openedCellsBuffer = new PathfindingHeap();
        //private static HashSet<MazeCell> _closedCellsBuffer = new HashSet<MazeCell>();
        
        private static readonly Vector2Int UndefV2 = -Vector2Int.one;
        
        public static void CalculatePath(Maze maze, Vector2Int startPos, Vector2Int targetPos, Path path)
        {
            MazeCell startCell = maze.Cells[startPos.x, startPos.y];
            MazeCell targetCell = maze.Cells[targetPos.x, targetPos.y];

            startCell.PathfindingOpened = true;
            _openedCellsBuffer.Add(startCell);
            while (_openedCellsBuffer.Count > 0)
            {
                MazeCell currentCell = _openedCellsBuffer.PopTop();
                //_closedCellsBuffer.Add(currentCell);
                currentCell.PathfindingClosed = true;

                if (currentCell == targetCell)
                {
                    TracePath(startCell, targetCell, path);
                    Cleanup(maze);
                    return;
                }

                for (int i = 0; i < 8; i++)
                {
                    MazeCell neighbourCell = currentCell.GetNCell(i);
                    if (neighbourCell == null) break;
                    if (neighbourCell.PathfindingClosed) continue;
                    int costToNeighbour = currentCell.GCost + GetOneDistance(currentCell.Position, neighbourCell.Position);
                    bool cellNotOpened = !neighbourCell.PathfindingOpened;
                    if (costToNeighbour < neighbourCell.GCost || cellNotOpened)
                    {
                        neighbourCell.GCost = costToNeighbour;
                        neighbourCell.HCost = GetDistance(neighbourCell.Position, targetPos);
                        neighbourCell.PrevCell.cell1 = currentCell; // PrevCell.cell1 === Parent
                        if (cellNotOpened)
                        {
                            neighbourCell.PathfindingOpened = true;
                            _openedCellsBuffer.Add(neighbourCell);
                        }
                    }
                }
            }

            Cleanup(maze);
        }
        
        private static void Cleanup(Maze maze)
        {
            _openedCellsBuffer.Clear();
            //_closedCellsBuffer.Clear();
            foreach (MazeCell cell in maze.Cells)
            {
                const MazeCellFlags flagsMask = ~(MazeCellFlags.PathfindingOpened | MazeCellFlags.PathfindingClosed);
                cell.Flags &= flagsMask;
            }
        }

        private static void TracePath(MazeCell startCell, MazeCell targetCell, Path path)
        {
            path.Clear();
            MazeCell currentCell = targetCell;
            Vector2Int prevDiff = Vector2Int.zero;
            while (currentCell != startCell)
            {
                //prevCellPos = currentCell.Position;
                //currentCell = currentCell.PrevCell.cell1; // PrevCell.cell1 === Parent
                MazeCell nextCell = currentCell.PrevCell.cell1;
                if (!OnSameAxis(currentCell.Position, nextCell.Position, ref prevDiff))
                {
                    path.AddPoint(currentCell.Position);
                }
                currentCell = nextCell;
            }
            path.AddPoint(startCell.Position);

            bool OnSameAxis(Vector2Int a, Vector2Int b, ref Vector2Int prevDiff)
            {
                Vector2Int curDiff = b - a;
                bool sameAxis = curDiff == prevDiff;
                prevDiff = curDiff;
                return sameAxis;
            }
        }

        private static int GetDistance(Vector2Int a, Vector2Int b)
        {
            Vector2Int dst = VectorUtils.Abs(a - b);
            if (dst.x > dst.y)
                return DiagonalCost * dst.y + StraightCost * (dst.x - dst.y);
            return DiagonalCost * dst.x + StraightCost * (dst.y - dst.x);
        }
        private static int GetOneDistance(Vector2Int a, Vector2Int b)
        {
            Vector2Int dst = VectorUtils.Abs(a - b);
            return VectorUtils.SumOfValues(dst) == 2 ? DiagonalCost : StraightCost;
        }

        public static void ProcessNeighboursForMaze(Maze maze)
        {
            for (int x = 0; x < maze.Width; x++)
            {
                for (int y = 0; y < maze.Height; y++)
                {
                    MazeCell curCell = maze.Cells[x, y];
                    GetWalkableNeighbourCells(maze, curCell);
                }
            }
        }
        
        private static void GetWalkableNeighbourCells(Maze maze, MazeCell curCell)
        {
            Vector2Int curPos = curCell.Position;
            Vector2Int checkPos;
            MazeCell checkCell;

            // Check Left
            checkPos = curPos + Vector2Int.left;
            if (curPos.x > 0 && NeighbourCheckStraight(checkPos, Direction.Left, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Right
            checkPos = curPos + Vector2Int.right;
            if (curPos.x < maze.Width - 1 && NeighbourCheckStraight(checkPos, Direction.Right, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Down
            checkPos = curPos + Vector2Int.down;
            if (curPos.y > 0 && NeighbourCheckStraight(checkPos, Direction.Down, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Up
            checkPos = curPos + Vector2Int.up;
            if (curPos.y < maze.Height - 1 && NeighbourCheckStraight(checkPos, Direction.Up, out checkCell))
                AddNCells(curCell, checkCell);

            // Check Right-Down
            checkPos = new Vector2Int(curPos.x + 1, curPos.y - 1);
            if (curPos.x < maze.Width - 1 && curPos.y > 0 &&
                NeighbourCheckDiagonal(checkPos, Direction.Right, Direction.Down, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Left-Down
            checkPos = new Vector2Int(curPos.x - 1, curPos.y - 1);
            if (curPos.x > 0 && curPos.y > 0 &&
                NeighbourCheckDiagonal(checkPos, Direction.Left, Direction.Down, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Right-Up
            checkPos = new Vector2Int(curPos.x + 1, curPos.y + 1);
            if (curPos.x < maze.Width - 1 && curPos.y < maze.Height - 1 &&
                NeighbourCheckDiagonal(checkPos, Direction.Right, Direction.Up, out checkCell))
                AddNCells(curCell, checkCell);
            // Check Left-Up
            checkPos = new Vector2Int(curPos.x - 1, curPos.y + 1);
            if (curPos.x > 0 && curPos.y < maze.Height - 1 &&
                NeighbourCheckDiagonal(checkPos, Direction.Left, Direction.Up, out checkCell))
                AddNCells(curCell, checkCell);

            bool NeighbourCheckStraight(Vector2Int checkPos, Direction checkDir, out MazeCell checkCell)
            {
                checkCell = maze.Cells[checkPos.x, checkPos.y];
                //return !closedCells.Contains(checkCell) && checkCell.Connectable &&
                return /*!checkCell.PathfindingClosed &&*/ checkCell.Connectable &&
                       !curCell[checkDir];
            }

            bool NeighbourCheckDiagonal(Vector2Int checkPos, Direction horizDir, Direction vertDir, out MazeCell checkCell)
            {
                checkCell = maze.Cells[checkPos.x, checkPos.y];
                //return !closedCells.Contains(checkCell) && checkCell.Connectable && !curCell[horizDir] && !curCell[vertDir];
                return /*!checkCell.PathfindingClosed &&*/ checkCell.Connectable && !curCell[horizDir] && !curCell[vertDir] &&
                       !maze.Cells[checkPos.x, curPos.y][vertDir] && !maze.Cells[curPos.x, checkPos.y][horizDir];
            }

            void AddNCells(MazeCell curCell, MazeCell checkCell)
            {
                curCell.AddNCell(checkCell);
                checkCell.AddNCell(curCell);
            }
        }
    }
}