using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIArea : MonoBehaviour
{
    [SerializeField] private Graphic graphic;
    [SerializeField] protected float duration = 0.25f;
    private RectTransform rectTransform;
    protected bool isShowed = true;

    private void Awake()
    {
        rectTransform = transform as RectTransform;
    }
    public bool Contains(Vector2 point)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, point);
    }
    public virtual void Show(bool animate = true)
    {
        if (!isShowed)
        {
            isShowed = true;
            graphic?.DOKill();
            if (animate)
            {
                graphic.DOFade(1f, duration);
            }
            else
            {
                graphic.DOFade(1f, 0f);
            }
        }
    }

    public virtual void Hide(bool animate = true)
    {
        if (isShowed)
        {
            isShowed = false;
            graphic?.DOKill();
            if (animate)
            {
                graphic.DOFade(0f, duration);
            }
            else
            {
                graphic.DOFade(0f, 0f);
            }
        }

    }
}
