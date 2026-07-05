using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerSettleLose : SC.WindowNotify {
    protected int iRewardCoinCount;
    private Text RewardCoinCount;
    private void onClick_BtnRestart() {
        sc.pay.AddGold(this.iRewardCoinCount, sc.pay.EventType.Other, () => {
            this.Hide();
            sc.window.ShowWindow(EnumTable.window.LayerGame);
        });
    }

    private void onClick_BtnHome() {
        sc.pay.AddGold(this.iRewardCoinCount, sc.pay.EventType.Other, () => {
            this.Hide();
            sc.window.HideWindow(EnumTable.window.LayerGame);
            sc.window.ShowWindow(EnumTable.window.LayerMain);
        });
    }

    private void onClick_BtnVideoReceive() {
        sc.ad.ShowVideoAdIncludeTip((string type) => {
            if (type == sc.ad.EventType.Success) {//成功
                sc.pay.AddGold(this.iRewardCoinCount * 5, sc.pay.EventType.Other, () => {
                    this.Hide();
                    sc.window.HideWindow(EnumTable.window.LayerGame);
                    sc.window.ShowWindow(EnumTable.window.LayerMain);
                });
            } else if (type != sc.ad.EventType.Loaded) {// 视频已加载，播放前回调 
                                                        //todo
            }
        });
    }

    public override void OnShow(object userData) {
        base.OnShow(userData);
        this.iRewardCoinCount = 200;
        this.RewardCoinCount.text = this.iRewardCoinCount.ToString();
        sc.sdk.OnCommonOpportunity(sc.app.events.EventType.Opportunity_GameOver);
    }
}
