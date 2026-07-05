using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITextLevelDesc : UIText {
    [SerializeField] private string[] keys = new string[] { "LEVEL_DESC", "PVP_DESC" };

    public string GetStageTitle() {
        int stage = LevelManager.Default.StageIndex;
        if (stage < keys.Length) {
            var k = keys[stage];
            if(!string.IsNullOrEmpty(k))
                return sc.language.Get(k);
        }
        return string.Empty;
    }

    public override void SetText(string text) {
        var s = LevelManager.Default.Stage;
        if (info != null) {
            info.text = GetStageTitle() + " " + (AfterText);
        }
        if (info1 != null) {
            info1.text = GetStageTitle() + " " + (AfterText);
        }
    }

}
