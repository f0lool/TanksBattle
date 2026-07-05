using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SC;
using UnityEngine;

public class UITutorialUpgrade : UITutorialBase {
    //private enum UITutorialUpgradeStateEnum { start, shop }

    private UIPanelStart startPanel;
    private UIPanelShop shopPanel;
    //private UITutorialUpgradeStateEnum state;
    private Vector2 cursorOffset;
    private Sequence anim;


    public override void Select() {
        startPanel = UIManager.Default[UIState.Start] as UIPanelStart;
        shopPanel = UIManager.Default[UIState.Shop] as UIPanelShop;
        cursorOffset = new Vector2(Screen.width / 2f, Screen.height / 2f);
        var g = sc.pay.GetGold();
        if (CharacterDataHolder.Default.Selected.UpgradeCost > g) {
            sc.pay.AddGold(CharacterDataHolder.Default.Selected.UpgradeCost - g, sc.pay.EventType.Other);

        }

        if (UIManager.Default.CurrentState == UIState.Start)
            OnStartShow();
        else
            startPanel.OnShow += OnStartShow;

        shopPanel.OnShow += OnShopShow;
        CharacterDataHolder.Default.OnSelectedUpgrade += OnUpgrade;

        //shopPanel.View.OnViewChange += OnShopViewChange;
    }

    public override void Deselect() {
        startPanel.ShopButton.Interactable = true;
        startPanel.StartButton.Interactable = true;
        startPanel.SettingButton.Interactable = true;
        startPanel.PrevButton.Interactable = true;
        startPanel.NextButton.Interactable = true;
        shopPanel.Buttons.Upgrade.Interactable = true;
        shopPanel.Buttons.Buy.Interactable = true;
        shopPanel.ButtonExit.Interactable = true;
        shopPanel.Buttons.Select.Interactable = true;
        shopPanel.View.enabled = true;
        shopPanel.OnShow -= OnShopShow;
        startPanel.OnShow -= OnStartShow;
        shopPanel.Tab.SetInteractable(true);

        anim?.Kill();
        cursor.Hide();
        CharacterDataHolder.Default.OnSelectedUpgrade -= OnUpgrade;

        //shopPanel.View.OnViewChange -= OnShopViewChange;
    }
    public override bool ShowCondition() {
        if (GameModel.Instance.Config.minGuideLevel > LevelManager.Default.Stage.CurrentLevelCount) {
            return false;
        }
        var m = sc.pay.GetGold();


        var u = CharacterDataHolder.Default.Selected.UpgradeCost;


        return m >= u;



        //var m = sc.pay.GetGold();
        //CharacterDataHolder.CharacterSlot slot;
        //if (CharacterDataHolder.Default.GetUnsold(out slot))
        //{
        //    var u = slot.characterCost;

        //    Debug.Log(m + " " + u);

        //    return m >= u;
        //}
        //else
        //    return false;

    }
    private void OnStartShow() {
        //if (IsActive)
        {
            cursor.Show();
            //state = UITutorialUpgradeStateEnum.start;
            PlayStartCursorAnim();
            startPanel.ShopButton.Interactable = true;
            startPanel.StartButton.Interactable = false;
            startPanel.SettingButton.Interactable = false;
            startPanel.PrevButton.Interactable = false;
            startPanel.NextButton.Interactable = false;

        }
    }
    private void PlayStartCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(startPanel.ShopButton.transform.position + Vector3.right*50f, 0f));
        //anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(startPanel.ShopButton.transform.position + Vector3.right * 50f, 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.25f));
        anim.SetLoops(-1, LoopType.Restart);
     //   cursor.transform.position = startPanel.ShopButton.transform.position;
        cursor.guideTip.text = sc.language.Get("Guide_Upgrade_Start");
        cursor.guideTip.transform.parent.localPosition = mainPanelOffsetPosition;
        //cursor.PlayAnimator("GuideCursor");
    }

    
    private void OnShopShow() {
        // if (IsActive)

        {
            //state = UITutorialUpgradeStateEnum.shop;
            shopPanel.Buttons.Upgrade.Interactable = true;
            shopPanel.Buttons.Buy.Interactable = false;
            shopPanel.ButtonExit.Interactable = false;
            shopPanel.Buttons.Select.Interactable = false;
            shopPanel.View.enabled = false;
            shopPanel.Tab.Select(0);
            shopPanel.Tab.SetInteractable(false);
            PlayShopCursorAnim();
        }
    }
    private void PlayShopCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(shopPanel.Buttons.transform.position + (Vector3.right * 75) + (Vector3.up * 25), 0.0f));
        //anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(shopPanel.Buttons.transform.position + (Vector3.right*75) + (Vector3.up * 25), 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.5f));
        anim.SetLoops(-1, LoopType.Restart);
        //cursor.transform.position = shopPanel.Buttons.Upgrade.transform.position;
        cursor.guideTip.text = sc.language.Get("Guide_Update_Click_Start");
        cursor.guideTip.transform.parent.localPosition = subPanelOffsetPosition;
        //cursor.PlayAnimator("GuideCursor");
    }
    //private void OnShopViewChange(CharacterDataHolder.CharacterSlot slot)
    //{
    //    if (IsActive)
    //    {

    //    }
    //}
    private void OnUpgrade(CharacterDataHolder.CharacterSlot slot) {
        isFinished = true;
        TutorialPassed = true;
        Deselect();
    }
}
