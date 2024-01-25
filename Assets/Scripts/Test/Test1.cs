using System.Collections;
using System.Collections.Generic;
using SinexProgs.Utils.Random;
using UnityEngine;

public class Test1 : MonoBehaviour
{
    public int iterations = 1000;
    public Percent what;
    public BytePercent whatByte;

    [ContextMenu("ASS")]
    public void Test()
    {
        int trues = 0;
        int falses = 0;
        for (int i = 0; i < iterations; i++)
        {
            if (whatByte.RandomBool()) trues++;
            else falses++;
        }
        Debug.Log($"Trues: {trues * 100 / (float)iterations}% || Falses: {falses * 100 / (float)iterations}%");
    }
}