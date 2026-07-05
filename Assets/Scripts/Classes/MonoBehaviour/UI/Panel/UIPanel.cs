using System;
using UnityEngine;
using DG.Tweening;



public abstract class UIPanel : UIElement {
    public abstract UIState State { get; }
    public GameObject adObj;

    protected virtual void Awake() {
        LevelManager.Default.OnLevelLoaded += OnLevelLoaded;
        LevelManager.Default.OnLevelPreLoad += OnLevelPreLoad;
    }
    protected virtual void OnDestroy() {
        LevelManager.Default.OnLevelLoaded -= OnLevelLoaded;
        LevelManager.Default.OnLevelPreLoad -= OnLevelPreLoad;
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        if (adObj != null) adObj.SetActive(true);
    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        if (adObj != null) adObj.SetActive(false);
    }
    protected virtual void OnLevelLoaded(LevelMaster level) { }
    protected virtual void OnLevelPreLoad(bool has, LevelMaster level) { }
}