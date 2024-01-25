using System;

namespace KRL.Core.MazeGen.Enums
{
    [Flags]
    public enum MazeCellFlags : byte
    {
        None = 0,
        WallUp = 1,
        WallRight = 2,
        WallDown = 4,
        WallLeft = 8,
        AppearAsUnvisited = 16,
        Connectable = 32,
        CornerOfBigRoom = 64,
        PathfindingClosed = 128,
        Default = 47,
    }
}