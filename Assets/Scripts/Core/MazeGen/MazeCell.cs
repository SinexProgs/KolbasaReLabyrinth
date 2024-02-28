using System;
using System.Runtime.CompilerServices;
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
        public bool PathfindingOpened
        {
            get => (Flags & MCF.PathfindingOpened) == MCF.PathfindingOpened; set => Flags = value ? Flags | MCF.PathfindingOpened : Flags & ~MCF.PathfindingOpened;
        }
        public bool PathfindingClosed
        {
            get => (Flags & MCF.PathfindingClosed) == MCF.PathfindingClosed; set => Flags = value ? Flags | MCF.PathfindingClosed : Flags & ~MCF.PathfindingClosed;
        }
        public bool WallUpMeshed
        {
            get => (Flags & MCF.WallUpMeshed) == MCF.WallUpMeshed; set => Flags = value ? Flags | MCF.WallUpMeshed : Flags & ~MCF.WallUpMeshed;
        }
        public bool WallRightMeshed
        {
            get => (Flags & MCF.WallRightMeshed) == MCF.WallRightMeshed; set => Flags = value ? Flags | MCF.WallRightMeshed : Flags & ~MCF.WallRightMeshed;
        }
        public bool WallDownMeshed
        {
            get => (Flags & MCF.WallDownMeshed) == MCF.WallDownMeshed; set => Flags = value ? Flags | MCF.WallDownMeshed : Flags & ~MCF.WallDownMeshed;
        }
        public bool WallLeftMeshed
        {
            get => (Flags & MCF.WallLeftMeshed) == MCF.WallLeftMeshed; set => Flags = value ? Flags | MCF.WallLeftMeshed : Flags & ~MCF.WallLeftMeshed;
        }
        #endregion
        
        public (MazeCell cell1, Direction dir1, MazeCell cell2, Direction dir2) PrevCell;

        public ushort GCost;
        public ushort HCost;
        public int FCost => GCost + HCost;

        public MazeCell NCell1, NCell2, NCell3, NCell4, NCell5, NCell6, NCell7, NCell8;
        private byte _nCellsCount;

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

        public bool GetWallMeshed(Direction direction)
        {
            switch (direction)
            {
                case Direction.Up:    return WallUpMeshed;
                case Direction.Right: return WallRightMeshed;
                case Direction.Down:  return WallDownMeshed;
                case Direction.Left:  return WallLeftMeshed;
                default: throw new IndexOutOfRangeException("Invalid wall index!");
            }
        }
        public void SetWallMeshed(Direction direction, bool value)
        {
            switch (direction)
            {
                case Direction.Up:    WallUpMeshed    = value; break;
                case Direction.Right: WallRightMeshed = value; break;
                case Direction.Down:  WallDownMeshed  = value; break;
                case Direction.Left:  WallLeftMeshed  = value; break;
                default: throw new IndexOutOfRangeException("Invalid wall index!");
            }
        }
        
        public MazeCell GetNCell(int index)
        {
            switch (index)
            {
                case 0: return NCell1;
                case 1: return NCell2;
                case 2: return NCell3;
                case 3: return NCell4;
                case 4: return NCell5;
                case 5: return NCell6;
                case 6: return NCell7;
                case 7: return NCell8;
                default: throw new IndexOutOfRangeException("Invalid NCell index!");
            }
        }
        public void SetNCell(int index, MazeCell value)
        {
            switch (index)
            {
                case 0: NCell1 = value; _nCellsCount = 1; break;
                case 1: NCell2 = value; _nCellsCount = 2; break;
                case 2: NCell3 = value; _nCellsCount = 3; break;
                case 3: NCell4 = value; _nCellsCount = 4; break;
                case 4: NCell5 = value; _nCellsCount = 5; break;
                case 5: NCell6 = value; _nCellsCount = 6; break;
                case 6: NCell7 = value; _nCellsCount = 7; break;
                case 7: NCell8 = value; _nCellsCount = 8; break;
                default: throw new IndexOutOfRangeException("Invalid NCell index!");
            }
        }
        public void AddNCell(MazeCell value)
        {
            if (!ContainsNCell(value))
                SetNCell(_nCellsCount, value);
        }

        public bool ContainsNCell(MazeCell cell)
        {
            for (int i = 0; i < _nCellsCount; i++)
            {
                if (GetNCell(i) == cell) return true;
            }
            return false;
        }
        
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