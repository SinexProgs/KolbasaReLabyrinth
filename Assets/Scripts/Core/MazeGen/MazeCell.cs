using System;
using KRL.Core.MazeGen.Enums;
using UnityEngine;
using MCF = KRL.Core.MazeGen.Enums.MazeCellFlags;
using System.Runtime.InteropServices;
using KRL.Core.Pathfinding;

namespace KRL.Core.MazeGen
{
    [StructLayout(LayoutKind.Sequential)]
    public class MazeCell
    {
        public enum CellShape { DeadEnd, Straight, Corner, Single, Empty }

        public Vector2Int Position;
        public MazeCellFlags Flags;

        #region Properties
        public bool WallUp
        {
            get => (Flags & MCF.WallUp) == MCF.WallUp; set => Flags = value ? Flags | MCF.WallUp : Flags & ~MCF.WallUp;
        }
        public bool WallRight
        {
            get => (Flags & MCF.WallRight) == MCF.WallRight; set => Flags = value ? Flags | MCF.WallRight : Flags & ~MCF.WallRight;
        }
        public bool WallDown
        {
            get => (Flags & MCF.WallDown) == MCF.WallDown; set => Flags = value ? Flags | MCF.WallDown : Flags & ~MCF.WallDown;
        }
        public bool WallLeft
        {
            get => (Flags & MCF.WallLeft) == MCF.WallLeft; set => Flags = value ? Flags | MCF.WallLeft : Flags & ~MCF.WallLeft;
        }
        public bool AppearAsUnvisited
        {
            get => (Flags & MCF.AppearAsUnvisited) == MCF.AppearAsUnvisited; set => Flags = value ? Flags | MCF.AppearAsUnvisited : Flags & ~MCF.AppearAsUnvisited;
        }
        public bool Connectable
        {
            get => (Flags & MCF.Connectable) == MCF.Connectable; set => Flags = value ? Flags | MCF.Connectable : Flags & ~MCF.Connectable;
        }
        public bool CornerOfBigRoom
        {
            get => (Flags & MCF.CornerOfBigRoom) == MCF.CornerOfBigRoom; set => Flags = value ? Flags | MCF.CornerOfBigRoom : Flags & ~MCF.CornerOfBigRoom;
        }
        public bool PathfindingClosed
        {
            get => (Flags & MCF.PathfindingClosed) == MCF.PathfindingClosed; set => Flags = value ? Flags | MCF.PathfindingClosed : Flags & ~MCF.PathfindingClosed;
        }
        #endregion
        
        public (MazeCell cell1, Direction dir1, MazeCell cell2, Direction dir2) PrevCell;

        public ushort GCost;
        public ushort HCost;
        public int FCost => GCost + HCost;

        public MazeCell(int x, int y)
        {
            Position = new Vector2Int(x, y);
            Flags = MazeCellFlags.Default;
            PrevCell = (null, default, null, default);
        }
        
        public bool this[Direction direction]
        {
            get
            {
                switch (direction)
                {
                    case Direction.Up:    return WallUp;
                    case Direction.Right: return WallRight;
                    case Direction.Down:  return WallDown;
                    case Direction.Left:  return WallLeft;
                    default: throw new IndexOutOfRangeException("Invalid wall index!");
                }
            }

            set
            {
                switch (direction)
                {
                    case Direction.Up:    WallUp    = value; break;
                    case Direction.Right: WallRight = value; break;
                    case Direction.Down:  WallDown  = value; break;
                    case Direction.Left:  WallLeft  = value; break;
                    default: throw new IndexOutOfRangeException("Invalid wall index!");
                }
            }
        }

        public void TurnOffWall(Direction wall) => this[wall] = false;
        public void TurnOnWall(Direction wall) => this[wall] = true;

        //public void DisallowConnection() => Connectable = false;
        //public void AllowConnection() => Connectable = true;
        
        public void SetPrevCell(MazeCell prevCell, Direction prevCellDir, MazeCell prevPrevCell, Direction prevPrevCellDir) => PrevCell = (prevCell, prevCellDir, prevPrevCell, prevPrevCellDir);
        public void SetPrevCell((MazeCell cell, Direction dir) prevCell, (MazeCell cell, Direction dir) prevPrevCell) => PrevCell = (prevCell.cell, prevCell.dir, prevPrevCell.cell, prevPrevCell.dir);
        
        public bool IsVisited() => !AppearAsUnvisited && !(WallUp && WallRight && WallDown && WallLeft);

        public CellShape GetShape()
        {
            for (CellShape i = CellShape.DeadEnd; i < CellShape.Empty; i++)
            {
                switch (i)
                {
                    case CellShape.DeadEnd:
                        for (Direction j = 0; j <= Direction.Left; j++)
                        {
                            if (this[j] && this[j.GetOppositeDir()] && this[j.GetNeighborDir()]) return i;
                        }
                        break;
                    case CellShape.Straight:
                        for (Direction j = 0; j <= Direction.Left; j++)
                        {
                            if (this[j] && this[j.GetOppositeDir()]) return i;
                        }
                        break;
                    case CellShape.Corner:
                        for (Direction j = 0; j <= Direction.Left; j++)
                        {
                            if ((this[j] && this[j.GetNeighborDir()]) || (this[j] && this[j.GetNeighborDir().GetOppositeDir()])) return i;
                        }
                        break;
                    case CellShape.Single:
                        for (Direction j = 0; j <= Direction.Left; j++)
                        {
                            if (this[j]) return i;
                        }
                        break;
                }
            }
            return CellShape.Empty;
        }
        public int GetWallsCount()
        {
            int count = 0;
            for (Direction i = 0; i < Direction.Left; i++)
            {
                if (this[i]) count++;
            }
            return count;
        }

        public override string ToString()
        {
            return
                $"Up: {WallUp.ToString()} | Right: {WallRight.ToString()} | Down: {WallDown.ToString()} | Left: {WallLeft.ToString()} | AppearAsUnvisited: {AppearAsUnvisited.ToString()} | Connectable: {Connectable.ToString()} | CornerOfBigRoom: {CornerOfBigRoom.ToString()} | Shape: {GetShape().ToString()}";
        }
        public string ToString(bool newLines)
        {
            if (newLines)
            {
                return
                    $"Up: {WallUp.ToString()}\nRight: {WallRight.ToString()}\nDown: {WallDown.ToString()}\nLeft: {WallLeft.ToString()}\nAppearAsUnvisited: {AppearAsUnvisited.ToString()}\nConnectable: {Connectable.ToString()}\nCornerOfBigRoom: {CornerOfBigRoom.ToString()}\nShape: {GetShape().ToString()}";
            }
            else
            {
                return
                    $"Up: {WallUp.ToString()} | Right: {WallRight.ToString()} | Down: {WallDown.ToString()} | Left: {WallLeft.ToString()} | AppearAsUnvisited: {AppearAsUnvisited.ToString()} | Connectable: {Connectable.ToString()} | CornerOfBigRoom: {CornerOfBigRoom.ToString()} | Shape: {GetShape().ToString()}";
            }
        }
    }
}