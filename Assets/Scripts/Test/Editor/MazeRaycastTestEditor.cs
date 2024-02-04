using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MazeRaycastTest))]
public class MazeRaycastTestEditor : Editor
{
    private MazeRaycastTest _mazeRayTest;

    public void OnEnable()
    {
        if (_mazeRayTest == null) _mazeRayTest = (MazeRaycastTest)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Cast ray"))
        {
            _mazeRayTest.CastRay();
        }
    }
}