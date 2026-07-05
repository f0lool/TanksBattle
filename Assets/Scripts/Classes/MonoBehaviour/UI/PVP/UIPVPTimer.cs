using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIPVPTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    private LevelMaster level;

    public void Init(LevelMaster level) {
        this.level = level;
        UpdateText(level.RemainTime);
    }
    private void UpdateText(float time) {
        int min =  (int)(time / 60f);
        int sec = (int)(time % 60);
        string ms = min >= 10 ? min.ToString("F0") : min >= 1 ? '0'+min.ToString("F0") : "00";
        string ss = sec >= 10 ? sec.ToString("F0") : sec >= 1 ? '0' + sec.ToString("F0") : "00";

        if(time < 15f)
            text.color = Color.red;
        else text.color = Color.white;

        text.SetText(ms+':'+ss);
    }
    private void LateUpdate() {
        UpdateText(level.RemainTime);
    }
}
