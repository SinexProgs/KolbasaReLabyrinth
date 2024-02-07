using System;

namespace KRL.Core.MazeGen.Enums
{
    [Flags]
    public enum MazeCellFlags : ushort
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
        WallUpMeshed = 256,
        WallRightMeshed = 512,
        WallDownMeshed = 1024,
        WallLeftMeshed = 2048,
        Default = 47,
    }
}