using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathSound : DeathAction
{
    [SerializeField] private string sound;
    protected override void OnDeath(DamageStruct damage)
    {
        SoundHolder.Default.PlayFromSoundPack(sound);
    }
}