using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITargetHolder : MonoBehaviour
{
    private bool marked;
    [SerializeField] private Image target,cross;
    [SerializeField] private Color active, inactive;
    private Tween markAnim;
    public void Mark()
    {
        if (!marked)
        {
            marked = true;
            cross.enabled = true;
            markAnim?.Kill();
            markAnim = DOTween.To(() => 0f,
                (v) =>
                {
                    target.color = Color.Lerp(active, inactive, v);
                    cross.transform.localScale = Vector3.LerpUnclamped(Vector3.one * 0.5f, Vector3.one, v);
                },
                1f, 1f).SetEase(Ease.OutElastic, 0.25f);

        }
    }
    public void Restore()
    {
        marked = false;
        target.color = active;
        cross.enabled = false;
        markAnim?.Kill();
        cross.transform.localScale = Vector3.one;
    }
}
