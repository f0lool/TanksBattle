using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class UISetting : UIElement {
    [SerializeField] private UIButtonToggle musicButton, sfxButton;
    [SerializeField] private UIButton exitButton;
    private void Awake() {

        musicButton.AddListener(OnMusicClick);
        sfxButton.AddListener(OnSFXClick);
        exitButton.AddListener(OnExitClick);
    }
    private void Start() {
        musicButton.Toggle = sc.audio.IsMusicOpen();
        sfxButton.Toggle = sc.audio.IsSoundOpen();

    }
    private void OnMusicClick() {
        if (sc.audio.IsMusicOpen()) {
            sc.audio.CloseMusic();
            musicButton.Toggle = false;
        } else {
            sc.audio.OpenMusic();
            musicButton.Toggle = true;
        }
        SoundHolder.Default.OnMusicToggleChange?.Invoke();
    }
    private void OnSFXClick() {
        if (sc.audio.IsSoundOpen()) {
            sc.audio.CloseSound();
            sfxButton.Toggle = false;
        } else {
            sc.audio.OpenSound();
            sfxButton.Toggle = true;
        }
        SoundHolder.Default.OnSFXToggleChange?.Invoke();
    }
    private void OnExitClick() {
        Hide();

    }
}
