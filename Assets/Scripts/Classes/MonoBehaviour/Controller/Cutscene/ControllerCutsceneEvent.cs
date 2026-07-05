using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ControllerCutsceneEvent : MonoBehaviour
{
    [SerializeField] private float time;
    private bool complete;

    public bool Check(float time)
    {
        if(!complete && time >= this.time)
        {
            complete = true;
            Execute();
            return true;
        }
        return complete;
    }
    protected abstract void Execute();
}
