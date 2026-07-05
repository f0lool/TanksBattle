using System.Collections;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class CharacterHolder : MonoBehaviour
{
    [SerializeField] private Character[] targets;
    [SerializeField] private Character[] allys;
    private int aliveCount,allyCount;
    private float percent = 1f;

    public System.Action<int> OnAliveChange, OnAllyChange;
    private bool isPvp;

    public int KilledCount => targets.Length - aliveCount;
    public int Count => targets.Length;
    public Character this[int id] { get => targets[id]; }
    public int AliveCount => aliveCount;
    public float Percent => percent;

    public Character[] Allys { get => allys; }
    public void UpdatePVPData() {
        var pvpH = PVPDataHolder.Default;
        for (int i = 0; i < targets.Length; i++) {
            targets[i].MaxHealth = pvpH.GetData();
            targets[i].Weapon.Damage = pvpH.GetDamage();
        }
        for (int i = 0; i < allys.Length; i++) {
            allys[i].MaxHealth = pvpH.GetData(true);
            allys[i].Weapon.Damage = pvpH.GetDamage(true);
        }
    }
    public void Init(bool isPvp) {
        this.isPvp = isPvp;
        for (int i = 0; i < targets.Length; i++) {
            targets[i].OnDeath += OnDeath;
        }
        for (int i = 0; i < allys.Length; i++) {
            allys[i].OnDeath += OnAllyDeath;
        }
        allyCount = allys.Length;
        aliveCount = targets.Length;
        if (isPvp) {
            var pvpH = PVPDataHolder.Default;
            for (int i = 0; i < targets.Length; i++) {
                targets[i].MaxHealth = pvpH.GetData();
                targets[i].Weapon.Damage = pvpH.GetDamage();
            }
            for (int i = 0; i < allys.Length; i++) {
                allys[i].MaxHealth = pvpH.GetData(true);
                allys[i].Weapon.Damage = pvpH.GetDamage(true);
            }
        }
        var data = isPvp ? GameData.Default.opponents.RestoreData() : null;
        GetEnemyNickname(data);
        GetAllyNickname(data);
    }
    private void GetEnemyNickname(OpponentSlot[] data) {

     
        var hasData = data != null;
        for (int i = 0; i < targets.Length; i++) {
            var pvpN = targets[i].GetComponentInChildren<PVPNickname>();
            var icon = targets[i].GetComponentInChildren<CharacterHealthBar>();
            var hasIcon = icon != null;
            var hasPvpN = pvpN != null;
            if (hasPvpN && hasData && i < data.Length) {
                pvpN.Show();

                if (hasIcon)
                    icon.Icon.enabled = false;


                pvpN.SetData(data[i].avatar, data[i].nickname);
                pvpN.SetColor(Color.red + new Color(0.25f, 0.25f, 0.25f));
            } else {
                if (hasPvpN) {
                    pvpN.Hide();
                }

                if (hasIcon)
                    icon.Icon.enabled = true;
            }
        }
    }
    private void GetAllyNickname(OpponentSlot[] data) {

        var hasData = data != null;
        for (int i = 0; i < allys.Length; i++) {
            var pvpN = allys[i].GetComponentInChildren<PVPNickname>();
            var icon = pvpN.GetComponent<CharacterHealthBar>();
            var hasIcon = icon != null;
            var hasPvpN = pvpN != null;
            var ia = i + targets.Length;
            if (hasPvpN && hasData && ia < data.Length) {
                pvpN.Show();
                if (hasIcon)
                    icon.Icon.enabled = false;


                pvpN.SetData(data[ia].avatar, data[ia].nickname);
                pvpN.SetColor(Color.green + new Color(0.25f, 0.25f, 0.25f));

            } else {
                if(hasPvpN)
                pvpN.Hide();
                if (hasIcon)
                    icon.Icon.enabled = true;
            }
        }
    }
    private void OnDestroy()
    {
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].OnDeath -= OnDeath;
        }
    }
    private void Start()
    {
        enabled = false;
    }
    public long GetReward()
    {
        long reward = 0;
        for (int i = 0; i < targets.Length; i++)
        {

            if (!targets[i].IsAlive)
            {
                reward += (long)(targets[i].RewardScale * GameData.Default.moneyForEnemy);
            }
        }
        if (isPvp)
            reward = (long)(reward * PVPDataHolder.Default.PVPMoneyScale());
        return reward;
    }
    public bool GetAlive(out Character health)
    {
        if (aliveCount > 0)
        {
            for (int i = 0; i < targets.Length; i++)
            {

                if (targets[i].IsAlive)
                {
                    health = targets[i];
                    return true;
                }
            }
        }
        health = null;
        return false;
    }
    public bool GetRandomAlive(out Character health)
    {
        if(aliveCount > 0)
        {
            int r = Random.Range(0, targets.Length);
            int s = r;
            for (int i = r; i < targets.Length; i++)
            {
                if (targets[i].IsAlive)
                {
                    health = targets[i];
                    return true;
                }
            }
            for (int i = r - 1; i >= 0; i--)
            {
                if (targets[i].IsAlive)
                {
                    health = targets[i];
                    return true;
                }
            }

        }
        health = null;
        return false;
    }
    private void OnDeath(DamageStruct damage)
    {
        aliveCount--;
        percent = (float)aliveCount / (float)targets.Length;
        OnAliveChange?.Invoke(aliveCount);
    }
    private void OnAllyDeath(DamageStruct damage) {
        allyCount--;
        OnAllyChange?.Invoke(allyCount);
    }
#if UNITY_EDITOR
    [ContextMenu("Find All Targets")]
    public void FindAllControllers()
    {
        targets = GetComponentsInChildren<Character>();
        EditorUtility.SetDirty(this);
    }
#endif
}
