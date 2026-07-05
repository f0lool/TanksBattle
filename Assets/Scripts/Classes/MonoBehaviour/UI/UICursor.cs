using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
public class UICursor : MonoBehaviour {
    private CanvasGroup cursorImage;
    private Transform cursorTransform;
    private Vector3 scale;
    [Space]
    [SerializeField] private Ease clickEase = Ease.OutElastic;
    [SerializeField] public Text guideTip;
    private Tween tween;
    public Transform Transform => cursorTransform;
    public Vector3 Scale => scale;

    private Animator animator;
    private void Awake() {
        cursorImage = GetComponent<CanvasGroup>();
        cursorTransform = transform;
        scale = cursorTransform.localScale;
        animator = GetComponent<Animator>();
    }
    public void Hide() {
        cursorImage.alpha = 0;
        guideTip.transform.parent.gameObject.SetActive(false);
    }
    public void Show() {
        cursorImage.alpha = 255;
        guideTip.transform.parent.gameObject.SetActive(true);
    }

    public void PlayAnimator(string name) {
        if (animator == null) {
            animator = GetComponent<Animator>();
        }
        animator.speed = 1f;
        animator.Play(name);
        animator.Update(0);
    }
    public void StopAnimator(string name) {
        if (animator == null) {
            return;
        }
        animator.Play(name, 0, 0f);
        animator.speed = 0f;
        animator.Update(0);
    }
    public Tween PlayFade(float fade, float fadeTime) {
        return cursorImage.DOFade(fade, fadeTime);
    }
    public Tween PlayClick(float clickTime) {
        this.tween?.Kill();
        Sequence tween = DOTween.Sequence();

        tween.Append(DOTween.To(() => 0f,
            (v) => {
                cursorTransform.localScale = Vector3.LerpUnclamped(scale * 0.65f, scale, v);
            },
            1f, clickTime).SetEase(clickEase));
        tween.Append(cursorTransform.DOScale(scale, 0.0f));
        this.tween = tween;
        return tween;
    }
    public Tween PlayDown(float time) {
        tween?.Kill();

        tween = DOTween.To(() => 0f,
                (v) => {
                    cursorTransform.localScale = Vector3.LerpUnclamped(scale, scale * 0.65f, v);
                },
                1f, time).SetEase(Ease.Linear);
        return tween;
    }
    public Tween PlayUp(float time) {
        tween?.Kill();
        tween = DOTween.To(() => 0f,
                (v) => {
                    cursorTransform.localScale = Vector3.LerpUnclamped(scale * 0.65f, scale, v);
                },
                1f, time).SetEase(Ease.Linear);
        return tween;
    }
}
