using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using KRL.Core.Pathfinding;
using SinexProgs.Utils.Vector;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class PathfindingTest : MonoBehaviour
{
    public MazeGenTest MazeGenerator;
    public Vector2Int startPos;
    public Vector2Int endPos;

    private Path _path = new Path();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(startPos.ToVector3Int(), 0.25f);
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(endPos.ToVector3Int(), 0.25f);
        
        Gizmos.color = Color.green;
        for (int i = 0; i < _path.PointsCount; i++)
        {
            Vector3 curPoint = _path.GetPoint(i).ToVector3Int();
            if (i < _path.PointsCount - 1)
                Gizmos.DrawLine(curPoint, _path.GetPoint(i+1).ToVector3Int());
            
            #if UNITY_EDITOR
                UnityEditor.Handles.Label(curPoint, i.ToString());
            #endif
        }
    }

    private Stopwatch _sw = new Stopwatch();
    public void FindPath()
    {
        _sw.Restart();
        Pathfinding.CalculatePath(MazeGenerator.GetMaze(), startPos, endPos, _path);
        _sw.Stop();
        
        print(_path.PointsCount);
        
        Debug.Log($"Path found in {_sw.ElapsedMilliseconds.ToString()} ms ({_sw.ElapsedTicks.ToString()} ticks)");
    }
}
