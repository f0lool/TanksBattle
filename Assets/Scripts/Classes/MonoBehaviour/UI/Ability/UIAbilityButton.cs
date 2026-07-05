using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class UIAbilityButton : UIButton {
    private LevelMaster level;
  [SerializeField]  private TMP_Text text, hint;
    [SerializeField] private GameObject info;
    public void SetLevel(LevelMaster level) {

        if (this.level != null && this.level.Ability != null) {
            AbilityDataHolder.Default[0].OnChange -= OnChange;
        }

        this.level = level;
        if (level.Ability == null) {
            gameObject.SetActive(false);
        } else {
            gameObject.SetActive(true);
            hint.SetText(SC.sc.language.Get(AbilityDataHolder.Default[0].activationDesc));
            OnChange(level.Ability.Count);
            AbilityDataHolder.Default[0].OnChange += OnChange;
        }
    }
    protected override void Awake() {
        base.Awake();
        info.SetActive(false);
    }
    private void OnDestroy() {
        if (this.level != null && this.level.Ability != null) {
            AbilityDataHolder.Default[0].OnChange -= OnChange;
        }
    }
    private void OnChange(int obj) {
        text.SetText("x" + obj.ToString());
        text.color = obj > 0 ? Color.white : Color.red;
    }

    public override void Show(bool animate = true) {
        // base.Show(animate);
        if (level.Ability != null) {
            gameObject.SetActive(true);
            OnChange(level.Ability.Count);
        }
        info.SetActive(false);
    }
    public override void Hide(bool animate = true) {
        //base.Hide(animate);
        //if (level.Ability != null)
            gameObject.SetActive(false);
        info.SetActive(false);
    }
    public override void Click() {
        if (level.Ability.Count > 0) {
            //  Hide();
            info.SetActive(true);
            gameObject.SetActive(false);
            level.Ability.Execute(() => { info.SetActive(false); });
        } else {
            var shop = UIManager.Default[UIState.Shop] as UIPanelShop;
            shop.SelectTab(2);
            UIManager.Default.CurrentState = UIState.Shop;       
            shop.HideTabs();

        }
    }
}
