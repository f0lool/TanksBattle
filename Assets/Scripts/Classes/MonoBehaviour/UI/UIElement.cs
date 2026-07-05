using System;
using UnityEngine;
using DG.Tweening;

public class UIElement : MonoBehaviour {
    [SerializeField] protected Canvas canvas;
    [SerializeField] protected CanvasGroup group;
    [SerializeField] protected float duration = 0.25f;

    public Action OnShow;
    public Action OnHide;

    public bool Interactable { get => group.interactable; set => group.interactable = value; }
    public float Duration => duration;
    public virtual void Show(bool animate = true) {
        //group.gameObject.SetActive(true);
        if (!enabled) {
            enabled = true;
            canvas.enabled = group.interactable = true;
            group?.DOKill();
            if (animate) {
                group.alpha = 0f;
               var t = group.DOFade(1f, duration);
                t.OnComplete(ShowInvoke);
            } else {
                group.alpha = 1f;
                ShowInvoke();
            }
           
            OnShow?.Invoke();

        }
    }
    protected virtual void ShowInvoke() {

    }
    public virtual void Hide(bool animate = true) {
        if (enabled) {
            //Debug.Log("Hide:" + animate + " " + this.gameObject.name);
            enabled = false;
            group.interactable = false;
            group?.DOKill();
            if (animate) {
                group.gameObject.SetActive(true);
                group.alpha = 1f;
                group.DOFade(0f, duration).OnComplete(() => {
                    canvas.enabled = false;
                    //group.gameObject.SetActive(false);
                    HideInvoke();
                });
            } else {
                group.alpha = 0f;
                canvas.enabled = false;
               // group.gameObject.SetActive(false);
                HideInvoke();
            }
            OnHide?.Invoke();
        }
    }
    protected virtual void HideInvoke() {

    }
}
