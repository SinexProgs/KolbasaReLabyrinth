using System;
using KRL.Core.MazeGen;
using UnityEngine;

[Serializable]
public class MazeGenTestCell : MonoBehaviour
{
    public GameObject WallUp, WallRight, WallDown, WallLeft;

    private MazeCell _lastCell;

#if UNITY_EDITOR
    private int activeDistUpdateTimer = 0;
    private bool activeText;
    private void OnDrawGizmosSelected()
    {
        const float activeDist = 250;
        const int activeDistUpdateDelay = 15;
        
        if (activeText)
            UnityEditor.Handles.Label(transform.position, _lastCell.ToString(true));

        activeDistUpdateTimer--;
        if (activeDistUpdateTimer < 0)
        {
            activeDistUpdateTimer = activeDistUpdateDelay;
            float dist = (UnityEditor.SceneView.lastActiveSceneView.camera.transform.position - transform.position).sqrMagnitude;
            activeText = dist < activeDist;
        }
    }
#endif

    public void MatchCell(MazeCell cell)
    {
        _lastCell = cell;
        WallUp.SetActive(cell.WallUp);
        WallRight.SetActive(cell.WallRight);
        WallDown.SetActive(cell.WallDown);
        WallLeft.SetActive(cell.WallLeft);
    }
}