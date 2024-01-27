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
    }
}
