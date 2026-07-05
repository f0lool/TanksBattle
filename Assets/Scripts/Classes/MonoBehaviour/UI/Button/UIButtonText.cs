using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonText : UIButton {
    [SerializeField] private Text info;
    [SerializeField] private Text info1;
    [SerializeField, TextArea] private string preText = "ADD ", afterText = " <sprite index=0>";

    public Text Info => info;
    public Text Info1 => info1;

    public override void SetColor(Color color) {

        if (info != null) {
            info.color = color;
        }
        if (info1 != null) {
            info1.color = color;
        }
    }



    public override void Show(bool animate = true) {
        if (!isShowed) {
            base.Show(animate);
            if (info != null) {
                info?.DOKill();
                if (animate) {
                    info.DOFade(1f, duration);
                } else {
                    var color = info.color;
                    color.a = 1f;
                    info.color = color;
                }
                return;
            }
            if (info1 != null) {
                info1?.DOKill();
                if (animate) {
                    info1.DOFade(1f, duration);
                } else {
                    var color = info1.color;
                    color.a = 1f;
                    info1.color = color;
                }
                return;
            }
        }
    }
    public override void Hide(bool animate = true) {
        if (isShowed) {
            base.Hide(animate);
            if (info != null) {
                info?.DOKill();
                if (animate) {
                    info.DOFade(0f, duration);
                } else {
                    var color = info.color;
                    color.a = 0f;
                    info.color = color;
                }
                return;
            }
            if (info1 != null) {
                info1?.DOKill();
                if (animate) {
                    info1.DOFade(0f, duration);
                } else {
                    var color = info1.color;
                    color.a = 0f;
                    info1.color = color;
                }
                return;
            }
        }
    }

    public void UpdateText(string text) {
        if (info != null) {
            info.text = $"{text}";
            return;
        }
        if (info1 != null) {
            info1.text = text;
            return;
        }
    }
    public void UpdateTextDirect(string text) {
        if (info != null) {
            info.text = $"{text}";
            return;
        }
        if (info1 != null) {
            info1.text = $"{text}";
            return;
        }
    }
}
