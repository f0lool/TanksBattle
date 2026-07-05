using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPanelFail : UIPanel {
    private bool hasLevel;
    private LevelMaster level;
    [SerializeField] private UIText levelTitle;
    [SerializeField] private UIMoneyShow moneyShow;
    [SerializeField] private UIButton restartButton;

    public override UIState State => UIState.Fail;
    protected override void Awake() {
        base.Awake();
        restartButton.AddListener(OnRestartClick);
        moneyShow.Hide(false);
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        levelTitle.SetText(string.Empty);
        if (hasLevel) {
            long money = level.CharacterHolder.GetReward();
            int kill = level.CharacterHolder.KilledCount;
            moneyShow.SetMoney(money);
            moneyShow.SetTarget(kill);
            moneyShow.Show();
        }
        SC.sc.sdk.OnCommonOpportunity(SC.sc.app.events.EventType.Opportunity_GameOver);
        int index = LevelManager.Default.Stage.CurrentLevelCount + 1;
        SC.sc.mobClick.Event("LevelLose", index, false);
        SC.sc.mobClick.Event("DedupLevelLose", index, true);
    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        moneyShow.Hide();
    }
    protected override void OnDestroy() {
        base.OnDestroy();
    }
    protected override void OnLevelLoaded(LevelMaster level) {

    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
       
    }
    private void OnRestartClick() {
        BoostDataHolder.Default.Clear();

        if (hasLevel && level.isPvp) {
            LevelManager.Default.SendRestart();
            LevelManager.Default.Stage.CurrentLevelCount++;
            UIManager.Default.TransitChangeStage();
        } else
            UIManager.Default.TransitRestartLevel();



    }
}
