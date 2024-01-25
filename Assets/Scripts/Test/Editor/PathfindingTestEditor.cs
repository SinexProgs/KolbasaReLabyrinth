using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PathfindingTest))]
public class PathfindingTestEditor : Editor
{
    private PathfindingTest _pathfindTest;

    public void OnEnable()
    {
        if (_pathfindTest == null) _pathfindTest = (PathfindingTest)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Find path"))
        {
            _pathfindTest.FindPath();
        }
    }
}