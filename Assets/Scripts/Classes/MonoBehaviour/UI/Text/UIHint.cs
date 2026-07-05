using SC;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHint : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {

    [SerializeField] protected GameObject hint;
    [SerializeField] private float pressTime = 1.5f;
    
    private bool isPressing;
    private float nextPress;
    public event System.Action<bool> OnHintState;
    public bool Active => hint.activeSelf;
    public void OnPointerDown(PointerEventData eventData) {

        if (enabled) {
            isPressing = true;
            nextPress = Time.time + pressTime;
        }
    }
    public void OnPointerUp(PointerEventData eventData) {
        if (enabled)
            isPressing = false;
    }
    public void ShowHint() {
        HintState(true);
    }
    public void HideHint() {
        HintState(false);
    }
    private void LateUpdate() {
        if (isPressing) {
            if (Time.time >= nextPress) {
                isPressing = false;
                
                HintState(!hint.activeSelf);
            }
        }
    }
    protected virtual void HintState(bool state) {
        hint.gameObject.SetActive(state);
        OnHintState?.Invoke(state);
    }
}
