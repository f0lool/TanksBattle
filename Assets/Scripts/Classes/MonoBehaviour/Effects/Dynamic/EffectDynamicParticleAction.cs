using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectDynamicParticleAction : EffectDynamicAction
{
    [SerializeField] private ParticleSystem particle;
    public override void Execute()
    {
        particle.Play();
    }

    public override void Stop()
    {
        particle.Stop(true);
    }
}
