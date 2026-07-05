using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptables/OpponentsData")]
public class OpponentsData : ScriptableObject
{
    public Sprite unknow;
    public Sprite[] avatars;
    public string[] nicknames;

    public int RandomAvatarId => Random.Range(0, avatars.Length);
    public int RandomNicknameId => Random.Range(0, nicknames.Length);
    public Sprite RandomAvatar => avatars[Random.Range(0, avatars.Length)];
    public string RandomNickname => nicknames[Random.Range(0, nicknames.Length)];
    public string SaveData {
        get => SC.sc.localStorage.GetObject<string>($"PREFS_OpponentsData", string.Empty, true);
       protected set => SC.sc.localStorage.SetObject($"PREFS_OpponentsData", value, true);
    }

    public void AddToSave(int avatarId,int nickId) {
        SaveData = SaveData + $"{avatarId}:{nickId},";
    }
    public void ClearSave() {
        SaveData = string.Empty ;
    }

    public OpponentSlot[] RestoreData() {

        var savedata = SaveData;
        if (!string.IsNullOrEmpty(savedata)) {

            var sd = savedata.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            var slots = new OpponentSlot[sd.Length];
            for (int i = 0; i < slots.Length; i++) {
                var d = sd[i].Split(':');
                if (int.TryParse(d[0], out var r0) && int.TryParse(d[1], out var r1))
                    if (r0 >= 0 && r0 < avatars.Length && r1 >= 0 && r1 < nicknames.Length)
                        slots[i] = new OpponentSlot(avatars[r0], nicknames[r1]);
            }
            return slots;
        } else
            return null;
    }

    public void AddRandomToSave() {
        AddToSave(RandomAvatarId,RandomNicknameId);
    }

    public void Generate(int c) {
        ClearSave();
        for (int i = 0; i < c; i++) {
            AddRandomToSave();
        }
    }
}
public struct OpponentSlot {
    public Sprite avatar;
    public string nickname;
    public OpponentSlot(Sprite avatar, string nickname) {
        this.avatar = avatar;
        this.nickname = nickname;
    }
}
