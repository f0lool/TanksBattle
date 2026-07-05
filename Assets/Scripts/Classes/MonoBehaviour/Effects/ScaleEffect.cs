using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleEffect : MonoBehaviour
{
    private Tween anim;
   [SerializeField] private float scale;

    private void OnEnable() {
        transform.localScale = Vector3.one;
        anim = transform.DOScale(Vector3.one*scale,1f).SetEase(Ease.InOutBack).SetLoops(-1,LoopType.Yoyo);
    }
    private void OnDisable() {
        anim?.Kill();
    }
}
