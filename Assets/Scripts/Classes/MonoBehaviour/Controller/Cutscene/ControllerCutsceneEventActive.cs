using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventActive : ControllerCutsceneEvent
{
    [SerializeField] private GameObject target;
    [SerializeField] private bool active;

    protected override void Execute()
    {
        target.SetActive(active);
    }

}
