using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MazeGenTest))]
public class MazeGenTestEditor : Editor
{
    private MazeGenTest _mazeGenTest;

    public void OnEnable()
    {
        if (_mazeGenTest == null) _mazeGenTest = (MazeGenTest)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Regenerate maze"))
        {
            _mazeGenTest.RegenerateMaze();
        }
        if (GUILayout.Button("Cleanup maze"))
        {
            _mazeGenTest.CleanupMaze();
        }
    }
}