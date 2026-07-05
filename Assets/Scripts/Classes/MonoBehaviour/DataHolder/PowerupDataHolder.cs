using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharacterDataHolder;




public enum PowerupType {
    health,
    damage,
    reload,
}
[CreateAssetMenu(menuName = "Scriptables/PowerupData")]
public class PowerupDataHolder : DataHolder {
    #region Singleton

    private static PowerupDataHolder _default;
    public static PowerupDataHolder Default => _default;
    public List<PowerupActive> actives = new();
    public event System.Action OnChange;
    public event System.Action<PowerupType> OnAdd;
    public override void Init() {
        _default = this;
    }
    #endregion
    [System.Serializable]
    public struct PowerupActive {
        public PowerupType type;
        public int count;
    }
    [System.Serializable]
    public class PowerupSlot {
        public PowerupType type;
        public string name = "NAME";
        public string desc = "DESC";
        public Sprite icon;
        public float power = 1f;
        public Powerup prefab;
        public ParticleSystem effect;
    }
    [SerializeField] private PowerupSlot[] slots;
    public PowerupSlot Get(PowerupType type) {
        for (int i = 0; i < slots.Length; i++) {
            var s = slots[i];
            if (s.type == type)
                return s;
        }
        return null;
    }
    public void AddPowerup(PowerupType type) {

        

        for (int i = 0; i < actives.Count; i++) {
            var a = actives[i];
            if (a.type == type) {
                a.count++;
                
                actives[i] = a;
                OnAdd?.Invoke(type);
                OnChange?.Invoke();
                return;
            }
        }

            actives.Add(new PowerupActive() { type = type, count = 1 });
        OnAdd?.Invoke(type);
        OnChange?.Invoke();
    }
    public void ClearPowerups() {
        actives.Clear();
        
    }
}
