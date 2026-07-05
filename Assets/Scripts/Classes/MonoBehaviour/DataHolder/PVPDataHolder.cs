using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Scriptables/PVPData")]
public class PVPDataHolder : DataHolder {
    #region Singleton

    private static PVPDataHolder _default;
    public static PVPDataHolder Default => _default;
    public override void Init() {
        _default = this;
        LoadData();
    }
    #endregion
    [SerializeField] private PVPData[] sequence;
    [SerializeField] private float max = 5;
    private float low, high, current, step, damage, damageHight, currentDamage;
    private int currentState;
    private string Data {
        get => SC.sc.localStorage.GetObject<string>($"PREFS_PVPDataCount", string.Empty, true);
        set { SC.sc.localStorage.SetObject($"PREFS_PVPDataCount", value, true); }
    }

    public void SaveData() {
        Data = $"{low},{high},{step},{currentState},{damage},{damageHight}";
    }
    public void LoadData() {
        var data = Data;
        if (string.IsNullOrEmpty(data)) {
           var cdh = CharacterDataHolder.Default;
            var s = cdh.GetHightSlot();
            low = high = s.GetHealth();
            damage = damageHight = s.GetDamage();
            step = 0;
        } else {
            var split = Data.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            low = float.Parse(split[0]);
            high = float.Parse(split[1]);
            step = float.Parse(split[2]);
            currentState = int.Parse(split[3]);
            damage = float.Parse(split[4]);
            damageHight = float.Parse(split[5]);

        }
    }
    public float PVPMoneyScale() {
        switch (sequence[currentState].state) {
            case PVPState.easy:
                return 5;
            case PVPState.medium:
                return 10;
            case PVPState.hard:
                return 25;
            case PVPState.ultra:
                return 50;
            default:
                return 1;
        }
    }
    public void UpdateData(float health, float damage) {
        low = current;
        step = 0;
        high = health;
        this.damage = currentDamage;
        this.damageHight = damage;
        SaveData();
    }
    public void IncreaseStep() {
        step = Mathf.Clamp(step+1,0f,max);
        currentState++;
        if(currentState >= sequence.Length)
            currentState = 0;
        SaveData();
    }
    public float GetData(bool isAlly = false) {
        current = low + (step/max) * (high-low);
        return isAlly ? current * sequence[currentState].AllyData : current * sequence[currentState].Data;
    }
    public float GetDamage( bool isAlly = false) {
        currentDamage = damage + (step / max) * (damageHight - damage);
        return isAlly ? current * sequence[currentState].AllyDamage : current * sequence[currentState].Damage;
    }
    public enum PVPState {
        easy,
        medium,
        hard,
        ultra,
    }
    [System.Serializable]
    public class PVPData {
        public PVPState state;
        public Vector2 scale,damage, allyScale, allyDamage;

        public float Data { get => UnityEngine.Random.Range(scale.x,scale.y);}
        public float Damage { get => UnityEngine.Random.Range(damage.x, damage.y); }
        public float AllyData { get => UnityEngine.Random.Range(allyScale.x, allyScale.y); }
        public float AllyDamage { get => UnityEngine.Random.Range(allyDamage.x, allyDamage.y); }
        
    }
}
