using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerOnActionSound : ControllerOnAction
{
    [SerializeField] private string sound;
    protected override void Execute()
    {
        SoundHolder.Default.PlayFromSoundPack(sound);
    }
}
