using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Maths;
using SinexProgs.Utils.Random;
using SinexProgs.Utils.Vector;
using Random = System.Random;

namespace KRL.Core.MazeGen
{
    public class MazeGenerator
    {
        public int Seed { get; private set; }
        
        private Random _random;

        private static readonly Vector2Int UndefV2 = new Vector2Int(-1, -1);

        public MazeGenerator()
        {
            Seed = Environment.TickCount;
            _random = new Random(Seed);
        }
        public MazeGenerator(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public Maze GenerateMaze(MazeGeneratorParameters parameters, MazeExitParameters exitParams, MazeMiscParameters miscParams, bool postCheck)
        {
            Maze maze = new Maze(parameters.Width, parameters.Height);
            Vector2Int startPos = new Vector2Int(_random.Next(0, maze.Width), _random.Next(0, maze.Height));
            Direction startDir = (Direction)_random.Next(0, 4);

            List<(Vector2Int pos, Direction dir)> unvCellsBuffer = new(4);

            maze.SetExit( PlaceAnExit(maze, exitParams) );
            while (maze.Exit.RoomRect.Contains(startPos))
                startPos = new Vector2Int(_random.Next(0, maze.Width), _random.Next(0, maze.Height));
            PlaceRooms(maze, parameters);
            GeneratePathLoop(maze, parameters, startPos, startDir, unvCellsBuffer);

            if (postCheck) PostFixUnvisitedCells(maze, parameters, unvCellsBuffer);
            
            maze.ScanKeyPositions(miscParams);
            
            return maze;
        }

        private void GeneratePathLoop(Maze maze, MazeGeneratorParameters parameters, Vector2Int startPos, Direction startDir, List<(Vector2Int pos, Direction dir)> unvCellsBuffer)
        {
            Vector2Int prevCell = UndefV2;
            Direction prevDir = default;
            Vector2Int curCell = startPos;
            Direction curDir = startDir;
            do
            {
                ClearMutualWalls(maze, prevCell, curCell);
                
                var nextCell = GetUnvisitedCellPos(maze, parameters, curCell, curDir, unvCellsBuffer);
				if (nextCell.pos != UndefV2 && maze.Cells[nextCell.pos.x, nextCell.pos.y].CornerOfBigRoom)
				{
					ClearMutualWalls(maze, curCell, nextCell.pos);
                    maze.Cells[nextCell.pos.x, nextCell.pos.y].CornerOfBigRoom = false;
					continue;
				}
                Vector2Int prevPrevCell = prevCell;
                Direction prevPrevDir = prevDir;
                prevCell = curCell;
                prevDir = curDir;
                curCell = nextCell.pos;
                curDir = nextCell.dir;
                if (curCell != UndefV2)
                    maze.Cells[curCell.x, curCell.y].SetPrevCell(prevCell, prevDir, prevPrevCell, prevPrevDir);
                else
                {
                    while (nextCell.pos == UndefV2)
                    {
                        if (curCell == UndefV2)
                        {
                            curCell = prevCell;
                            curDir = prevDir;
                        }
                        else
                        {
                            var prevCellData = maze.Cells[curCell.x, curCell.y].PrevCell;
                            curCell = prevCellData.pos1;
                            curDir = prevCellData.dir1;
                            prevCell = prevCellData.pos2;
                            prevDir = prevCellData.dir2;
                        }
                        if (curCell == UndefV2) break;
                        nextCell = GetUnvisitedCellPos(maze, parameters, curCell, curDir, unvCellsBuffer);
                    }
                }

            } while (curCell != UndefV2);
        }

        private void GeneratePathRecursive(Maze maze, MazeGeneratorParameters parameters, Direction direction, Vector2Int prevCell, Vector2Int curCell, List<(Vector2Int pos, Direction dir)> unvCellsBuffer)
        {
            ClearMutualWalls(maze, prevCell, curCell);

            Vector2Int nextCellPos = UndefV2;

            do
            {
                var nextCell = GetUnvisitedCellPos(maze, parameters, curCell, direction, unvCellsBuffer);
                nextCellPos = nextCell.pos;
                direction = nextCell.dir;

                if (nextCellPos != UndefV2)
                {
                    GeneratePathRecursive(maze, parameters, direction, curCell, nextCellPos, unvCellsBuffer);
                }

            } while (nextCellPos != UndefV2);
        }

        private (Vector2Int pos, Direction dir) GetUnvisitedCellPos(Maze maze, MazeGeneratorParameters parameters, Vector2Int currentCellPos, Direction lastDirection, List<(Vector2Int pos, Direction dir)> unvCellsBuffer)
        {
            GetUnvisitedCells(maze, parameters, currentCellPos, unvCellsBuffer);
            if (unvCellsBuffer.Count == 0) return (UndefV2, default);
            else if (unvCellsBuffer.Count == 1) return unvCellsBuffer.First();
            else
            {
                bool changeDir = parameters.Curvature.RandomBool(_random);
                if (changeDir)
                {
                    return unvCellsBuffer[_random.Next(unvCellsBuffer.Count)];
                }
                else
                {
                    foreach (var cell in unvCellsBuffer)
                    {
                        if (lastDirection == cell.dir) return cell;
                    }
                    return unvCellsBuffer[_random.Next(unvCellsBuffer.Count)];
                }
            }

            return unvCellsBuffer.First();
        }
        
        private void GetUnvisitedCells(Maze maze, MazeGeneratorParameters parameters, Vector2Int currentCellPos, List<(Vector2Int pos, Direction dir)> buffer)
        {
            int width = maze.Width, height = maze.Height, curX = currentCellPos.x, curY = currentCellPos.y;
            int checkX = curX, checkY = curY;
            
            buffer.Clear();
            
            // Check right
            checkX = curX + 1;
            if (checkX < width && IsUnvisited(checkX, curY))
                buffer.Add( (new Vector2Int(checkX, curY), Direction.Right) );
            
            // Check up
            checkY = curY + 1;
            if (checkY < height && IsUnvisited(curX, checkY))
                buffer.Add( (new Vector2Int(curX, checkY), Direction.Up) );
            
            // Check down
            checkY = curY - 1;
            if (checkY >= 0 && IsUnvisited(curX, checkY))
                buffer.Add( (new Vector2Int(curX, checkY), Direction.Down) );
            
            // Check left
            checkX = curX - 1;
            if (checkX >= 0 && IsUnvisited(checkX, curY))
                buffer.Add( (new Vector2Int(checkX, curY), Direction.Left) );

            //return;
            if (buffer.Count > 0 || !parameters.Connectiveness.RandomBool(_random)) return;
            
            // Check right
            checkX = curX + 1;
            if (checkX < width && maze.Cells[checkX, curY].Connectable)
                buffer.Add( (new Vector2Int(checkX, curY), Direction.Right) );
            
            // Check up
            checkY = curY + 1;
            if (checkY < height && maze.Cells[curX, checkY].Connectable)
                buffer.Add( (new Vector2Int(curX, checkY), Direction.Up) );
            
            // Check down
            checkY = curY - 1;
            if (checkY >= 0 && maze.Cells[curX, checkY].Connectable)
                buffer.Add( (new Vector2Int(curX, checkY), Direction.Down) );
            
            // Check left
            checkX = curX - 1;
            if (checkX >= 0 && maze.Cells[checkX, curY].Connectable)
                buffer.Add( (new Vector2Int(checkX, curY), Direction.Left) );

            if (buffer.Count == 0) return;

            Vector2Int connectCell = buffer.ElementAt(_random.Next(buffer.Count)).pos;
            
            ClearMutualWalls(maze, currentCellPos, connectCell);
            
            buffer.Clear();

            bool IsUnvisited(int x, int y)
            {
                ref MazeCell curCell = ref maze.Cells[x, y];
                return (!curCell.IsVisited() || (curCell.CornerOfBigRoom && parameters.ExitsFromBigRoom.RandomBool(_random))) && curCell.Connectable;
            }
        }
        
        private void ClearMutualWalls(Maze maze, Vector2Int prevCell, Vector2Int curCell)
        {
            if (prevCell == UndefV2 || prevCell == curCell) return;
            Direction prevToCurDir = DirectionUtils.GetDirection2Pos(prevCell, curCell);
            
            ref MazeCell prevCellRef = ref maze.Cells[prevCell.x, prevCell.y];
            prevCellRef.TurnOffWall(prevToCurDir);
            prevCellRef.AppearAsUnvisited = false;
            
            ref MazeCell curCellRef = ref maze.Cells[curCell.x, curCell.y];
            curCellRef.TurnOffWall(prevToCurDir.GetOppositeDir());
            curCellRef.AppearAsUnvisited = false;
        }
        
        // TODO: Finish exit placement
        public MazeExitResult PlaceAnExit(Maze maze, MazeExitParameters exitParams)
        {
            ExitCorner exitCorner = (ExitCorner)_random.Next(0, 4);
            Direction direction;
            Direction dir1 = exitCorner < ExitCorner.BottomLeft ? Direction.Up : Direction.Down;
            Direction dir2 = (int)exitCorner % 2 == 0 ? Direction.Left : Direction.Right;
            bool vertFit  = exitParams.ExitWidth <= maze.Width && exitParams.ExitHeight <= maze.Height;
            bool horizFit = exitParams.ExitWidth <= maze.Height && exitParams.ExitHeight <= maze.Width;
            if (vertFit && horizFit)
                direction = AdvRandom.GetBool(_random, 128) ? dir1 : dir2;
            else if (vertFit)
                direction = dir1;
            else if (horizFit)
                direction = dir2;
            else throw new Exception("Exit couldn't fit in a maze!");
            Vector2Int roomSize = DirectionUtils.RotateSizeToDir(new Vector2Int(exitParams.ExitWidth, exitParams.ExitHeight), direction);
            var roomMinMax = ExitCornerUtils.GetMazeCornerRoomMinMax(exitCorner, roomSize, maze);
            //Debug.Log(direction);
            PlaceRoomMinMax(maze, roomMinMax.min, roomMinMax.max, RoomMode.ExitRoom, direction, null);
            
            FixMinMax(ref roomMinMax);
            Vector2Int dirVector = DirectionUtils.DirectionToVector(direction);
            Vector2 exitDoorPos = (direction.IsMin() ? roomMinMax.max : roomMinMax.min) + dirVector * exitParams.ExitDoorPosition;
            if (direction.IsHorizontal())
                exitDoorPos.y = (roomMinMax.min.y + roomMinMax.max.y) / 2f;
            else
                exitDoorPos.x = (roomMinMax.min.x + roomMinMax.max.x) / 2f;

            float exitDoorAngle = DirectionUtils.DirectionToAngleDeg(direction);

            RectInt roomRect = new RectInt{ min = roomMinMax.min, max = roomMinMax.max };
            roomRect.size += Vector2Int.one;
            //Debug.Log($"Rect: {roomRect.size} | Size: {roomSize}");
            return new MazeExitResult{ RoomRect = roomRect, DoorPosition = exitDoorPos, DoorAngle = exitDoorAngle};

            void FixMinMax(ref (Vector2Int min, Vector2Int max) rect)
            {
                if (rect.min.x > rect.max.x)
                    (rect.max.x, rect.min.x) = (rect.min.x, rect.max.x);
                if (rect.min.y > rect.max.y)
                    (rect.max.y, rect.min.y) = (rect.min.y, rect.max.y);
            }
        }

        private enum RoomMode { RandomRoom, ExitRoom }

        private void PlaceRooms(Maze maze, MazeGeneratorParameters parameters)
        {
            HashSet<Vector2Int> roomCornersBuffer = new();
            HashSet<RectInt> rooms = new();
            int maxRoomSize = parameters.BigRoomSizeRange.GetMaxComponent();
            int maxRoomAmount = (maze.Width * maze.Height) / maxRoomSize.Squared();
            for (int i = 0; i < maxRoomAmount; i++)
            {
                if (!parameters.BigRoomChance.RandomBool(_random)) continue;
                Vector2Int roomSize = new Vector2Int(AdvRandom.Range(_random, parameters.BigRoomSizeRange),
                                                     AdvRandom.Range(_random, parameters.BigRoomSizeRange));
                Vector2Int roomPos = new Vector2Int(_random.Next(1, maze.Width - roomSize.x - 1),
                                                    _random.Next(1, maze.Height - roomSize.y - 1));
                RectInt roomRect = new RectInt(roomPos, roomSize);
                bool overlappingOtherRoom = roomRect.Overlaps(maze.Exit.RoomRect);
                if (overlappingOtherRoom) continue;
                foreach (var room in rooms)
                {
                    if (roomRect.Overlaps(room))
                    {
                        overlappingOtherRoom = true; break;
                    }
                }
                if (overlappingOtherRoom) continue;
                rooms.Add(roomRect);
                PlaceRoom(maze, roomPos, roomSize, RoomMode.RandomRoom, default, roomCornersBuffer);
            }
        }

        private void PlaceRoom(Maze maze, Vector2Int origin, Vector2Int size, RoomMode mode, Direction exitDir, HashSet<Vector2Int> roomCornersBuffer)
        {
            PlaceRoomMinMax(maze, origin, origin + size - Vector2Int.one, mode, exitDir, roomCornersBuffer);
        }
        
        private void PlaceRoomMinMax(Maze maze, Vector2Int minPos, Vector2Int maxPos, RoomMode mode, Direction exitDir, HashSet<Vector2Int> roomCornersBuffer)
        {
            //if (minPos.x == maxPos.x || minPos.y == maxPos.y) return;
            bool xFlipped = minPos.x > maxPos.x;
            if (xFlipped)
                (maxPos.x, minPos.x) = (minPos.x, maxPos.x);
            
            bool yFlipped = minPos.y > maxPos.y;
            if (yFlipped)
                (maxPos.y, minPos.y) = (minPos.y, maxPos.y);

            for (int x = minPos.x; x <= maxPos.x; x++)
            {
                for (int y = minPos.y; y <= maxPos.y; y++)
                {
                    ref MazeCell curCell = ref maze.Cells[x, y];
                    if (x != minPos.x) curCell.WallLeft = false;
                    if (x != maxPos.x) curCell.WallRight = false;
                    if (y != minPos.y) curCell.WallDown = false;
                    if (y != maxPos.y) curCell.WallUp = false;
                    if (mode == RoomMode.RandomRoom && IsCorner(x, y))
                    {
                        curCell.CornerOfBigRoom = true;
                        if (x > 0 && x < maze.Width - 1 && y > 0 && y < maze.Height - 1 && HasConnectableNeighbours(x, y))
                        {
                            roomCornersBuffer.Add(new Vector2Int(x, y));
                        }
                    }
                    else if (mode == RoomMode.ExitRoom)
                    {
                        bool isExitRoomEntrance = IsExitRoomEntrance(x, y);
                        curCell.CornerOfBigRoom = isExitRoomEntrance;
                        curCell.Connectable = isExitRoomEntrance;
                        curCell.AppearAsUnvisited = isExitRoomEntrance;
                    }
                }
            }

            if (mode == RoomMode.RandomRoom)
            {
                Vector2Int guarRoomExitPos = roomCornersBuffer.ElementAt(_random.Next(roomCornersBuffer.Count));
                maze.Cells[guarRoomExitPos.x, guarRoomExitPos.y].AppearAsUnvisited = true;
                roomCornersBuffer.Clear();
            }
            
            bool IsCorner(int x, int y)
            {
                return x == minPos.x || x == maxPos.x || y == minPos.y || y == maxPos.y;
            }

            bool HasConnectableNeighbours(int x, int y)
            {
                bool horizCheckBoth = false, vertCheckBoth = false;
                sbyte horizCheckDir = 0, vertCheckDir = 0;
                if (minPos.x == maxPos.x) { horizCheckBoth = true; }
                else
                {
                    switch (x)
                    {
                        case var _ when x == minPos.x: horizCheckDir = -1; break;
                        case var _ when x == maxPos.x: horizCheckDir =  1; break;
                        default: horizCheckDir = 0; break;
                    }
                }
                if (minPos.y == maxPos.y) { vertCheckBoth = true; }
                else
                {
                    switch (y)
                    {
                        case var _ when y == minPos.y: vertCheckDir = -1; break;
                        case var _ when y == maxPos.y: vertCheckDir =  1; break;
                        default: vertCheckDir = 0; break;
                    }
                }
                
                bool result = false;
                if (horizCheckBoth) result |= CellCheck(x + 1, y) || CellCheck(x - 1, y);
                else if (horizCheckDir != 0) result |= CellCheck(x + horizCheckDir, y);
                
                if (vertCheckBoth) result |= CellCheck(x, y + 1) || CellCheck(x, y - 1);
                else if (vertCheckDir != 0) result |= CellCheck(x, y + vertCheckDir);
                return result;

                bool CellCheck(int checkX, int checkY)
                {
                    ref MazeCell cell = ref maze.Cells[checkX, checkY];
                    if (cell.CornerOfBigRoom && cell.AppearAsUnvisited)
                    {
                        ClearMutualWalls(maze, new Vector2Int(x, y), new Vector2Int(checkX, checkY));
                        cell.AppearAsUnvisited = false;
                    }
                    return cell.Connectable && !cell.CornerOfBigRoom;
                }
            }

            bool IsExitRoomEntrance(int x, int y)
            {
                //const Direction undefDir = (Direction)4;
                if (minPos.x == maxPos.x)
                {
                    if (exitDir.IsHorizontal()) return true;
                }
                else
                {
                    switch (x)
                    {
                        case var _ when x == minPos.x:
                            if (exitDir == Direction.Right) return true;
                            break;
                        case var _ when x == maxPos.x:
                            if (exitDir == Direction.Left) return true;
                            break;
                    }
                }
                if (minPos.y == maxPos.y)
                {
                    if (exitDir.IsVertical()) return true;
                }
                else
                {
                    switch (y)
                    {
                        case var _ when y == minPos.y:
                            if (exitDir == Direction.Up) return true;
                            break;
                        case var _ when y == maxPos.y:
                            if (exitDir == Direction.Down) return true;
                            break;
                    }
                }
                return false;
            }
        }

        private void PostFixUnvisitedCells(Maze maze, MazeGeneratorParameters parameters, List<(Vector2Int pos, Direction dir)> unvCellsBuffer)
        {
            int prevX = -1, prevY = -1;
            //bool resetXYAfterFix = false;
            //int resX = 0, resY = 0;
            for (int x = 0; x < maze.Width; x++)
            {
                for (int y = 0; y < maze.Height; y++)
                {
                    ref MazeCell curCell = ref maze.Cells[x, y];
                    
                    if (!curCell.IsVisited())
                    {
                        RecheckPos:
                        if (prevX != -1)
                        {
                            int xDiff = x - prevX, yDiff = y - prevY;
                            Vector2Int pathStartVector = Vector2Int.zero;
                            if (xDiff != 0) pathStartVector.x = xDiff;
                            else if (yDiff != 0) pathStartVector.y = yDiff;
                            else
                                throw new Exception("Prev position was set but is equal to the current cell (something really bad happened!).");
                            GeneratePathLoop(maze, parameters, new Vector2Int(x, y) - pathStartVector, DirectionUtils.VectorToDirection(pathStartVector), unvCellsBuffer);
                            prevX = x; prevY = y;
                            /*if (resetXYAfterFix)
                            {
                                x = resX; y = resY;
                                resetXYAfterFix = false;
                            }*/
                        }
                        else
                        {
                            int prevSX = -1, prevSY = -1;
                            for (int sX = x; sX < maze.Width; sX++)
                            {
                                for (int sY = y; sY < maze.Height; sY++)
                                {
                                    ref MazeCell curSCell = ref maze.Cells[sX, sY];
                                    if (!curSCell.Connectable) continue;
                                    if (curSCell.IsVisited())
                                    {
                                        if (prevSX != -1)
                                        {
                                            prevX = sX; prevY = sY;
                                            //resetXYAfterFix = true;
                                            //resX = x; resY = y;
                                            x = prevSX; y = prevSY;
                                            goto RecheckPos;
                                        }
                                    }
                                    else
                                    {
                                        prevSX = sX; prevSY = sY;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (curCell.Connectable)
                        {
                            prevX = x; prevY = y;
                        }
                    }
                }
            }
        }
    }

    [Serializable]
    public struct MazeGeneratorParameters
    {
        [Min(8)] public int Width;
        [Min(8)] public int Height;
        public Percent Curvature;
        public Percent Connectiveness;
        public Vector2Int BigRoomSizeRange;
        public Percent BigRoomChance;
        public Percent ExitsFromBigRoom;
    }

    [Serializable]
    public struct MazeExitParameters
    {
        [Min(1)] public int ExitWidth;
        [Min(1)] public int ExitHeight;
        public int ExitDoorPosition;
    }
    public struct MazeExitResult
    {
        public RectInt RoomRect;
        public float DoorAngle;
        public Vector2 DoorPosition;
    }
    
    [Serializable]
    public struct MazeMiscParameters
    {
        [Min(1)] public int Keys;
        [Min(0)] public int Bricks;
    }
}
