using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIBoostHealButton : UIButton {
    private Character player;
    private BoostDataHolder.BoostSlot boost;

    public void SetPlayer(Character player) {

        this.player = player;
    }

    public void UpdateData() {

        var boost = BoostDataHolder.Default.GetBoost();
        if (boost != null && boost.type == BoostType.Heal) {
            this.boost = boost;
            gameObject.SetActive(true);
        } else
            gameObject.SetActive(false);
    }
    public override void Click() {
        this.player.Health += this.player.MaxHealth * boost.value;
        gameObject.SetActive(false);
    }
}
