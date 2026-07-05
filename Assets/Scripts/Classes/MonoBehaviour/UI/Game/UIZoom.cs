using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIZoom : MonoBehaviour
{
    [SerializeField] private Vector2 range = new Vector2(1f,5f);
    [SerializeField] private TMP_Text info;
    [SerializeField] private Slider slider;

    public Slider Slider { get => slider; }

    private void Awake() {
        slider.onValueChanged.AddListener(OnValue);
        OnValue(slider.value);
    }
    private void OnValue(float p ) {
        info.SetText("x"+Mathf.Lerp(range.x,range.y,p).ToString("F1"));
    }
}
