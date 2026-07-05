using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;


public class UIPanelWin : UIPanel {
    private bool hasLevel;
    private LevelMaster level;
    [SerializeField] private UIText levelTitle;
    [SerializeField] private UIMoneyShow moneyShow;
    [SerializeField] private UIButton nextButton;
    [SerializeField] private UIBonus bonus;
    public override UIState State => UIState.Win;
    protected override void Awake() {
        base.Awake();
        nextButton.AddListener(OnNextClick);
        moneyShow.Hide(false);
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        levelTitle.SetText(string.Empty);
        long money = level.CharacterHolder.GetReward();
        int kill = level.CharacterHolder.KilledCount;
        moneyShow.SetMoney(money);
        moneyShow.SetTarget(kill);
        moneyShow.Show();

        SC.sc.sdk.OnCommonOpportunity(SC.sc.app.events.EventType.Opportunity_GameOver);
        int index = LevelManager.Default.Stage.CurrentLevelCount + 1;
        SC.sc.mobClick.Event("LevelPass", index, false);
        SC.sc.mobClick.Event("DedupLevelPass", index, true);

        if (level.isAA) {
            var infos = ProjectileDataHolder.Default.GetInfos();
            for (int i = 0; i < infos.Count; i++) {

                var info = infos[i];
                info.count = 1;
                infos[i] = info;
                ProjectileDataHolder.Default.Add(info);
            }
            bonus.UpdateData(infos);
            bonus.gameObject.SetActive(true);
        } else {
            bonus.gameObject.SetActive(false);
        }


    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        moneyShow.Hide();
    }
    protected override void OnDestroy() {
        base.OnDestroy();
    }
    protected override void OnLevelLoaded(LevelMaster level) {
        hasLevel = true;
        this.level = level;
    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
        hasLevel = false;
    }
    private void OnNextClick() {
        long money = level.CharacterHolder.GetReward();
        sc.pay.AddGold(money, sc.pay.EventType.Settle, () => {
            if (level.isPvp) {
                LevelManager.Default.SendComplete();
                LevelManager.Default.Stage.CurrentLevelCount++;
                UIManager.Default.TransitChangeStage();
            } else
                UIManager.Default.TransitNextLevel();
            BoostDataHolder.Default.Clear();
        });

    }
}
