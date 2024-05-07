using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CullingScanTest))]
public class CullingScanTestEditor : Editor
{
    private CullingScanTest _cullingScanTest;

    public void OnEnable()
    {
        if (_cullingScanTest == null) _cullingScanTest = (CullingScanTest)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Scan"))
        {
            _cullingScanTest.Scan();
        }
    }
}