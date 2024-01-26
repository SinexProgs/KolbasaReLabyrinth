using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using KRL.Core.Pathfinding;
using SinexProgs.Utils.Vector;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

public class PathfindingTest : MonoBehaviour
{
    public MazeGenTest MazeGenerator;
    [FormerlySerializedAs("startPos")] public Vector2Int StartPos;
    [FormerlySerializedAs("endPos")] public Vector2Int EndPos;
    public bool AutoUpdate;

    private Path _path = new Path();

    private Vector2Int _prevStartPos;
    private Vector2Int _prevEndPos;
    
    private void OnDrawGizmosSelected()
    {
        if (AutoUpdate && MazeGenerator.GetMaze() != null)
        {
            if (StartPos != _prevStartPos || EndPos != _prevEndPos)
            {
                _prevStartPos = StartPos;
                _prevEndPos = EndPos;
                FindPath();
            }
        }
        
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(StartPos.ToVector3Int(), 0.25f);
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(EndPos.ToVector3Int(), 0.25f);
        
        Gizmos.color = Color.green;
        for (int i = 0; i < _path.PointsCount; i++)
        {
            Vector3 curPoint = _path.GetPoint(i).ToVector3Int();
            if (i < _path.PointsCount - 1)
                Gizmos.DrawLine(curPoint, _path.GetPoint(i+1).ToVector3Int());
            
            #if UNITY_EDITOR
                UnityEditor.Handles.Label(curPoint, i.ToString());
                //startPos = VectorUtils.Round(UnityEditor.Handles.PositionHandle(UnityEditor.Handles.PositionHandleIds.@default, startPos.ToVector3Int(), Quaternion.identity).ToVector2(Vec3Comp.X, Vec3Comp.Z));
                //endPos = VectorUtils.Round(UnityEditor.Handles.PositionHandle(UnityEditor.Handles.PositionHandleIds.@default, endPos.ToVector3Int(), Quaternion.identity).ToVector2(Vec3Comp.X, Vec3Comp.Z));
            #endif
        }
    }

    private Stopwatch _sw = new Stopwatch();
    public void FindPath()
    {
        _sw.Restart();
        Pathfinding.CalculatePath(MazeGenerator.GetMaze(), StartPos, EndPos, _path);
        _sw.Stop();
        
        Debug.Log($"Path found in {_sw.ElapsedMilliseconds.ToString()} ms ({_sw.ElapsedTicks.ToString()} ticks)");
    }
}
