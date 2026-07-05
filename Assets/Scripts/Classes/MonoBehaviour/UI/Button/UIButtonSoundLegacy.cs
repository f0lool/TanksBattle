using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundLegacy : MonoBehaviour {
    [SerializeField] private Button button;
    [SerializeField] private string sound = "UIClick";

    private void Awake() {
        button.onClick.AddListener(OnClickAction);
    }
    private void OnDestroy() {
        button.onClick.RemoveListener(OnClickAction);
    }
    private void OnClickAction() {
        //按钮点击的声音
        SoundHolder.Default.PlayFromSoundPack(sound);

    }
}