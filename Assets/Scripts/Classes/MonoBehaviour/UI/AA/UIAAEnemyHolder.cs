using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAAEnemyHolder : MonoBehaviour {
    [SerializeField] private Image img;
    public void Show() {
       
    }

    public void SetAlpha(float v) {
        var color = img.color;
        color.a = v;
        img.color = color;
    }
}
