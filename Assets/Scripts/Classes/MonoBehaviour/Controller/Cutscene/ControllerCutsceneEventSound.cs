using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventSound : ControllerCutsceneEvent
{
    [SerializeField] private string sound;

    protected override void Execute()
    {
            SoundHolder.Default.PlayFromSoundPack(sound);
    }
}
