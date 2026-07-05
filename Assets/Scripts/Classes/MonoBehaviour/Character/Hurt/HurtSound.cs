using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtSound : HurtAction
{
    [SerializeField] private string sound;
    protected override void OnHurt(DamageStruct damage)
    {
        SoundHolder.Default.PlayFromSoundPack(sound);
    }
}
