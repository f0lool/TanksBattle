using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventMono : ControllerCutsceneEvent
{
    [SerializeField] private MonoBehaviour target;
    [SerializeField] private bool active;

    protected override void Execute()
    {
        target.enabled = active;
    }

}

