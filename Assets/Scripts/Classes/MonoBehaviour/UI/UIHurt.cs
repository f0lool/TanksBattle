using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHurt : UIElement
{

    [SerializeField] private AnimationCurve alphaCurve;
    [SerializeField] private float alphaDuration;
    private Tween anim;

    private void Awake()
    {

    }
    public override void Show(bool animate = true)
    {
        if (!enabled)
        {
            enabled = true;
            canvas.enabled = group.interactable = true;
            group?.DOKill();
            if (animate)
            {
                group.alpha = 0f;
                PlayAnim();
            }
            else
                group.alpha = 1f;
            OnShow?.Invoke();

        }
    }
    public override void Hide(bool animate = true)
    {
        anim?.Kill();
        if (enabled)
        {
            enabled = false;
            group.interactable = false;
            group?.DOKill();
            if (animate)
            {
                group.DOFade(0f, duration).OnComplete(() => canvas.enabled = false);
            }
            else
            {
                group.alpha = 0f;
                canvas.enabled = false;
            }
            OnHide?.Invoke();
        }
    }
    private void PlayAnim()
    {
        anim?.Kill();
        anim = DOTween.To(() => 0f,
    (v) =>
    {
        float a = alphaCurve.Evaluate(v);
        group.alpha = a;


    },
    1f, alphaDuration).SetEase(Ease.Linear, 0.25f).OnComplete(() => { Hide(); });


    }
}
