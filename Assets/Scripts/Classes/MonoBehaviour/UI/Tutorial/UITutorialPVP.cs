using DG.Tweening;
using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UITutorialPVP : UITutorialBase {
    //private enum UITutorialUpgradeStateEnum { start, shop }

    private UIPanelStart startPanel;
    private UIBoostHolder holder;
    private Vector2 cursorOffset;
  [SerializeField]  private Vector2 tip2Offset,tip3Offset;
    private Sequence anim;

    public override void Select() {
        startPanel = UIManager.Default[UIState.Start] as UIPanelStart;
        cursorOffset = new Vector2(Screen.width / 2f, Screen.height / 2f);
        startPanel.PVPButton.AddListener( OnPVPClickShow);
        startPanel.BoostButton.OnClickAction += OnBoostClick;
        startPanel.Boost.OnHide += OnBoostHide;
        BoostDataHolder.Default.OnSelectChange += OnBoostSelectChange;
        holder = startPanel.Boost.Get(0);
        LevelManager.Default.OnLevelLoaded += OnLevel;
        startPanel.OnShow += OnStartShow;
       // if (UIManager.Default.CurrentState == UIState.Start)
         //   OnStartShow();

        //var g = sc.pay.GetGold();
        //if (holder.Boost.cost > g) {
        //    sc.pay.AddGold(holder.Boost.cost - g, sc.pay.EventType.Other);

        //}
    }
    public override void Deselect() {

        startPanel.ShopButton.Interactable = true;
        startPanel.StartButton.Interactable = true;
        startPanel.SettingButton.Interactable = true;
        startPanel.PrevButton.Interactable = true;
        startPanel.NextButton.Interactable = true;
        startPanel.BoostButton.Interactable = true;
        startPanel.PVPButton.Interactable = true;
        startPanel.PVEButton.Interactable = true;
        startPanel.OnShow -= OnStartShow;
        startPanel.Boost.OnHide -= OnBoostHide;
        startPanel.PVPButton.RemoveListener(OnPVPClickShow);
        startPanel.BoostButton.OnClickAction -= OnBoostClick;
        LevelManager.Default.OnLevelLoaded -= OnLevel;
        BoostDataHolder.Default.OnSelectChange -= OnBoostSelectChange;
        anim?.Kill();
        cursor.Hide();

    }

    private void OnLevel(LevelMaster master) {
       
            OnStartShow();
    }

    public override bool ShowCondition() {

        if (LevelManager.Default.Stage.CurrentLevelCount < GameData.Default.gameShowPvpAfterLevel) {
            return false;
        }
        return true;

    }
    private void OnStartShow() {



        if (!LevelManager.Default.CurrentLevel.isPvp)
        {
            cursor.Show();
            PlayStartCursorAnim();
            startPanel.ShopButton.Interactable = false;
            startPanel.StartButton.Interactable = false;
            startPanel.SettingButton.Interactable = false;
            startPanel.PrevButton.Interactable = false;
            startPanel.NextButton.Interactable = false;
            startPanel.BoostButton.Interactable = true;
            startPanel.PVPButton.Interactable = true;
            startPanel.PVEButton.Interactable = false;
        }else{
            cursor.Show();
            PlayOpenCursorAnim();
            startPanel.ShopButton.Interactable = false;
            startPanel.StartButton.Interactable = false;
            startPanel.SettingButton.Interactable = false;
            startPanel.PrevButton.Interactable = false;
            startPanel.NextButton.Interactable = false;
            startPanel.BoostButton.Interactable = true;
            startPanel.PVPButton.Interactable = false;
            startPanel.PVEButton.Interactable = false;
        }
    }
    private void PlayStartCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        cursor.transform.position = cursorOffset;
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(startPanel.PVPButton.transform.position, 0f));
        //anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(startPanel.PVPButton.transform.position , 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.25f));
        anim.SetLoops(-1, LoopType.Restart);
        cursor.guideTip.text = sc.language.Get("Guide_PVP_Start");
        cursor.guideTip.transform.parent.localPosition = mainPanelOffsetPosition;
        //cursor.PlayAnimator("GuideCursor");
    }
    private void PlayOpenCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        cursor.Show();
        cursor.transform.position = cursorOffset;
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(startPanel.BoostButton.transform.position + Vector3.right * 50, 0f));
       // anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(startPanel.BoostButton.transform.position + Vector3.right*50, 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.25f));
        anim.SetLoops(-1, LoopType.Restart);
        cursor.guideTip.text = sc.language.Get("Guide_PVP_Open");
        cursor.guideTip.transform.parent.localPosition = tip2Offset;
        //cursor.PlayAnimator("GuideCursor");
    }
    private void PlayBoostCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        var pos = holder.Button.transform.position + Vector3.right * 50f;
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(pos, 0.0f));
        anim.Append(cursor.Transform.DOMove(pos, 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.5f));
        anim.SetLoops(-1, LoopType.Restart);
        cursor.guideTip.text = sc.language.Get("Guide_Boost_Click_Start");
        cursor.guideTip.transform.parent.localPosition = tip3Offset;
    }
    private void OnPVPClickShow() {
        
        anim?.Kill();
        cursor.PlayFade(0, 0.5f);
        cursor.guideTip.transform.parent.localPosition = Vector3.up* (-1000);
        startPanel.PVPButton.RemoveListener(OnPVPClickShow);
    }
    private void OnBoostClick() {
        PlayBoostCursorAnim();
        holder.SetFree();
    }
    private void OnBoostHide() {
        if(!isFinished)
        OnBoostSelectChange(null);
    }
    private void OnBoostSelectChange(BoostDataHolder.BoostSlot slot) {
        if (!isFinished) {
            isFinished = true;
            TutorialPassed = true;
            Deselect();
        }
    }
}



