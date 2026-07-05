using DG.Tweening;
using UnityEngine;

public class UITip : MonoBehaviour {
    private Tween anim;
    [SerializeField] private float scale = 1.2f;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private Ease ease = Ease.InOutBack;

    private void OnEnable() {
        PlayAnim();
    }
    private void OnDisable() {
        anim?.Kill();
        transform.localScale = Vector3.one;
    }

    public void PlayAnim() {
        anim?.Kill();
        transform.localScale = Vector3.one;
        anim = transform.DOScale(scale, duration).SetEase(ease).SetLoops(-1, LoopType.Yoyo);

    }
}
