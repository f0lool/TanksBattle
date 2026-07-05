using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;
public class UITextMoney : UIText {
    private void Start() {
        OnMoneyChanged();
        MoneyService.Default.OnMoneyChanged += OnMoneyChanged;
    }

    private void OnDestroy() {
        MoneyService.Default.OnMoneyChanged -= OnMoneyChanged;
    }


    private void OnMoneyChanged() {
        SetText(sc.pay.GetGold().ToString());
    }
}
