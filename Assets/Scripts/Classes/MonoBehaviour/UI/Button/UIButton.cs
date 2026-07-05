using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIButton : MonoBehaviour {
    [SerializeField] protected Button button;
    [SerializeField] protected float duration = 0.25f;
    protected bool locked;
    protected bool isShowed = true;
    public System.Action<bool> OnInteractableChange;
    public System.Action OnClickAction;

    public virtual bool Interactable {
        get => button.interactable;
        set {
            if (button.interactable != value && !locked) {
                button.interactable = value;
                OnInteractableChange?.Invoke(value);
            }
        }
    }
    public bool Lock { get => locked; set { locked = value; } }

    protected virtual void Awake() {
        button.onClick.AddListener(Click);
    }
    public virtual void Show(bool animate = true) {
        if (!isShowed) {
            isShowed = true;
            button.targetGraphic?.DOKill();
            if (animate) {
                button.targetGraphic.DOFade(1f, duration);
            } else {
                button.targetGraphic.DOFade(1f, 0f);
            }
        }
    }

    public virtual void Hide(bool animate = true) {
        if (isShowed) {
            isShowed = false;
            button.targetGraphic?.DOKill();
            if (animate) {
                button.targetGraphic.DOFade(0f, duration);
            } else {
                button.targetGraphic.DOFade(0f, 0f);
            }
        }

    }

    public virtual void SetColor(Color color) {
        button.image.color = color;
    }
    public virtual void AddListener(UnityAction action) {
        button.onClick.AddListener(action);
    }
    public virtual void RemoveListener(UnityAction action) {
        button.onClick.RemoveListener(action);
    }
    public void RemoveAllListeners() {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(Click);
    }
    [ContextMenu("Click")]
    public virtual void Click() {
        OnClickAction?.Invoke();
    }

}