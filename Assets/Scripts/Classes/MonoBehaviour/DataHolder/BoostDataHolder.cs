using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum BoostType {
    None = -1,
    Heal =0 ,
    Reload = 1,
    Damage = 2,
}

[CreateAssetMenu(menuName = "Scriptables/BoostData")]
public class BoostDataHolder : DataHolder {
    #region Singleton

    private static BoostDataHolder _default;
    public static BoostDataHolder Default => _default;
    public override void Init() {
        _default = this;
    }
    
    #endregion
    [System.Serializable]
    public class BoostSlot {
        public string name = "NAME";
        public string desc = "DESC";
        public BoostType type;
        public long cost;
        public Sprite icon;
        public float value = 1f;
    }

    [SerializeField] private BoostSlot[] slots;
    public event System.Action<BoostSlot> OnSelectChange;

    public BoostSlot[] Raw => slots;
    public BoostSlot this[int id] {
        get {
            return slots[id];
        }
    }
    public bool HasAvailable(long money) {

        if(SelectedSlotIndex >= 0)
            return false;

        for (int i = 0; i < slots.Length; i++) {
            if (slots[i].cost <= money)
                return true;
        }
        return false;
    }
    public int Count => slots.Length;
    public int SelectedSlotIndex {
        get => SC.sc.localStorage.GetObject<int>($"PREFS_BoostSlot", -1, true);
        set => SC.sc.localStorage.SetObject($"PREFS_BoostSlot", value, true);
    }
    public BoostSlot Selected { get { var i = SelectedSlotIndex; if (i >= 0 && i < slots.Length) return slots[SelectedSlotIndex]; else return null; }  }
    public BoostSlot Select(int id) {
        SelectedSlotIndex = id;
        OnSelectChange?.Invoke(this[id]);
        return this[id];
    }
    public BoostSlot Select(BoostSlot id) {
        for (int i = 0; i < slots.Length; i++) {
            if (slots[i].type == id.type) {
                SelectedSlotIndex = i;
                OnSelectChange?.Invoke(this[i]);
                return id;
            }
        }
        return null;
    }
    public BoostSlot GetBoost() {
        var s = SelectedSlotIndex;
        if(s == -1) return null;
        else
            return slots[s];
    }
    public BoostSlot[] GetRandom(int count) {
        BoostSlot[] r = new BoostSlot[slots.Length];
        
        for (int i = 0; i < r.Length; i++) {
           r[i] = slots[i];
        }
        r.Shuffle();
        BoostSlot[] b = new BoostSlot[count];
        for (int i = 0; i < r.Length && i < b.Length; i++) {
            b[i] = r[i];
        }
        return b;
    }

    public void Clear() {
        SelectedSlotIndex = -1;
        OnSelectChange?.Invoke(null);
    }
}