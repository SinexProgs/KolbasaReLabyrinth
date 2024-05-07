using System;
using SinexProgs.Utils.Maths;
using UnityEngine;

namespace KRL.Core.MazeGen.Builders
{
    public static class BuildersUtils
    {
        public static readonly Vector2Int ChunkSize2D = new(BuildersConsts.ChunkSize, BuildersConsts.ChunkSize);
        public static readonly Vector2Int ChunkMaxPos2D = new(BuildersConsts.ChunkSize - 1, BuildersConsts.ChunkSize - 1);
        public static Vector2Int GetChunk(Vector2Int point) => point / BuildersConsts.ChunkSize;

        public static Vector2Int GetChunksCount(Maze maze) => new(AdvMathf.CeilDivision(maze.Width,  BuildersConsts.ChunkSize),
                                                                  AdvMathf.CeilDivision(maze.Height, BuildersConsts.ChunkSize));
        
        public static RectInt GetChunkRect(Vector2Int chunk) => new(chunk * BuildersConsts.ChunkSize, ChunkSize2D);
        public static RectInt GetChunkTightRect(Vector2Int chunk) => new(chunk * BuildersConsts.ChunkSize, ChunkMaxPos2D);
        public static RectInt GetChunkRect(Maze maze, Vector2Int chunk)
        {
            RectInt result = new RectInt();
            int maxXPos = maze.Width - 1, maxYPos = maze.Height - 1;
            Vector2Int min = new Vector2Int(Math.Clamp(chunk.x * BuildersConsts.ChunkSize, 0, maxXPos),
                                            Math.Clamp(chunk.y * BuildersConsts.ChunkSize, 0, maxYPos));
            Vector2Int max = new Vector2Int(Math.Clamp(min.x + BuildersConsts.ChunkSize, 0, maxXPos),
                                            Math.Clamp(min.y + BuildersConsts.ChunkSize, 0, maxYPos));
            result.SetMinMax(min, max);
            return result;
        }
        public static RectInt GetChunkTightRect(Maze maze, Vector2Int chunk)
        {
            RectInt result = new RectInt();
            int maxXPos = maze.Width - 1, maxYPos = maze.Height - 1;
            Vector2Int min = new Vector2Int(Math.Clamp(chunk.x * (BuildersConsts.ChunkSize - 1), 0, maxXPos),
                                            Math.Clamp(chunk.y * (BuildersConsts.ChunkSize - 1), 0, maxYPos));
            Vector2Int max = new Vector2Int(Math.Clamp(min.x + (BuildersConsts.ChunkSize - 1), 0, maxXPos),
                                            Math.Clamp(min.y + (BuildersConsts.ChunkSize - 1), 0, maxYPos));
            result.SetMinMax(min, max);
            return result;
        }
    }
}