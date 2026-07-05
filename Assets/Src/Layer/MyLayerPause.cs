using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerPause : SC.WindowNotify {

    private float _timeScale;

    /// <summary>
    /// 退出,回到主页
    /// </summary>
    private void onClick_BtnQuit() {
        this.Hide();

        sc.sdk.OnCommonOpportunity(sc.app.events.EventType.Opportunity_GiveUp);
        sc.window.ShowWindow(EnumTable.window.LayerMain);
        sc.window.HideWindow(EnumTable.window.LayerGame);
    }
    /// <summary>
    /// 重新开始
    /// </summary>
    private void onClick_BtnRestart() {
        this.Hide();

        sc.sdk.OnCommonOpportunity(sc.app.events.EventType.Opportunity_Restart);
        sc.window.ShowWindow(EnumTable.window.LayerGame);
    }
    /// <summary>
    /// 继续
    /// </summary>
    private void onClick_BtnContinue() {
        this.Hide();
    }

    public override void OnShow(object userData) {
        _timeScale = Time.timeScale;
        Time.timeScale = 0;
    }

    public override void Hide(object userData = null) {
        base.Hide(userData);

        Time.timeScale = _timeScale;
    }

    public override void OnHide(object userData) {
        // Time.timeScale = 1;      OnCommonOpportunity 里面会设置会记录当前的时间缩放，需要在 OnCommonOpportunity 之前把时间恢复
    }

}