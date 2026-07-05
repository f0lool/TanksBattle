using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static AbilityDataHolder;
using static CameraRenderer;

[CreateAssetMenu(menuName = "Scriptables/CharacterData")]
public class CharacterDataHolder : DataHolder
{
    #region Singleton

    private static CharacterDataHolder _default;
    public static CharacterDataHolder Default => _default;
    public override void Init()
    {
        _default = this;
    }
    #endregion
    [System.Serializable]
    public class CharacterSlot
    {
        public string name = "NAME";
        public Character character;
        public CannonObject cannon;
        public long characterCost;
        [Space,Header("Upgrade")]
        [Min(2)] public int maxLevel = 10;
        public Vector2 health = new Vector2(100f,200f);
        public Vector2 damage = new Vector2(50f, 100f);
        public Vector2 reload = new Vector2(5f, 3f);
        [SerializeField] private long upgradeCost = 100;
        [Space, Header("View")]
        public Vector3 viewPosition;
        public Quaternion viewRotation;
        public Vector3 pointPosition;
        [Space, Header("UI")]
        public Sprite[] crosshair;

        public bool IsMaxLevel => Level >= maxLevel;
        public long UpgradeCost => (long)Level * upgradeCost;
        public int Level {
            // get => PlayerPrefs.GetInt($"PREFS_CharacterLevel{character.name}",1);
            // set => PlayerPrefs.SetInt($"PREFS_CharacterLevel{character.name}", Mathf.Clamp(value,1,10));
            get => SC.sc.localStorage.GetObject<int>($"PREFS_CharacterLevel{character.name}", 1, true);
            set => SC.sc.localStorage.SetObject($"PREFS_CharacterLevel{character.name}", Mathf.Clamp(value, 1, 10), true);
        }
        public bool IsSold {
            // get => PlayerPrefs.GetInt($"PREFS_CharacterSold{character.name}", characterCost == 0? 1: 0) == 1;
            // set => PlayerPrefs.SetInt($"PREFS_CharacterSold{character.name}", value ? 1:0);
            get => SC.sc.localStorage.GetObject<bool>($"PREFS_CharacterSold{character.name}", characterCost == 0, true);
            set => SC.sc.localStorage.SetObject($"PREFS_CharacterSold{character.name}", value, true);
        }
        public float GetHealth() {
            float p = (Level - 1) / (float)(maxLevel - 1);
            return Mathf.Lerp(health.x, health.y, p);

        }
        public float GetDamage() {
            float p = (Level - 1) / (float)(maxLevel - 1);
            return Mathf.Lerp(damage.x, damage.y, p);
        }
        public Character Spawn()
        {
            var c = Instantiate(character);
            AppendUpgrade(c);
            return c;
        }
        public void AppendUpgrade(Character character)
        {
            float p = (Level-1) / (float) (maxLevel-1);
            character.MaxHealth = Mathf.Lerp(health.x, health.y, p);
            character.Weapon.Damage = Mathf.Lerp(damage.x, damage.y, p);
            character.Weapon.ReloadTime = Mathf.Lerp(reload.x, reload.y, p);
        }
        public CharacterModel SpawnModel()
        {
            return Instantiate(character.Model);
        }
        public CannonObject SpawnCannon()
        {
            return Instantiate(cannon);
        }

        public CameraRenderer.ViewData GetView() {
            return new ViewData() { pointPosition = pointPosition, viewPosition = viewPosition, viewRotation = viewRotation };
        }


#if UNITY_EDITOR
        public string TableInfo() {
            StringBuilder sb = new StringBuilder();

            sb.Append(name).Append('\t').
                Append(characterCost).Append('\t').
                Append(1).Append('\t').
                Append(upgradeCost).Append('\t').
                Append(health.x).Append('\t').
                Append(damage.x).Append('\t').
                Append(reload.x).Append("\n");

            for (int i = 2; i <= maxLevel; i++) {
                float p = (i - 1) / (float)(maxLevel - 1);

                sb.Append('\t').
                    Append('\t').
                    Append(i).Append('\t').
                    Append((long)i * upgradeCost).Append('\t').
                    Append(Mathf.Lerp(health.x, health.y, p)).Append('\t').
                    Append(Mathf.Lerp(damage.x, damage.y, p)).Append('\t').
                    Append(Mathf.Lerp(reload.x, reload.y, p)).Append("\n");
            }


            return sb.ToString();

        }


#endif

    }

    [SerializeField] private CharacterSlot[] slots;
    public event System.Action<CharacterSlot> OnSelectChange;
    public event System.Action<CharacterSlot> OnSelectedUpgrade;
    public CharacterSlot this[int id] 
    {
        get 
        {
            return slots[GetCorrectIndex(id)]; 
        } 
    }
    public CharacterSlot GetHightSlot() {
        for (int i = slots.Length - 1; i >= 0; i--) {
            var s = slots[i];
            if (s.IsSold)
                return s;
        }
        return null;
    }
    public bool GetUnsold(out CharacterSlot slot)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slot = slots[i];
            if (!slot.IsSold)
            {
                return true;
            }
        }
        slot = null;
        return false;
    }
    
    public bool HasAvailableUpgrade(long money)
    {
        return Selected.UpgradeCost <= money;
    }
    public bool HasAvailable(long money)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].IsSold && slots[i].characterCost <= money)
                return true;
        }
        return false;
    }
    public int GetCorrectIndex(int id)
    {
        return (int)Mathf.Repeat(id, slots.Length);
    }
    public int Count => slots.Length;
    public int SelectedSlotIndex {
        // get => (int)Mathf.Repeat(PlayerPrefs.GetInt($"PREFS_WeaponSlot", 0), slots.Length);
        // set => PlayerPrefs.SetInt($"PREFS_WeaponSlot", (int)Mathf.Repeat(value, slots.Length));
        get => (int)Mathf.Repeat(SC.sc.localStorage.GetObject<int>($"PREFS_WeaponSlot", 0, true), slots.Length);
        set => SC.sc.localStorage.SetObject($"PREFS_WeaponSlot", (int)Mathf.Repeat(value, slots.Length), true);
    }
    public CharacterSlot Selected => slots[SelectedSlotIndex];
    public CharacterSlot Select(int id)
    {
        SelectedSlotIndex = id;

        OnSelectChange?.Invoke(this[id]);
        return this[id];
    }
    public CharacterSlot Select(ShopDisplayInfo info) {
        SelectedSlotIndex = info.id;
        OnSelectChange?.Invoke(this[info.id]);
        return this[info.id];
    }
    public void UpgradeSelected()
    {
        Selected.Level++;
        OnSelectedUpgrade?.Invoke(Selected);
    }
    public Character SpawnSelected()
    {
        return Selected.Spawn();
    }
    public CannonObject SpawnCannonSelected()
    {
        return Selected.SpawnCannon();
    }

    public List<ShopDisplayInfo> GetInfos() {
        var list = new List<ShopDisplayInfo>();
        for (int i = 0; i < slots.Length; i++) {
            var s = slots[i];
            float p = (s.Level - 1) / (float)(s.maxLevel - 1);
            float p2 = (s.Level) / (float)(s.maxLevel - 1);
            if(!s.IsSold)
                p2 = p;
            list.Add(new ShopDisplayInfo() {
                id = i,
                prefab = s.character.Model.gameObject,
                view = s.GetView(),
                isSelected = (i == SelectedSlotIndex),
                isSold = s.IsSold,
                cost = s.characterCost,
                upgCost = s.UpgradeCost,
                level = s.Level,
                name = sc.language.Get(s.name),
                isMaxLevel = s.IsMaxLevel,
                count = -1,
                uiScale = 1f,
                stats = new List<ShopDisplayStatInfo>() {
                    new ShopDisplayStatInfo() {
                        name = "UPG_HEALTH",
                        current = Mathf.Lerp(s.health.x, s.health.y, p),
                        next = Mathf.Lerp(s.health.x, s.health.y, p2),
                    },
                    new ShopDisplayStatInfo() {
                        name = "UPG_DAMAGE",
                        current = Mathf.Lerp(s.damage.x, s.damage.y, p),
                        next = Mathf.Lerp(s.damage.x, s.damage.y, p2),
                    },
                    new ShopDisplayStatInfo() {
                        name = "UPG_RELOAD",
                        current = Mathf.Lerp(s.reload.x, s.reload.y, p),
                        next = Mathf.Lerp(s.reload.x, s.reload.y, p2),
                    },
                }
            });
        }
        return list;
    }

    public bool Buy(ShopDisplayInfo info) {
        var s = this[info.id];

        bool isSuccess = sc.pay.ReduceGold(s.characterCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            s.IsSold = true;
            Select(info.id);
            var slot = GetHightSlot();
            PVPDataHolder.Default.UpdateData(slot.GetHealth(), slot.GetDamage());
            return true;
        }
        return false;
    }

    public bool Upgrade(ShopDisplayInfo info) {
        var s = this[info.id];
        bool isSuccess = sc.pay.ReduceGold(s.UpgradeCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            s.Level++;
            var slot = GetHightSlot();
            PVPDataHolder.Default.UpdateData(slot.GetHealth(), slot.GetDamage());
            OnSelectedUpgrade?.Invoke(s);
            return true;
        } else {
            return false;
        }
    }
#if UNITY_EDITOR
    public string TableInfo() {
        StringBuilder sb = new StringBuilder();
        sb.Append("Tank\tCost\tLevel\tUpgrade\tHealth\tDamage\tReload\n");

        for (int i = 0; i < slots.Length; i++) {
            sb.Append(slots[i].TableInfo()).Append('\n');
        }
        return sb.ToString();

    }
#endif


}
