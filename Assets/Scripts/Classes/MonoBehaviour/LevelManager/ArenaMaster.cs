using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ArenaMaster : MonoBehaviour
{
    [SerializeField] private ArenaPoint[] points;
    private int current = 0;
    private bool isFinished;
    public ArenaPoint Current => points[current];
    public bool IsFinished => isFinished;
    public int AliveCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < points.Length; i++)
            {
                count += points[i].AliveCount;
            }
            return count;
        } 
    }
    public float AlivePercent
    {
        get
        {
            float percent = 0;
            if (points.Length > 0)
            {
                for (int i = 0; i < points.Length; i++)
                {
                    percent += points[i].AlivePercent;
                }
                percent = percent / points.Length;
            }
            return percent;
        }
    }


    public bool Next()
    {
        if (current + 1 >= points.Length)
        {
            isFinished = true;
            return false;
        }
        else
        {
            current++;
            isFinished = false;
            return true;
        }
    }
#if UNITY_EDITOR
    [ContextMenu("Find All Points")]
    public void FindAllPoints()
    {
        points = GetComponentsInChildren<ArenaPoint>();
        EditorUtility.SetDirty(this);
    }
#endif
}

