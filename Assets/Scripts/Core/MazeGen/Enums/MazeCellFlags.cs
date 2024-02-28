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
        PathfindingOpened = 128,
        PathfindingClosed = 256,
        WallUpMeshed = 512,
        WallRightMeshed = 1024,
        WallDownMeshed = 2048,
        WallLeftMeshed = 4096,
        Default = 47,
    }
}