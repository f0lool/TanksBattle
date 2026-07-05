using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class CharacterOrientationSound : ConstantSound {
    [SerializeField] private Character character;
    [SerializeField] private string soundPackName = "TowerRotation";
    private bool inRotate;

    private void Start() {
        SoundHolder.Default.OnSFXToggleChange += OnSFXToggleChange;
        var soundPack = SoundHolder.Default.GetSoundPack(soundPackName).sounds[0];
        OnSFXToggleChange();
        SetSound(soundPack.clip, soundPack.volume);


        character.Movement.Orientation.OnRotateChange += OnRotateChange;

        OnRotateChange(character.Movement.Orientation.HasRotation);

    }
    private void OnDestroy() {
        SoundHolder.Default.OnSFXToggleChange -= OnSFXToggleChange;
        character.Movement.Orientation.OnRotateChange -= OnRotateChange;
    }
    private void OnRotateChange(bool rotate) {
        if (rotate != inRotate) {
            if (rotate)
                Play();
            else
                Stop();
            inRotate = rotate;
        }
    }
    private void OnSFXToggleChange() {
        bool toggle = sc.audio.IsSoundOpen();
        if (toggle) {
            if (inRotate)
                Play();
            source.mute = false;

        } else {
            ForceStop();
            source.mute = true;
        }
    }
}
