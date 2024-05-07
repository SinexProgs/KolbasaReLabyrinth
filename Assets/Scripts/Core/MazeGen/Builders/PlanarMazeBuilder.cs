using System;
using System.Collections.Generic;
using System.Diagnostics;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Maths;
using SinexProgs.Utils.Vector;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace KRL.Core.MazeGen.Builders
{
    public class PlanarMazeBuilder : MonoBehaviour, IMazeBuilder
    {
        [Header("Geometry")]
        [SerializeField, Range(0f, 1f)] private float _wallThickness = 0.125f;
        [SerializeField] private float _wallHeight = 1f;
        [Header("Texture")]
        [SerializeField] private Vector2 _textureTiling = Vector2.one;
        [SerializeField] private Vector2 _textureOffset = Vector2.zero;
        [SerializeField] private Material _material;

        private Stopwatch _sw = new();
        
        public MazeChunk[][] BuildMaze(Maze maze)
        {
            DEBUG_ClearPrevChunks();
        
            _sw.Restart();

            Vector2Int chunksCount = BuildersUtils.GetChunksCount(maze);
            MazeChunk[][] mazeChunks = new MazeChunk[chunksCount.x][];
            for (int i = 0; i < chunksCount.x; i++)
                mazeChunks[i] = new MazeChunk[chunksCount.y];

            for (int chunkX = 0; chunkX < chunksCount.x; chunkX++)
            for (int chunkY = 0; chunkY < chunksCount.y; chunkY++)
            {
                Vector2Int chunkPos = new Vector2Int(chunkX, chunkY);
                
                Mesh mesh = new Mesh();
                List<Vector3> verts = new();
                List<int> tris = new();
                List<Vector3> norms = new();
                List<Vector2> uvs = new();
                MeshData meshData = new MeshData(verts, tris, norms, uvs);

                RectInt curChunk = BuildersUtils.GetChunkRect(chunkPos);
                curChunk.xMax = Math.Min(curChunk.xMax, maze.Width);
                curChunk.yMax = Math.Min(curChunk.yMax, maze.Height);
                for (int x = curChunk.xMin; x < curChunk.xMax; x++)
                for (int y = curChunk.yMin; y < curChunk.yMax; y++)
                {
                    MazeCell curCell = maze.Cells[x, y];
                    CheckCell(maze, curCell, meshData);
                }
                
                mesh.SetVertices(verts);
                mesh.SetTriangles(tris, 0);
                mesh.SetNormals(norms);
                mesh.SetUVs(0, uvs);
                mesh.Optimize();
                //_testMeshFilter.sharedMesh = mesh;
                GameObject curChunkGO = new GameObject($"Chunk {chunkX} {chunkY}");
                curChunkGO.transform.parent = transform;
                curChunkGO.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = curChunkGO.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = _material;
                curChunkGO.AddComponent<MeshCollider>().sharedMesh = mesh;
                mazeChunks[chunkX][chunkY] = new MazeChunk(chunkPos, mesh, renderer, BuildersUtils.GetChunkTightRect(maze, chunkPos));
            }
            
            _sw.Stop();
            print($"Mesh created in {_sw.ElapsedMilliseconds} ms ({_sw.ElapsedTicks} ticks)");
            
            return mazeChunks;
        }

        private void CheckCell(Maze maze, MazeCell cell, MeshData mesh)
        {
            for (Direction i = 0; i <= Direction.Left; i++)
            {
                if (cell[i] && !cell.GetWallMeshed(i))
                {
                    Wall curWall = ScanWall(maze, cell, i);
                    Direction fromDir = curWall.GetFromDir();
                    PlaceWall(curWall, mesh);
                    var wallCaps = curWall.GetWallCaps(_wallThickness / 2f);
                    Vector3 wallCapNorm = DirectionUtils.DirectionToVectorF(fromDir).ToVector3();
                    //bool front = fromDir.IsHorizontal();
                    bool front = curWall.Dir is Direction.Right or Direction.Down;
                    if (curWall.FromCap)
                        PlacePlaneOnMesh(mesh, wallCaps.from0, wallCaps.from1, wallCapNorm, front);
                    if (curWall.ToCap)
                        PlacePlaneOnMesh(mesh, wallCaps.to1, wallCaps.to0, -wallCapNorm, front);
                }
            }
        }

        private Wall ScanWall(Maze maze, MazeCell startCell, Direction dir)
        {
            Vector2Int curChunk = BuildersUtils.GetChunk(startCell.Position);
            Vector2Int wallFrom = Vector2Int.zero, wallTo = Vector2Int.zero;
            bool wallFromExtend = false, wallToExtend = false;
            bool wallFromCap = false, wallToCap = false;
            bool dirIsMax = dir.IsMax();
            Vector2Int wallVec = DirectionUtils.DirectionToVector(dir);
            Direction moveDir = dir.GetNeighborDir();
            Direction moveDirOp = moveDir.GetOppositeDir();
            Vector2Int moveVec = DirectionUtils.DirectionToVector(moveDir);
            Vector2Int curPos = startCell.Position;
            MazeCell curCell = startCell;
            MazeCell prevCell;
            while (true)
            {
                wallTo = curPos;
                curCell.SetWallMeshed(dir, true);
                prevCell = curCell;
                curPos += moveVec;
                if (maze.IsValidPosition(curPos))
                {
                    curCell = maze.Cells[curPos.x, curPos.y];
                    if (!curCell[dir])
                    {
                        Vector2Int checkPos = curPos + wallVec;
                        if (maze.IsValidPosition(checkPos))
                        {
                            bool checkWall = maze.Cells[checkPos.x, checkPos.y][moveDirOp];
                            wallToExtend = !prevCell[moveDir] && checkWall;
                            if (dirIsMax) // a hack to prevent creation second cap on the same place
                                wallToCap = !prevCell[moveDir] && !checkWall;
                        }
                        break;
                    }
                    else if (curChunk != BuildersUtils.GetChunk(curPos)) break;
                }
                else break;
            }
            curPos = startCell.Position;
            curCell = startCell;
            while (true)
            {
                wallFrom = curPos;
                curCell.SetWallMeshed(dir, true);
                prevCell = curCell;
                curPos -= moveVec;
                if (maze.IsValidPosition(curPos))
                {
                    
                    curCell = maze.Cells[curPos.x, curPos.y];
                    if (!curCell[dir])
                    {
                        Vector2Int checkPos = curPos + wallVec;
                        if (maze.IsValidPosition(checkPos))
                        {
                            bool checkWall = maze.Cells[checkPos.x, checkPos.y][moveDir];
                            wallFromExtend = !prevCell[moveDirOp] && checkWall;
                            if (dirIsMax) // a hack to prevent creation second cap on the same place
                                wallFromCap = !prevCell[moveDirOp] && !checkWall;
                        }
                        break;
                    }
                    else if (curChunk != BuildersUtils.GetChunk(curPos)) break;
                }
                else break;
            }
            return new Wall(wallFrom, wallFromExtend, wallFromCap, wallTo, wallToExtend, wallToCap, dir, moveDir);

            //bool PosCheck() => IsValidPos(maze, curPos, curChunk) && (curCell = maze.Cells[curPos.x, curPos.y])[dir];
        }

        
        private void PlaceWall(Wall wall, MeshData mesh)
        {
            var wallEdges = wall.GetWallEdges(_wallThickness / 2f);
            Vector3 wallNorm = (-DirectionUtils.DirectionToVectorF(wall.Dir)).ToVector3();
            
            bool front = wall.Dir is Direction.Left or Direction.Up;
            PlacePlaneOnMesh(mesh, wallEdges.start, wallEdges.end, wallNorm, front);
        }

        private void PlacePlaneOnMesh(MeshData mesh, Vector2 start, Vector2 end, Vector3 planeNorm, bool front)
        {
            Vector3 bStartVert = start.ToVector3();
            Vector3 tStartVert = bStartVert; tStartVert.y = _wallHeight;
            Vector3 bEndVert = end.ToVector3();
            Vector3 tEndVert = bEndVert; tEndVert.y = _wallHeight;
            PlacePlaneOnMesh(mesh, bStartVert, tStartVert, bEndVert, tEndVert, planeNorm, front);
        }
        
        private void PlacePlaneOnMesh(MeshData mesh, Vector3 bStartVert, Vector3 tStartVert, Vector3 bEndVert, Vector3 tEndVert, Vector3 planeNorm, bool front)
        {
            int index0 = mesh.Verts.Count; mesh.Verts.Add(bStartVert);
            int index1 = mesh.Verts.Count; mesh.Verts.Add(bEndVert);
            int index2 = mesh.Verts.Count; mesh.Verts.Add(tStartVert);
            int index3 = mesh.Verts.Count; mesh.Verts.Add(tEndVert);
            
            mesh.UVs.Add(CalculateUV(bStartVert, planeNorm));
            mesh.UVs.Add(CalculateUV(bEndVert, planeNorm));
            mesh.UVs.Add(CalculateUV(tStartVert, planeNorm));
            mesh.UVs.Add(CalculateUV(tEndVert, planeNorm));
            
            mesh.Norms.Add(planeNorm); mesh.Norms.Add(planeNorm); mesh.Norms.Add(planeNorm); mesh.Norms.Add(planeNorm);
            
            if (front)
            {
                mesh.Tris.Add(index0);
                mesh.Tris.Add(index2);
                mesh.Tris.Add(index1);
                
                mesh.Tris.Add(index1);
                mesh.Tris.Add(index2);
                mesh.Tris.Add(index3);
            }
            else
            {
                mesh.Tris.Add(index0);
                mesh.Tris.Add(index1);
                mesh.Tris.Add(index2);
                
                mesh.Tris.Add(index2);
                mesh.Tris.Add(index1);
                mesh.Tris.Add(index3);
            }
        }

        private Vector2 CalculateUV(Vector3 position, Vector3 normal)
        {
            //float xUV = Mathf.Lerp(position.x, position.z, MathF.Abs(normal.x));
            float xUV = Mathf.Lerp(position.x, position.z, MathF.Abs(normal.x));
            Vector2 rawUV = new Vector2(xUV, position.y);
            return (rawUV / _wallHeight) * _textureTiling + _textureOffset;
        }

        public void DEBUG_ClearPrevChunks()
        {
            Transform trans = transform;
            int childCount = trans.childCount;
            for (int i = childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(trans.GetChild(i).gameObject);
            }
        }
        
        private class MeshData
        {
            public List<Vector3> Verts;
            public List<int> Tris;
            public List<Vector3> Norms;
            public List<Vector2> UVs;

            public MeshData(List<Vector3> verts, List<int> tris, List<Vector3> norms, List<Vector2> uvs)
            {
                Verts = verts;
                Tris = tris;
                Norms = norms;
                UVs = uvs;
            }
        }
        
        private struct Wall
        {
            public Vector2Int From;
            public Vector2Int To;
            public bool FromExtend;
            public bool ToExtend;
            public bool FromCap;
            public bool ToCap;
            public Direction Dir;

            public Wall(Vector2Int from, bool fromExtend, bool fromCap, Vector2Int to, bool toExtend, bool toCap, Direction dir)
            {
                if (IsToLessThanFrom(from, to, dir))
                {
                    From = to; To = from;
                    FromExtend = toExtend; ToExtend = fromExtend;
                    FromCap = toCap; ToCap = fromCap;
                }
                else
                {
                    From = from; To = to;
                    FromExtend = fromExtend; ToExtend = toExtend;
                    FromCap = fromCap; ToCap = toCap;
                }
                Dir = dir;
                //var d = DirectionUtils.DirectionToVectorF(dir);
                //Debug.DrawRay(From.ToVector3Int() + d.ToVector3() * 0.4f, -d.ToVector3() * 0.25f, Color.cyan, 10f);
            }
            public Wall(Vector2Int from, bool fromExtend, bool fromCap, Vector2Int to, bool toExtend, bool toCap, Direction dir, Direction scanDir)
            {
                if (scanDir.IsMin())
                {
                    From = to; To = from;
                    FromExtend = toExtend; ToExtend = fromExtend;
                    FromCap = toCap; ToCap = fromCap;
                }
                else
                {
                    From = from; To = to;
                    FromExtend = fromExtend; ToExtend = toExtend;
                    FromCap = fromCap; ToCap = toCap;
                }
                Dir = dir;
                //var d = DirectionUtils.DirectionToVectorF(dir);
                //Debug.DrawRay(From.ToVector3Int() + d.ToVector3() * 0.4f, -d.ToVector3() * 0.25f, Color.cyan, 10f);
            }

            private static bool IsToLessThanFrom(Vector2Int from, Vector2Int to, Direction dir)
            {
                if (dir.IsHorizontal())
                    return to.y < from.y;
                else
                    return to.x < from.x;
            }

            public (Vector2 start, Vector2 end) GetWallEdges(float halfWallThickness)
            {
                Vector2 wallDir = DirectionUtils.DirectionToVectorF(Dir);
                Vector2 wallEdgeDirs = Dir.IsHorizontal() ? Vector2.up : Vector2.right;
                Vector2 wallMainOffset = wallDir * (0.5f - halfWallThickness);
                Vector2 wallEdgeExOffset = wallEdgeDirs * (0.5f + halfWallThickness);
                Vector2 wallEdgeOffset = wallEdgeDirs * (0.5f);
                Vector2 startPos, endPos;
                if (FromExtend) startPos = From + wallMainOffset - wallEdgeExOffset;
                else            startPos = From + wallMainOffset - wallEdgeOffset;
                if (ToExtend) endPos = To + wallMainOffset + wallEdgeExOffset;
                else          endPos = To + wallMainOffset + wallEdgeOffset;
                return (startPos, endPos);
            }

            public (Vector2 from0, Vector2 from1, Vector2 to0, Vector2 to1) GetWallCaps(float halfWallThickness)
            {
                var edges = GetWallEdges(halfWallThickness);
                Vector2 wallDir = DirectionUtils.DirectionToVectorF(Dir) * halfWallThickness * 2f;
                return (edges.start, edges.start + wallDir, edges.end, edges.end + wallDir);
            }

            public Direction GetFromDir() => Dir.IsHorizontal() ? Direction.Down : Direction.Left;
            public Direction GetToDir() => Dir.IsHorizontal() ? Direction.Up : Direction.Right;
        }
    }
}