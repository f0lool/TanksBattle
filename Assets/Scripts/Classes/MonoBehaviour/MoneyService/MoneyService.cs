using System;
using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class MoneyService : MonoBehaviour {
    #region Singleton
    private static MoneyService _default;
    public static MoneyService Default => _default;
    #endregion

    private const string PREFS_MONEY = "PREFS_Money";

    private long bank;
    private long money;
    public Action OnMoneyChanged;

    private long PrefsMoney {
        // get => ulong.Parse(PlayerPrefs.GetString(PREFS_MONEY, "0"));
        // set => PlayerPrefs.SetString(PREFS_MONEY, value.ToString());
        get => SC.sc.localStorage.GetObject<long>(PREFS_MONEY, 10000, true);
        set => SC.sc.localStorage.SetObject(PREFS_MONEY, value, true);
    }

    private void Awake() {
        _default = this;
    }
    private void Start() {

        money = PrefsMoney;
        if (sc.pay.GetGold() < 1)
            sc.pay.AddGold(GameData.Default.startMoney, null);
    }


    public void AddMoney(long count) {

        PrefsMoney = money = (money + count);
        OnMoneyChanged?.Invoke();
    }
}
