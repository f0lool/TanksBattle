using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventCamera : ControllerCutsceneEvent
{

    [SerializeField] private CameraObject target;

    protected override void Execute()
    {
        target.Select();
    }
}
