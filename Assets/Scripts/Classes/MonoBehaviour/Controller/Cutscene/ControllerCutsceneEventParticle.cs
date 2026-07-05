using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventParticle : ControllerCutsceneEvent
{
    [SerializeField] private ParticleSystem target;
    protected override void Execute()
    {
        target.Play(true);
    }
}
