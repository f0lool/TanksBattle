using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerSettleWin : SC.WindowNotify {
    protected int iRewardCoinCount;
    private Text RewardCoinCount;
    private void onClick_BtnReceive() {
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

    public override void OnShow(object userData) {
        base.OnShow(userData);
        this.iRewardCoinCount = 500;
        this.RewardCoinCount.text = this.iRewardCoinCount.ToString();
        sc.sdk.OnCommonOpportunity(sc.app.events.EventType.Opportunity_GameOver);
    }

}
