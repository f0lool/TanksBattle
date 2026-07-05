using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerRevive : SC.WindowNotify {
    [CustomLabel("时间")]
    public float ITime = 5;

    private Image ProgressBar;
    private Text LabelProgress;
    private float iCurTime;

    public override void OnUpdate(float elapseSeconds, float realElapseSeconds) {
        if (iCurTime > 0) {
            iCurTime -= elapseSeconds;
            LabelProgress.text = Mathf.FloorToInt(iCurTime + 1).ToString();
            ProgressBar.fillAmount = Mathf.Clamp(iCurTime / ITime, 0, 1);
        } else {
            ProgressBar.fillAmount = 1;
            iCurTime = ITime;
            this.Hide();
            sc.window.ShowWindow(EnumTable.window.LayerSettleLose);
        }
    }
    /// <summary>
    /// 页面恢复显示
    /// </summary>
    public override void OnShow(object userData) {
        base.OnShow(userData);
        ProgressBar.fillAmount = 1;
        iCurTime = ITime;
    }

    private void onClick_BtnDiamond() {
        sc.pay.ReduceDiamond(5, null);
        this.Hide();
    }

    private void onClick_BtnVideo() {
        sc.ad.ShowVideoAdIncludeTip((string type) => {
            //内部模拟有暂停了，这里不需要
            // Time.timeScale = type == sc.ad.EventType.Loaded ? 0 : 1;
            if (type == sc.ad.EventType.Success) {//成功
                this.Hide();
                //todo
            } else if (type == sc.ad.EventType.NoFinished) {//未看完视频
                                                            //todo
            } else if (type == sc.ad.EventType.NoEnoughMemory) {//内存不足
                                                                //todo
            } else if (type == sc.ad.EventType.Cancel) {//用户取消播放
                                                        //todo
            } else if (type == sc.ad.EventType.Loaded) {//视频已加载，播放前回调 
                                                        //todo
            } else if (type == sc.ad.EventType.Loading) {//视频未加载,广告未就绪,会自动提示广告未就绪
                                                         //todo
            }
        });
    }

    private void onClick_BtnCancel() {
        this.Hide();
        sc.window.ShowWindow(EnumTable.window.LayerSettleLose);
    }
}
