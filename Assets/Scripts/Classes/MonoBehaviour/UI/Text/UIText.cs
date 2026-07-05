using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIText : MonoBehaviour {
    [SerializeField] protected TextMeshProUGUI info;
    [SerializeField] protected Text info1;
    [SerializeField, TextArea(1, 2)] private string preText;
    [SerializeField, TextArea(1, 2)] private string afterText;

    public string AfterText {
        get {
            return sc.language.Get(afterText);
        }
        set => afterText = value;
    }
    public string PreText {
        get {
            return sc.language.Get(preText);
        }
        set => preText = value;
    }


    private void OnEnable() {
        if (info != null) {
            info.enabled = true;

        }
        if (info1 != null) {
            info1.enabled = true;

        }
    }
    private void OnDisable() {
        if (info != null) {
            info.enabled = false;
        }
        if (info1 != null) {
            info1.enabled = false;
        }
    }

    public Color color {
        get {
            if (info != null) {
                return info.color;
            }
            return info1.color;
        }
        set {

            if (info != null) {
                info.color = value;
            }
            if (info1 != null) {
                info1.color = value;
            }
        }
    }
    public virtual void SetText(string text) {
        if (info != null) {
            info.text = $"{PreText}{text}{AfterText}";
        }
        if (info1 != null) {
            info1.text = $"{PreText}{text}{AfterText}";
        }
    }
    public virtual void SetText(string preText, string text, string afterText) {
        if (info != null) {
            info.text = $"{preText}{text}{afterText}";
        }
        if (info1 != null) {
            info1.text = $"{preText}{text}{afterText}";
        }
    }

}