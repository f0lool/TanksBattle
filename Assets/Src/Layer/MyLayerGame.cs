using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerGame : SC.WindowLogic {
    private Toggle winToggle;
    private Text TextTime;
    [CustomMore("进行时间")]
    public float iTime;
    private void onClick_BtnPause() {
        sc.window.ShowWindow(EnumTable.window.LayerPause);
    }

    public override void OnUpdate(float elapseSeconds, float realElapseSeconds) {
        this.iTime += elapseSeconds;
        this.TextTime.text = (int)this.iTime + "";
    }

    public override void OnShow(object userData) {
        base.OnShow(userData);
        this.iTime = 0;
        sc.sdk.OnPluginGameStart();
    }

    private void onClick_BtnEndGame() {
        if (this.winToggle.isOn) {
            sc.window.ShowWindow(EnumTable.window.LayerSettleWin);
        } else {
            sc.window.ShowWindow(EnumTable.window.LayerRevive);
        }
    }
}
