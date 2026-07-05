using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIProgressBar : UIElement
{
    [SerializeField] private Image progress;
    [SerializeField] private float speed = 4f;
    [SerializeField] private bool reverse;
    [SerializeField] private bool useGradient;
    [SerializeField] private Gradient gradient;
    [Header("Animation")]
    [SerializeField] protected Ease ease = Ease.OutElastic;
    [SerializeField] protected float animDur = 0.75f;
    private float targetProgress;
    private Tween tween;

    public event System.Action<float> OnPercentChange;
    public event System.Action OnFinish;


    public Image ProgressImage => progress;
    public virtual float Percent 
    { 
        get => progress.fillAmount; 
        set
        {
            value = Mathf.Clamp01(value);
            if (progress.fillAmount != value)
            {
                progress.fillAmount = value;
                if (useGradient)
                    progress.color = gradient.Evaluate(value);
                OnPercentChange?.Invoke(value);
            }
        } 
    }
    public bool Finished => progress.fillAmount == targetProgress;
    public void SetProgressDirect(float percent)
    {
        percent = Mathf.Clamp01(reverse ? 1f - percent : percent); 
        Percent = targetProgress = percent;
    }
    public void SetProgress(float percent)
    {
        percent = Mathf.Clamp01(reverse ? 1f-percent: percent);
        targetProgress = percent;
        if (progress.fillAmount == targetProgress)
            OnFinish?.Invoke();
    }
    public void PlayBubble()
    {
        tween?.Kill();
        tween = DOTween.To(() => 0f,
            (v) =>
            {
                transform.localScale = Vector3.LerpUnclamped(Vector3.one * 0.5f, Vector3.one, v);
            },
            1f, animDur).SetEase(ease, 0.25f);
        // moneyBlast.Play();
    }
    private void LateUpdate()
    {
        if(progress.fillAmount != targetProgress)
        {
            Percent = Mathf.MoveTowards(progress.fillAmount, targetProgress, speed * Time.deltaTime);
            if (progress.fillAmount == targetProgress)
                OnFinish?.Invoke();
        }
    }
}
