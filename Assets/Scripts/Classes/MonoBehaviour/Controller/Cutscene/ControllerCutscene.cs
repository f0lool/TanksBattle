using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutscene : ControllerCamera
{

    private float timeCounter;
    [SerializeField] private ControllerCutsceneHolder holder;
    public override bool AffectOnAverageProgress => false;
    public void ChangeHolder(ControllerCutsceneHolder holder)
    {
        this.holder = holder;
    }
    protected override bool HandleProcess()
    {
        
        if (holder.Evaluate(timeCounter))
        {
            progress = 1f;
            return base.HandleProcess();
        }
        else
            timeCounter += Time.deltaTime;
        return false;
    }
}
