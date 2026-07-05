using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventAnimation : ControllerCutsceneEvent
{
    [SerializeField] private Animator target;
    [SerializeField] private string animationName;
    [SerializeField] private float normalizedTime;

    protected override void Execute()
    {
        target.CrossFade(animationName, normalizedTime);
    }
}
