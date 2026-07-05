using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class UITutorialBase : UIElement {
    private const string PREFS_KEY_TUTORIAL_PASS = "TutorialPassed";

    private bool isActive;
    protected bool isFinished;
    protected UICursor cursor;
    protected Text guideTip;
    [SerializeField] private bool canPass = true;
    [SerializeField] private bool canRepeat = true;
    [SerializeField] private float timeToRepeat = 5f;
    [SerializeField] public Vector2 mainPanelOffsetPosition = new Vector2(0, 0);
    [SerializeField] public Vector2 subPanelOffsetPosition = new Vector2(0, 0);
    private float nextRepeat;
    public bool IsPassed => TutorialPassed;
    protected bool TutorialPassed {
        // get => PlayerPrefs.GetInt(PREFS_KEY_TUTORIAL_PASS + name, 0) == 1 && canPass;
        // set => PlayerPrefs.SetInt(PREFS_KEY_TUTORIAL_PASS + name, value ? 1 : 0) ;
        get => SC.sc.localStorage.GetObject<int>(PREFS_KEY_TUTORIAL_PASS + name, 0, true) == 1 && canPass;
        set => SC.sc.localStorage.SetObject(PREFS_KEY_TUTORIAL_PASS + name, value ? 1 : 0, true);
    }
    public bool IsActive => isActive;
    public bool IsFinished => isFinished;
    public virtual void SetCursor(UICursor cursor) {
        this.cursor = cursor;
    }
    public abstract bool ShowCondition();
    public abstract void Select();
    public abstract void Deselect();
    public override void Show(bool animate = true) {
        base.Show(animate);
        isActive = true;
    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        isActive = false;
        nextRepeat = timeToRepeat + Time.time;
    }
    public virtual void Repeat() {
        if (!isActive && Time.time >= nextRepeat && canRepeat) {
            Show();
        }
    }
    private void LateUpdate() {
        Repeat();
    }
}
