using System;
using System.Collections.Generic;
using KRL.Core.MazeGen.Builders;
using KRL.Core.MazeGen.Enums;
using UnityEngine;

namespace KRL.Core.MazeGen
{
    public class MazeChunk
    {
        public readonly Vector2Int ChunkPosition;
        public readonly Mesh ChunkMesh;
        public readonly MeshRenderer ChunkRenderer;
        public readonly RectInt ChunkRect;

        private MazeChunk[] _visChunks;
        private int _visChunksCount = 0;
        
        public Bounds ChunkMeshBounds => ChunkMesh.bounds;

        public MazeChunk(Vector2Int position, Mesh mesh, MeshRenderer renderer, RectInt rect)
        {
            ChunkPosition = position;
            ChunkMesh = mesh;
            ChunkRenderer = renderer;
            ChunkRect = rect;
            _visChunks = new MazeChunk[8];
        }

        public void AddChunkToVisible(MazeChunk chunk)
        {
            foreach (MazeChunk checkChunk in _visChunks)
            {
                if (checkChunk == null) break;
                if (checkChunk == chunk) return;
            }
            int actualLength = _visChunks.Length;
            if (_visChunksCount == actualLength) {
                MazeChunk[] newArray = new MazeChunk[actualLength + 4];
                Array.Copy(_visChunks, 0, newArray, 0, _visChunksCount);
                _visChunks = newArray;
            }
            _visChunks[_visChunksCount++] = chunk;
        }
        public MazeChunk GetVisibleChunk(int index) => _visChunks[index];
        public int VisibleChunksCount => _visChunksCount;

        public Vector2Int GetBorderPos(Direction corner, int index) => GetBorderPos(ChunkRect, corner, index);
        public static Vector2Int GetBorderPos(RectInt chunkRect, Direction corner, int index)
        {
            switch (corner)
            {
                case Direction.Right: return new Vector2Int(chunkRect.xMax, chunkRect.yMax - index);
                case Direction.Up:    return new Vector2Int(chunkRect.xMin + index, chunkRect.yMax);
                case Direction.Down:  return new Vector2Int(chunkRect.xMax - index, chunkRect.yMin);
                case Direction.Left:  return new Vector2Int(chunkRect.xMin, chunkRect.yMin + index);
            }
            return Vector2Int.zero;
        }
        
        public Vector2Int GetBorderPos(int index) => GetBorderPos(ChunkRect, index);
        public static Vector2Int GetBorderPos(RectInt chunkRect, int index)
        {
            index %= GetPerimeter(chunkRect);
            int width = chunkRect.width, dWidth = width * 2;
            int height = chunkRect.height;
            if (index < width)  return GetBorderPos(chunkRect, Direction.Up, index);
            if (index < dWidth) return GetBorderPos(chunkRect, Direction.Down, index - width);
            if (index < dWidth + height) return GetBorderPos(chunkRect, Direction.Right, index - dWidth);
            return GetBorderPos(chunkRect, Direction.Left, index - dWidth - height);
        }
        
        public static int GetPerimeter(RectInt rect) => rect.width * 2 + rect.height * 2;
        public int GetPerimeter() => GetPerimeter(ChunkRect);

        public (Direction dir1, Direction dir2) GetChunkEdgeDirections(Vector2Int pos) => GetChunkEdgeDirections(ChunkRect, pos);
        public static (Direction dir1, Direction dir2) GetChunkEdgeDirections(RectInt chunkRect, Vector2Int pos)
        {
            Direction dir1 = default, dir2 = default;
            bool setYForX = false;
            switch (pos.x)
            {
                case var _ when pos.x == chunkRect.xMax: dir1 = Direction.Right; break;
                case var _ when pos.x == chunkRect.xMin: dir1 = Direction.Left; break;
                default: setYForX = true; break;
            }
            switch (pos.y)
            {
                case var _ when pos.y == chunkRect.yMax: dir2 = Direction.Up; break;
                case var _ when pos.y == chunkRect.yMin: dir2 = Direction.Down; break;
                default: dir2 = dir1; break;
            }
            if (setYForX) dir1 = dir2;

            return (dir1, dir2);
        }
    }
}
