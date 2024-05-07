using KRL.Core.MazeGen.Enums;
using UnityEngine;

public class CullingScanTest : MonoBehaviour
{
    public MazeGenTest MazeGenerator;
    public Vector2Int Position;
    public Direction Direction1;
    public Direction Direction2;

    public void Scan()
    {
        MazeGenerator.GetMaze().StartCullingScan(null, Position, Direction1, Direction2);
        foreach (var cell in MazeGenerator.GetMaze().Cells)
        {
            const MazeCellFlags mask = ~(MazeCellFlags.PathfindingClosed | MazeCellFlags.PathfindingOpened);
            cell.Flags &= mask;
        }
    }
}