using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EffectInfoDynamic : EffectDynamic {
    [SerializeField] private TMP_Text info;
    [SerializeField] private TextMesh info1;
    [SerializeField] private GameObject criticlEffect;
    [SerializeField, TextArea(1, 2)] protected string preText;
    [SerializeField, TextArea(1, 2)] protected string afterText;

    public void IsCritical(bool isCritical) {
        if (isCritical) {
            if (criticlEffect != null) {
                criticlEffect.SetActive(true);
            }
        } else {
            if (criticlEffect != null) {
                criticlEffect.SetActive(false);
            }
        }
    }
    public void SetText(string text) {
        if (info1 != null) {
            info1.text = $"{preText}{text}{afterText}";
            info1.color = Color.white;
            return;
        }
        if (info != null) {
            info.text = $"{preText}{text}{afterText}";
            info.color = Color.white;
            return;
        }
    }
    public void SetText(string text, Color color) {
        if (info1 != null) {
            info1.text = $"{preText}{text}{afterText}";
            info1.color = color;
            return;
        }
        if (info != null) {
            info.text = $"{preText}{text}{afterText}";
            info.color = color;
            return;
        }
    }
}
