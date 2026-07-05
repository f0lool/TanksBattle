using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupAimation : MonoBehaviour
{
    [SerializeField] private float scale = 1.1f,duration = 1f;
    [SerializeField] private Vector3 offset = Vector3.up;
    [SerializeField] private Ease ease;
    private Tween anim;
    private Vector3 defScale, defPos;
    private void Awake() {
        defScale = transform.localScale;
        defPos = transform.localPosition;
    }
    private void OnEnable() {
        var seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMove(defPos+ offset, duration));
        seq.Join(transform.DOScale(defScale* scale, duration));
        seq.SetEase(ease).SetLoops(-1, LoopType.Yoyo);
        anim = seq;
    }
    private void OnDisable() {
        anim?.Kill();
        transform.localScale = defScale;
        transform.localPosition = defPos;
    }
}
