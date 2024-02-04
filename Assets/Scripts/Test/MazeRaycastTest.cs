using System;
using System.Diagnostics;
using KRL.Core.MazeGen;
using SinexProgs.Utils.Vector;
using UnityEngine;

public class MazeRaycastTest : MonoBehaviour
{
    public MazeGenTest MazeGenerator;
    [Space]
    public Vector2Int Origin;
    public Vector2Int Direction;
    [Space]
    public bool Line;
    public float MaxLength = -1;
    public bool CompareToPhysics = false;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(Origin.ToVector3Int(), 0.5f);
        Gizmos.color = Color.blue;
        if (Line)
            Gizmos.DrawSphere(Direction.ToVector3Int(), 0.5f);
        else
            Gizmos.DrawSphere((Origin + Direction).ToVector3Int(), 0.5f);
    }

    private Stopwatch _sw = new Stopwatch();
    
    public void CastRay()
    {
        MazeRaycastHit hit;
        bool hitHit;
        if (Line)
        {
            _sw.Restart();
            hitHit = MazeGenerator.GetMaze().Linecast(Origin, Direction, out hit);
            _sw.Stop();
            print(hitHit);
            if (CompareToPhysics)
            {
                print($"Physics same: {hitHit == Physics.Linecast(Origin.ToVector3Int(), Direction.ToVector3Int())}");
            }
        }
        else
        {
            if (MaxLength < 0f)
            {
                _sw.Restart();
                hit = MazeGenerator.GetMaze().Raycast(Origin, Direction);
                _sw.Stop();
            }
            else
            {
                _sw.Restart();
                hitHit = MazeGenerator.GetMaze().Raycast(Origin, Direction, MaxLength, out hit);
                _sw.Stop();
                print(hitHit);
                if (CompareToPhysics)
                {
                    print($"Physics same: {hitHit == Physics.Raycast(Origin.ToVector3Int(), Direction.ToVector3Int(), MaxLength)}");
                }
            }
        }
        print(hit.Point);
        print(hit.WallsDir);
        print(hit.Cost);
        print(hit.Distance);
        print($"Ray casted in {_sw.ElapsedMilliseconds} ms ({_sw.ElapsedTicks} ticks)");
    }
}