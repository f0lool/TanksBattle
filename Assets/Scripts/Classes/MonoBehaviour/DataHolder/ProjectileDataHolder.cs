using SC;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptables/ProjectileData")]
public class ProjectileDataHolder : DataHolder
{
    #region Singleton

    private static ProjectileDataHolder _default;
    public static ProjectileDataHolder Default => _default;
    public override void Init() {
        _default = this;
    }
    #endregion

    [System.Serializable]
    public class ProjectileSlot {
        public string name = "NAME",desc = "DESC";
        public Projectile projectile;
        public bool isHoming;
        public bool isFire = false;
        public long projectileCost;
        public int projectileCount;
        public bool infinity;
        [Space, Header("Upgrade")]
        [Min(2)] public int maxLevel = 10;
        public Vector2 damageScale = new Vector2(1.25f, 2f);
        public Vector2 fireTime = new Vector2(0, 0);
        public Vector2 fireDamagePerSecond = new Vector2(0, 0);
        public Sprite icon;
        public float uiScale = 1f;
        [SerializeField] private long upgradeCost = 100;

        
        public bool IsMaxLevel => Level >= maxLevel;
        public long UpgradeCost => (long)Level * upgradeCost;
        public int Level {
            get => SC.sc.localStorage.GetObject<int>($"PREFS_CharacterLevel{projectile.name}", 1, true);
            set => SC.sc.localStorage.SetObject($"PREFS_CharacterLevel{projectile.name}", Mathf.Clamp(value, 1, 10), true);
        }

        public int Count {
            get => SC.sc.localStorage.GetObject<int>($"PREFS_ProjectileCount{projectile.name}", 0, true);
            set => SC.sc.localStorage.SetObject($"PREFS_ProjectileCount{projectile.name}", Mathf.Clamp(value, 0, 100), true);
        }

        public bool IsSold {
            get => SC.sc.localStorage.GetObject<bool>($"PREFS_CharacterSold{projectile.name}", projectileCost == 0, true);
            set => SC.sc.localStorage.SetObject($"PREFS_CharacterSold{projectile.name}", value, true);
        }

        public Projectile Spawn() {
            var c = Instantiate(projectile);
            
            AppendUpgrade(c);
            return c;
        }

        public void AppendUpgrade(Projectile projectile) {
            float p = (Level - 1) / (float)(maxLevel - 1);
            projectile.DamageScale = Mathf.Lerp(damageScale.x, damageScale.y, p);
            projectile.FireDamagePerSecond = Mathf.Lerp(fireDamagePerSecond.x, fireDamagePerSecond.y, p);
            projectile.FireTime = Mathf.Lerp(fireTime.x, fireTime.y, p);
        }

        public Projectile SpawnModel() {
            return Instantiate(projectile);
        }
    }

    [SerializeField] private ProjectileSlot[] slots;
    public ProjectileSlot defaultProjectile, defaultAA;
    public event System.Action<ProjectileSlot> OnSelectChange;
    public event System.Action<ProjectileSlot> OnSelectedUpgrade;
    public ProjectileSlot this[int id] {
        get {
            return slots[GetCorrectIndex(id)];
        }
    }
    public bool GetUnsold(out ProjectileSlot slot) {
        for (int i = 0; i < slots.Length; i++) {
            slot = slots[i];
            if (!slot.IsSold) {
                return true;
            }
        }
        slot = null;
        return false;
    }

    public void AppendUpgrade() {
        foreach(var slot in slots) {
            slot.AppendUpgrade(slot.projectile);
        }
    }

    public bool HasAvailableUpgrade(long money) {
        return Selected.UpgradeCost <= money;
    }
    public bool HasAvailable(long money) {
        for (int i = 0; i < slots.Length; i++) {
            if (slots[i].projectileCost <= money)
                return true;
        }
        return false;
    }
    public int GetCorrectIndex(int id) {
        return (int)Mathf.Repeat(id, slots.Length);
    }
    public int Count => slots.Length;

    private int selectedSlotIndex = -1;


    public int SelectedSlotIndex {
        get => selectedSlotIndex; set { selectedSlotIndex = value; }
    }
    public ProjectileSlot Selected {
        get {
            if (SelectedSlotIndex >= 0)
                return slots[SelectedSlotIndex];
            else
                return defaultProjectile;
        }
    }
    public ProjectileSlot Select(int id) {
        selectedSlotIndex = id;
        if (id < 0) {
            OnSelectChange?.Invoke(defaultProjectile);
            return defaultProjectile;
        } else {
            OnSelectChange?.Invoke(this[id]);
            return this[id];
        }
    }
    public ProjectileSlot Select(ShopDisplayInfo info) {
        SelectedSlotIndex = info.id;
        OnSelectChange?.Invoke(this[info.id]);
        return this[info.id];
    }
    public void UpgradeSelected() {
        Selected.Level++;
        OnSelectedUpgrade?.Invoke(Selected);
    }

    public Projectile SpawnSelected() {
        return Selected.Spawn();
    }

    public List<ShopDisplayInfo> GetInfos() {
        var list = new List<ShopDisplayInfo>();
        for (int i = 0; i < slots.Length; i++) {
            var s = slots[i];
            float p = (s.Level - 1) / (float)(s.maxLevel - 1);
            float p2 = (s.Level) / (float)(s.maxLevel - 1);

            if (!s.infinity && s.projectileCost > 0)
                list.Add(new ShopDisplayInfo() {
                    icon = s.icon,
                    isSelected = true,
                    isSold = true,
                    id = i,
                    uiScale = s.uiScale,
                    level = s.Level,
                    cost = s.projectileCost,
                    upgCost = s.UpgradeCost,
                    name = sc.language.Get(s.name),
                    desc = sc.language.Get(s.desc),
                    count = s.Count,
                    isMaxLevel = s.IsMaxLevel,
                    stats = s.isFire ?
                    new List<ShopDisplayStatInfo>() {
                        new ShopDisplayStatInfo() {
                            name = "UPG_DAMAGE_SCALE",
                            current = Mathf.Lerp(s.damageScale.x, s.damageScale.y, p),
                            next = Mathf.Lerp(s.damageScale.x, s.damageScale.y, p2),
                        },
                        new ShopDisplayStatInfo() {
                            name = "UPG_FIRE_TIME",
                            current = Mathf.Lerp(s.fireTime.x, s.fireTime.y, p),
                            next = Mathf.Lerp(s.fireTime.x, s.fireTime.y, p2),
                        },
                        new ShopDisplayStatInfo() {
                            name = "UPG_FIRE_DAMAGE",
                            current = Mathf.Lerp(s.fireDamagePerSecond.x, s.fireDamagePerSecond.y, p),
                            next = Mathf.Lerp(s.fireDamagePerSecond.x, s.fireDamagePerSecond.y, p2),
                        } }
                        :
                    new List<ShopDisplayStatInfo>() {
                        new ShopDisplayStatInfo() {
                            name = "UPG_DAMAGE_SCALE",
                            current = Mathf.Lerp(s.damageScale.x, s.damageScale.y, p),
                            next = Mathf.Lerp(s.damageScale.x, s.damageScale.y, p2),
                        },
                }
                });
        }
        return list;
    }

    public bool Buy(ShopDisplayInfo info) {

        var s = this[info.id];

        bool isSuccess = sc.pay.ReduceGold(s.projectileCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            s.Count++;
            SelectedSlotIndex = info.id;

            return true;
        }
        return false;
    }


    public bool Upgrade(ShopDisplayInfo info) {
        var s = this[info.id];
        bool isSuccess = sc.pay.ReduceGold(s.UpgradeCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            s.Level++;
            OnSelectedUpgrade?.Invoke(s);
            return true;    
        }
        return false;
    }

    public void Add(ShopDisplayInfo info) {
        var s = this[info.id];
        s.Count += 1;
    }
}