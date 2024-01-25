using UnityEngine;

namespace KRL.Core.MazeGen.Enums
{
    public enum ExitCorner { TopLeft, TopRight, BottomLeft, BottomRight }

    public static class ExitCornerUtils
    {
        public static Vector2Int GetMazeCornerPos(ExitCorner corner, Maze maze)
        {
            Vector2Int pos = Vector2Int.zero;
            pos.x = (int)corner % 2 == 0 ? 0 : maze.Width - 1;
            pos.y = corner > ExitCorner.TopRight ? 0 : maze.Height - 1;
            return pos;
        }
        
        public static (Vector2Int min, Vector2Int max) GetMazeCornerRoomMinMax(ExitCorner corner, Vector2Int roomSize, Maze maze)
        {
            bool xLeft = (int)corner % 2 == 0;
            bool yBottom = corner > ExitCorner.TopRight;
            Vector2Int minPos = Vector2Int.zero;
            minPos.x = xLeft   ? 0 : maze.Width  - 1;
            minPos.y = yBottom ? 0 : maze.Height - 1;
            Vector2Int maxPos = Vector2Int.zero;
            maxPos.x = xLeft   ? roomSize.x - 1 : maze.Width - roomSize.x;
            maxPos.y = yBottom ? roomSize.y - 1 : maze.Height - roomSize.y;
            return new (minPos, maxPos);
        }
    }
}