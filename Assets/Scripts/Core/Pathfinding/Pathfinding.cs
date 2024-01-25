using System;
using System.Collections.Generic;
using KRL.Core.MazeGen;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Vector;
using UnityEngine;
using static KRL.Core.Pathfinding.PathfindingConsts;

namespace KRL.Core.Pathfinding
{
    public static class Pathfinding
    {
        private static Vector2Int[] _neighbourCellsBuffer = new Vector2Int[8];
        private static PathfindingHeap _openedCellsBuffer = new PathfindingHeap();
        private static HashSet<Vector2Int> _closedCellsBuffer = new HashSet<Vector2Int>();
        
        public static void CalculatePath(Maze maze, Vector2Int startPos, Vector2Int targetPos, Path path)
        {
            _openedCellsBuffer.SetMaze(maze);
            _openedCellsBuffer.Add(startPos);
            while (_openedCellsBuffer.Count > 0)
            {
                Vector2Int currentCell = _openedCellsBuffer.PopTop();
                _closedCellsBuffer.Add(currentCell);

                if (currentCell == targetPos)
                {
                    TracePath(maze, startPos, targetPos, path);
                    Cleanup();
                    return;
                }

                int neighboursCount = GetWalkableNeighbourCells(maze, currentCell, _neighbourCellsBuffer, _closedCellsBuffer);
                for (int i = 0; i < neighboursCount; i++)
                {
                    Vector2Int curNeighbour = _neighbourCellsBuffer[i];
                    int costToNeighbour = maze.Cells[currentCell.x, currentCell.y].GCost + GetDistance(currentCell, curNeighbour);
                    ref MazeCell neighbourCell = ref maze.Cells[curNeighbour.x, curNeighbour.y];
                    if (costToNeighbour < neighbourCell.GCost || !_openedCellsBuffer.Contains(curNeighbour))
                    {
                        neighbourCell.GCost = (short)costToNeighbour;
                        neighbourCell.HCost = (short)GetDistance(curNeighbour, targetPos);
                        neighbourCell.PrevCell.pos1 = currentCell; // PrevCell.pos1 = Parent
                        if (!_openedCellsBuffer.Contains(curNeighbour)) _openedCellsBuffer.Add(curNeighbour);
                    }
                }
            }
            Cleanup();

            void Cleanup()
            {
                _openedCellsBuffer.Clear();
                _closedCellsBuffer.Clear();
            }
        }

        private static int GetWalkableNeighbourCells(Maze maze, Vector2Int curPos, Vector2Int[] buffer, HashSet<Vector2Int> closedCells)
        {
            int count = 0;
            Vector2Int checkPos;

            // Check Left
            checkPos = curPos + Vector2Int.left;
            if (curPos.x > 0 && NeighbourCheckStraight(checkPos, Direction.Left)) AddPosToBuffer();
            // Check Right
            checkPos = curPos + Vector2Int.right;
            if (curPos.x < maze.Width - 1 && NeighbourCheckStraight(checkPos, Direction.Right)) AddPosToBuffer();
            // Check Down
            checkPos = curPos + Vector2Int.down;
            if (curPos.y > 0 && NeighbourCheckStraight(checkPos, Direction.Down)) AddPosToBuffer();
            // Check Up
            checkPos = curPos + Vector2Int.up;
            if (curPos.y < maze.Height - 1 && NeighbourCheckStraight(checkPos, Direction.Up)) AddPosToBuffer();

            // Check Right-Down
            checkPos = new Vector2Int(curPos.x + 1, curPos.y - 1);
            if (curPos.x < maze.Width - 1 && curPos.y > 0 && NeighbourCheckDiagonal(checkPos, Direction.Right, Direction.Down))
                AddPosToBuffer();
            // Check Left-Down
            checkPos = new Vector2Int(curPos.x - 1, curPos.y - 1);
            if (curPos.x > 0 && curPos.y > 0 && NeighbourCheckDiagonal(checkPos, Direction.Left, Direction.Down))
                AddPosToBuffer();
            // Check Right-Up
            checkPos = new Vector2Int(curPos.x + 1, curPos.y + 1);
            if (curPos.x < maze.Width - 1 && curPos.y < maze.Height - 1 && NeighbourCheckDiagonal(checkPos, Direction.Right, Direction.Up))
                AddPosToBuffer();
            // Check Left-Up
            checkPos = new Vector2Int(curPos.x - 1, curPos.y + 1);
            if (curPos.x > 0 && curPos.y < maze.Height - 1 && NeighbourCheckDiagonal(checkPos, Direction.Left, Direction.Up))
                AddPosToBuffer();
            
            return count;

            bool NeighbourCheckStraight(Vector2Int checkPos, Direction checkDir)
            {
                return !closedCells.Contains(checkPos) && maze.Cells[checkPos.x, checkPos.y].Connectable && !maze.Cells[curPos.x, curPos.y][checkDir];
            }
            bool NeighbourCheckDiagonal(Vector2Int checkPos, Direction checkDir1, Direction checkDir2)
            {
                ref MazeCell curCell = ref maze.Cells[curPos.x, curPos.y];
                return !closedCells.Contains(checkPos) && maze.Cells[checkPos.x, checkPos.y].Connectable && !curCell[checkDir1] && !curCell[checkDir2];
            }
            void AddPosToBuffer()
            {
                buffer[count] = checkPos;
                count++;
            }
        }

        private static void TracePath(Maze maze, Vector2Int startPos, Vector2Int targetPos, Path path)
        {
            path.Clear();
            Vector2Int currentCell = targetPos;
            Vector2Int prevDiff = Vector2Int.zero;
            // TODO: Don't add points along the straight line
            while (currentCell != startPos)
            {
                path.AddPoint(currentCell);
                currentCell = maze.Cells[currentCell.x, currentCell.y].PrevCell.pos1; // PrevCell.pos1 = Parent
            }
        }
        
        private static int GetDistance(Vector2Int a, Vector2Int b)
        {
            Vector2Int dst = VectorUtils.Abs(a - b);
            if (dst.x > dst.y)
                return DiagonalCost * dst.y + StraightCost * (dst.x - dst.y);
            return DiagonalCost * dst.x + StraightCost * (dst.y - dst.x);
        }
    }
}