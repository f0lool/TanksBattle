using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class UIPVPButton : UIButton
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private string locale;
    [SerializeField] private UIHint hint;
    [SerializeField] private GameObject lcikIcon;
    private UnityAction action;
    private bool Check => LevelManager.Default.Stage.CurrentLevelCount < GameData.Default.gameShowPvpAfterLevel;
    private void Start() {
        text.SetText(SC.sc.language.Get(locale));
        hint.enabled = false;
        lcikIcon.gameObject.SetActive(Check);
    }
    public override void AddListener(UnityAction action) {
        if (Check)
            this.action += action;
        else base.AddListener(action);
    }
    public override void RemoveListener(UnityAction action) {
        if (Check)
            this.action -= action;
        else base.AddListener(action);
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        lcikIcon.gameObject.SetActive(Check);
        hint.HideHint();
    }
    
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        hint.HideHint();
    }
    public override void Click() {
        if(Check) {
           if(hint.Active)
                hint.HideHint();
           else
                hint.ShowHint();
        } else {
            lcikIcon.gameObject.SetActive(Check);
            hint.HideHint();
            action?.Invoke();
        }
    }
}
