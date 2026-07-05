using System.Collections;
using System.Collections.Generic;
using SC;

using UnityEngine;
using UnityEngine.UI;

public class UITextLevel : UIText {
    [SerializeField] private string[] stageTitles = new string[] { "LEVEL", "BONUS" };
    [SerializeField] private string[] stageAfter = new string[] { "PASSED", "PASSED_PVP" };
    public string GetStageTitle() {
        int stage = LevelManager.Default.StageIndex;
        if (stage < stageTitles.Length) {
            return sc.language.Get(stageTitles[stage]);
        }
        return string.Empty;
    }
    public string GetStageAfter() {
        int stage = LevelManager.Default.StageIndex;
        if (stage < stageAfter.Length) {
            return sc.language.Get(stageAfter[stage]);
        }
        return string.Empty;
    }
    public override void SetText(string text) {
        var s = LevelManager.Default.Stage;
        if (info != null) {
            info.text = GetStageTitle()+ " " +(s.ignoreCount ? string.Empty:(s.CurrentLevelCount + 1)) + " " + (GetStageAfter());
        }
        if (info1 != null) {
            info1.text = GetStageTitle() + " " + (s.ignoreCount ? string.Empty : (s.CurrentLevelCount + 1)) + " " + (GetStageAfter());
        }
    }

}
