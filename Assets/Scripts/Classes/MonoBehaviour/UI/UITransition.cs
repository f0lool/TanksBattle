using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITransition : MonoBehaviour
{
    [SerializeField] private UIElement splash;
    [SerializeField] private SpriteRenderer image;
    [SerializeField] private SpriteMask mask;
    public event Action OnFill;
    private Action onComplete;
    private Action onEnd;
    private bool inTransition;

    public bool InTransition => inTransition;
    private void Awake() {
        mask.transform.localScale = Vector2.zero;
    }
    private void Start()
    {
        image.enabled = true;
        Camera cam = CinemachineBrain.Default.Camera;
        transform.SetParent(cam.transform);
        transform.localPosition = Vector3.forward * (cam.nearClipPlane + 0.01f);
        transform.localRotation = Quaternion.identity;
        float size = (Mathf.Tan(0.5f * cam.fieldOfView) * 0.01f * 4f) * 2f;
        transform.localScale = Vector3.one * size;
        LevelManager.Default.OnLevelLoaded += OnLevel;
    }
    private void OnDestroy() {
        LevelManager.Default.OnLevelLoaded -= OnLevel;
    }
    private void OnLevel(LevelMaster master) {
        
        splash.Hide();
        mask.transform.DOScale(1f, .5f) .SetEase(Ease.InQuad).OnComplete(() => { onEnd?.Invoke(); onEnd = null; inTransition = false; });
    }

    public void Execute(Action onComplete, Action onEnd)
    {
        if (!inTransition)
        {
            inTransition = true;
            this.onComplete = onComplete;
            this.onEnd = onEnd;
            mask.transform.DOScale(0f, .5f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    OnFill?.Invoke();                
                    this.onComplete?.Invoke();
                    this.onComplete = null;
                });
        }
    }
    public void Execute()
    {
        if (!inTransition)
        {
            inTransition = true;
            mask.transform.DOScale(0f, .5f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                OnFill?.Invoke(); 
                inTransition = false;
                mask.transform.DOScale(1f, .5f)
                    .SetEase(Ease.InQuad);
            });
        }
    }
}
