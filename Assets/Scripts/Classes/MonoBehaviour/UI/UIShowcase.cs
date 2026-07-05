using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class UIShowcase : UIElement
{
    
    [SerializeField] private TMP_Text info;
    [SerializeField] private float angular = 30f;
    [SerializeField] private float scaleDuration = 1f;
    [SerializeField] private float timeToHide = 2f;
    [SerializeField] private Transform[] targetScale;
    [SerializeField] private Transform[] targetRotation;

    private float rotation;
    private float nextTime ;
    private Tween anim;
    public void SetName(string name)
    {
        info.SetText(name);
    }
    public override void Show(bool animate = true)
    {
        if (!enabled)
        {
            enabled = true;
            canvas.enabled = group.interactable = true;
            group?.DOKill();
            nextTime = Time.time + scaleDuration+ timeToHide;
            if (animate)
            {
                group.alpha = 0f;
                group.DOFade(1f, duration);
                for (int i = 0; i < targetScale.Length; i++)
                {
                    targetScale[i].localScale = Vector3.zero;
                }
                anim?.Kill();
                anim = DOTween.To(() => 0f,
                    (v) =>
                    {
                        for (int i = 0; i < targetScale.Length; i++)
                        {
                            targetScale[i].localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, v);
                        }
                    },
                    1f, scaleDuration).SetEase(Ease.OutBack, 0.25f);
            }
            else
            {
                for (int i = 0; i < targetScale.Length; i++)
                {
                    targetScale[i].localScale = Vector3.one;
                }
                group.alpha = 1f;
            }

            OnShow?.Invoke();

        }

    }
    public override void Hide(bool animate = true)
    {
        if (enabled)
        {
            enabled = false;
            group.interactable = false;
            group?.DOKill();
            if (animate)
            {
                for (int i = 0; i < targetScale.Length; i++)
                {
                    targetScale[i].localScale = Vector3.one;
                }
                anim?.Kill();
                anim = DOTween.To(() => 0f,
                    (v) =>
                    {
                        for (int i = 0; i < targetScale.Length; i++)
                        {
                            targetScale[i].localScale = Vector3.LerpUnclamped(Vector3.one, Vector3.zero, v);
                        }
                    },
                    1f, duration).SetEase(Ease.InBack, 0.25f);

                group.alpha = 1f;
                group.DOFade(0f, duration).OnComplete(() => canvas.enabled = false);
            }
            else
            {
                group.alpha = 0f;
                for (int i = 0; i < targetScale.Length; i++)
                {
                    targetScale[i].localScale = Vector3.zero;
                }
                canvas.enabled = false;
            }
            OnHide?.Invoke();
        }
    }
    private void LateUpdate()
    {
        for (int i = 0; i < targetRotation.Length; i++)
        {
            rotation += angular * Time.deltaTime;
            targetRotation[i].localRotation = Quaternion.AngleAxis(rotation, Vector3.forward);
        }
        if (Time.time >= nextTime)
            Hide();
    }
}
