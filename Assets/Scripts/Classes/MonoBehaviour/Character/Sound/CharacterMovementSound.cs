using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class CharacterMovementSound : ConstantSound {
    [SerializeField] private Character character;
    [SerializeField] private string soundPackName = "Movement";
    private bool inMove;

    private void Start() {
        SoundHolder.Default.OnSFXToggleChange += OnSFXToggleChange;
        var soundPack = SoundHolder.Default.GetSoundPack(soundPackName).sounds[0];
        OnSFXToggleChange();
        SetSound(soundPack.clip, soundPack.volume);

        character.Movement.OnMoveChange += OnMoveChange;
        OnMoveChange(character.Movement.HasMovement);

    }
    private void OnDestroy() {
        SoundHolder.Default.OnSFXToggleChange -= OnSFXToggleChange;
        character.Movement.OnMoveChange -= OnMoveChange;
    }
    private void OnMoveChange(bool move) {
        if (move != inMove) {
            if (move)
                Play();
            else
                Stop();
            inMove = move;
        }
    }
    private void OnSFXToggleChange() {
        bool toggle = sc.audio.IsSoundOpen();
        if (toggle) {
            if (inMove)
                Play();
            source.mute = false;
        } else {
            ForceStop();
            source.mute = true;
        }
    }
}
