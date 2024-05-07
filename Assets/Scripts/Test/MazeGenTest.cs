using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using KRL.Core.MazeGen;
using KRL.Core.MazeGen.Builders;
using KRL.Core.MazeGen.Enums;
using SinexProgs.Utils.Vector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

public class MazeGenTest : MonoBehaviour
{
    public enum BadMazeCheckMode { UnvisitedCells, KeysScarcity }
    
    public MazeGeneratorParameters Parameters;
    public MazeExitParameters ExitParameters;
    public MazeMiscParameters MiscParameters;
    public MazeGenTestCell CellPrefab;
    public GameObject KeyPrefab;
    //public GameObject KeyPrefab;
    public int Seed;
    public bool UseSeed = false;
    //public bool Recursion = false;
    [Space]
    public bool BadMazeSearch;
    public int MaxIterations = 500;
    public BadMazeCheckMode CheckMode;
    [Space]
    public bool PostCheck = true;
    public bool LogInTicks;
    [FormerlySerializedAs("planarBuilder")] [Space]
    public PlanarMazeBuilder PlanarBuilder;
    //[Header("Gizmos")]
    //public Direction rotDirection = Direction.Right;
    //public float rotDelay = 1f;
    
    private MazeGenerator _mazeGen;
    private Maze _maze;
    [SerializeField, HideInInspector]private MazeGenTestCell[,] _cellGrid = new MazeGenTestCell[0, 0];
    [SerializeField, HideInInspector]private List<GameObject> _keys = new List<GameObject>();
    
    private void Start()
    {
        RegenerateMaze();
    }

    private Stopwatch _sw = new Stopwatch();

    public Maze GetMaze() => _maze;
    
    public void RegenerateMaze()
    {
        unsafe
        {
            print(Marshal.SizeOf<MazeCell>(new MazeCell(0, 0)));
        }
        _sw.Restart();
        if (BadMazeSearch)
        {
            SearchBadMaze();
        }
        else
        {
            _mazeGen = UseSeed ? new MazeGenerator(Seed) : new MazeGenerator();
            _maze = _mazeGen.GenerateMaze(Parameters, ExitParameters, MiscParameters, PostCheck);
        }
        _sw.Stop();
        var genTime = LogInTicks ? _sw.ElapsedTicks : _sw.ElapsedMilliseconds;
        
        _sw.Restart();
        CleanupMaze();
        PlaceMaze();
        _sw.Stop();
        var placeTime = LogInTicks ? _sw.ElapsedTicks : _sw.ElapsedMilliseconds;

        string timeMeasure = LogInTicks ? "ticks" : "ms";
        print($"Labyrinth generated in {genTime.ToString()} {timeMeasure} and placed in {placeTime.ToString()} {timeMeasure}. Summary time: {(genTime + placeTime).ToString()} {timeMeasure}");
        /*for (Direction j = 0; j <= Direction.Left; j++)
        {
            print($"Dir: {j.ToString()} | Opposite: {j.GetOppositeDir()} | Neighbor: {j.GetNeighborDir()}");
        }*/

        /*RectInt a = new RectInt(1, 1, 2, 2);
        RectInt b = new RectInt(2, 2, 2, 2);
        
        Debug.Log($"a: {RectToString(a)} | b: {RectToString(b)} | Overlaps: {a.Overlaps(b)}");

        string RectToString(RectInt rect)
        {
            return $"Min: {rect.min} | Max: {rect.max}";
        }*/
    }

    /*private void OnDrawGizmosSelected()
    {
        RectInt a = new RectInt(1, 1, 2, 2);
        RectInt b = new RectInt(2, 2, 2, 2);

        Gizmos.color = Color.green;
        Gizmos.DrawCube(a.center.ToVector3() - new Vector3(0.5f, 0f, 0.5f), a.size.ToVector3Int());
        Gizmos.DrawCube(b.center.ToVector3() - new Vector3(0.5f, 0f, 0.5f), b.size.ToVector3Int());
    }*/
    
    //private float d_PrevTime;
    //private Vector2Int d_PrevVec = new Vector2Int(1, 4);
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        float time = Time.realtimeSinceStartup * 5f;
        float xPos = Mathf.Repeat(Mathf.Floor(time / Parameters.Height), Parameters.Width);
        float yPos = Mathf.Repeat(time, Parameters.Height);
        Gizmos.DrawSphere(new Vector3(xPos, 0f, yPos), 0.5f);

        if (_maze != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawCube(_maze.Exit.RoomRect.center.ToVector3() - new Vector3(0.5f, 0f, 0.5f),
                _maze.Exit.RoomRect.size.ToVector3Int());
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(_maze.Exit.DoorPosition.ToVector3(), 0.5f);
            Quaternion dirRot = Quaternion.Euler(0f, _maze.Exit.DoorAngle, 0f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(_maze.Exit.DoorPosition.ToVector3(Vec2Comp.X, Vec2Comp.Value, Vec2Comp.Y, 0.5f),
                dirRot * Vector3.forward);
            
            var curChunk = _maze.Chunks[0][0];
            int perimeter = curChunk.GetPerimeter();
            for (int i = 0; i < perimeter; i++)
            {
                Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
                if (i == (int)time % perimeter)Gizmos.color = new Color(0f, 0.5f, 1f, 0.5f);
                Gizmos.DrawSphere(curChunk.GetBorderPos(i).ToVector3Int(), 0.25f);
            }
        }

        /*if (d_PrevTime <= Time.realtimeSinceStartup)
        {
            d_PrevTime = Time.realtimeSinceStartup + rotDelay;
            d_PrevVec = DirectionUtils.RotateVectorToDir(d_PrevVec, rotDirection);
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(Vector3.zero, ((Vector2)d_PrevVec).ToVector3());*/
    }

    private void SearchBadMaze()
    {
        for (int i = 0; i < MaxIterations; i++)
        {
            int curSeed = (UseSeed ? Seed : Environment.TickCount) + i;
            _mazeGen = new MazeGenerator(curSeed);
            _maze = _mazeGen.GenerateMaze(Parameters, ExitParameters, MiscParameters, PostCheck);
            if (BadMaze(_maze))
            {
                print($"Bad Maze Seed: {curSeed}");
                return;
            }
        }
        print("No Bad Mazes found!");

        bool BadMaze(Maze maze)
        {
            switch (CheckMode)
            {
                case BadMazeCheckMode.UnvisitedCells:
                    foreach (var cell in maze.Cells)
                    {
                        if (!cell.IsVisited()) return true;
                    }
                    break;
                case BadMazeCheckMode.KeysScarcity:
                    if (maze.KeyPositions.Count < 6) return true;
                    break;
            }
            
            return false;
        }
    }
    
    public void CleanupMaze()
    {
        if (PlanarBuilder != null)
        {
            PlanarBuilder.DEBUG_ClearPrevChunks();
        }
        foreach (var cell in _cellGrid) if (cell != null) DestroyImmediate(cell.gameObject);
        foreach (var key in _keys) if (key != null) DestroyImmediate(key);
        _cellGrid = new MazeGenTestCell[0, 0];
        _keys.Clear();
    }

    private void PlaceMaze()
    {
        if (PlanarBuilder != null)
        {
            _maze.SetChunks(PlanarBuilder.BuildMaze(_maze));
            return;
        }
        _cellGrid = new MazeGenTestCell[Parameters.Width, Parameters.Height];
        for (int x = 0; x < Parameters.Width; x++)
        {
            for (int y = 0; y < Parameters.Height; y++)
            {
                var newCell = Instantiate(CellPrefab, new Vector3(x, 0f, y), Quaternion.identity);
                _cellGrid[x, y] = newCell;
                newCell.MatchCell(_maze.Cells[x, y]);
            }
        }

        foreach (var keyPos in _maze.KeyPositions)
        {
            _keys.Add(Instantiate(KeyPrefab, keyPos.ToVector3Int(), Quaternion.identity));
        }
    }
}