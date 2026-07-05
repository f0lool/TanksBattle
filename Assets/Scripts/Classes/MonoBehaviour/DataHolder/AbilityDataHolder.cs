using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ProjectileDataHolder;

[CreateAssetMenu(menuName = "Scriptables/AbilityData")]
public class AbilityDataHolder : DataHolder {
    #region Singleton

    private static AbilityDataHolder _default;
    public static AbilityDataHolder Default => _default;
    public override void Init() {
        _default = this;
    }
    #endregion

    [System.Serializable]
    public class AbilitySlot {
        public string name = "NAME", desc = "DESC", activationDesc = "ACT_DESC";
        public Sprite icon;
        public long cost;
        public System.Action<int> OnChange;
        public float uiScale = 1f;
        public int Count {
            get => SC.sc.localStorage.GetObject<int>($"PREFS_AbilityCount{name}", 0, true);
            set { SC.sc.localStorage.SetObject($"PREFS_AbilityCount{name}", value, true); OnChange?.Invoke(value); }
        }
    }

    [SerializeField] private AbilitySlot[] slots;
    public event System.Action<AbilitySlot> OnSelectChange;
    public AbilitySlot this[int id] {
        get {
            return slots[GetCorrectIndex(id)];
        }
    }
    public bool HasAvailable(long money) {
        for (int i = 0; i < slots.Length; i++) {
            if (slots[i].cost <= money)
                return true;
        }
        return false;
    }
    public int GetCorrectIndex(int id) {
        return (int)Mathf.Repeat(id, slots.Length);
    }
    public int Count => slots.Length;

    private int selectedSlotIndex = 0;

    public int SelectedSlotIndex {
        get => selectedSlotIndex; set { selectedSlotIndex = value; }
    }
    public AbilitySlot Selected => slots[SelectedSlotIndex];
    public AbilitySlot Select(int id) {
        OnSelectChange?.Invoke(this[id]);
        return this[id];
    }
    public AbilitySlot Select(ShopDisplayInfo info) {
        SelectedSlotIndex = info.id;
        OnSelectChange?.Invoke(this[info.id]);
        return this[info.id];
    }
    public List<ShopDisplayInfo> GetInfos() {
        var list = new List<ShopDisplayInfo>();
        for (int i = 0; i < slots.Length; i++) {
            var s = slots[i];
            list.Add(new ShopDisplayInfo() {
                icon = s.icon,
                isSelected = (i == SelectedSlotIndex),
                isSold = true,
                id = i,
                name = sc.language.Get(s.name),
                desc = sc.language.Get(s.desc),
                cost = s.cost,
                count = s.Count,
                uiScale = s.uiScale,
            });

        }
        return list;
    }

    public bool Buy(ShopDisplayInfo info) {
        
            var s = this[info.id];

            bool isSuccess = sc.pay.ReduceGold(s.cost, true, sc.pay.EventType.Other);
            if (isSuccess) {
                s.Count++;
                SelectedSlotIndex = info.id;
                return true;
            }
            return false;
        }
    

    public bool Upgrade(ShopDisplayInfo info) {
        return false;
    }
}
