using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectDynamicTracer : EffectDynamic
{
    [SerializeField] private LineRenderer line;
    public void SetPoints(Vector3 from,Vector3 to)
    {
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
    }
    protected override void OnExecute()
    {
        base.OnExecute();
        line.SetPosition(0,Vector3.Lerp(line.GetPosition(0), line.GetPosition(1), 10f * Time.deltaTime));
    }

}
