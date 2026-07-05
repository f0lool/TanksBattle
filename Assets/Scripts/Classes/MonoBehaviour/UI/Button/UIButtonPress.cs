using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonPress : UIButton, IPointerDownHandler, IPointerUpHandler {
    private bool pressed;
    public bool Pressed => pressed;
    public void OnPointerDown(PointerEventData eventData) {
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData) {
        pressed = false;
    }
}
