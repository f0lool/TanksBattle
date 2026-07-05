using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMenuBoostButton : UIButtonToggle {
    [SerializeField] private Image icon;

    private void Start() {
        BoostDataHolder.Default.OnSelectChange += OnSelectChange;
    }
    private void OnDestroy() {
        BoostDataHolder.Default.OnSelectChange -= OnSelectChange;
    }

    private void OnSelectChange(BoostDataHolder.BoostSlot slot) {
        UpdateData();
    }

    public void UpdateData() {
        Toggle = BoostDataHolder.Default.HasAvailable(sc.pay.GetGold());
        var boost = BoostDataHolder.Default.GetBoost();
        if(boost != null) {
            icon.enabled = true;
            icon.sprite = boost.icon;
           // Interactable = false;
        }else {
            icon.enabled = false;
          //  Interactable = true;
        }
    }
}
