using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SC;
using UnityEngine;

public class UITutorialBuy : UITutorialBase {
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
        if (CharacterDataHolder.Default.GetUnsold(out var slot)) {
            if (slot.characterCost > g) {
                sc.pay.AddGold(slot.characterCost - g, sc.pay.EventType.Other);

            }
        }
        if (UIManager.Default.CurrentState == UIState.Start)
            OnStartShow();
        else
            startPanel.OnShow += OnStartShow;

        shopPanel.OnShow += OnShopShow;
        shopPanel.View.OnSelectedChange += OnShopViewChange;

        CharacterDataHolder.Default.OnSelectChange += OnSelectChange;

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
        shopPanel.Tab.SetInteractable(true);
        shopPanel.View.enabled = true;
        shopPanel.OnShow -= OnShopShow;
        startPanel.OnShow -= OnStartShow;
        shopPanel.View.OnSelectedChange -= OnShopViewChange;

        anim?.Kill();
        cursor.Hide();
        CharacterDataHolder.Default.OnSelectedUpgrade -= OnSelectChange;

    }
    public override bool ShowCondition() {

       // return true;


        if (GameModel.Instance.Config.minGuideLevel > LevelManager.Default.Stage.CurrentLevelCount || LevelManager.Default.Stage.CurrentLevelCount % 5 != 0) {
            return false;
        }

        

        var m = sc.pay.GetGold();
        CharacterDataHolder.CharacterSlot slot;
        if (CharacterDataHolder.Default.GetUnsold(out slot)) {
            var u = slot.characterCost;

            return m >= u;
        } else
            return false;
    }
    private void OnStartShow() {
        //if (IsActive)
        {
            //state = UITutorialUpgradeStateEnum.start;
            cursor.Show();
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
        cursor.transform.position = cursorOffset;
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(startPanel.ShopButton.transform.position + Vector3.right*50f, 0f));
       // anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(startPanel.ShopButton.transform.position + Vector3.right * 50f, 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.25f));
        anim.SetLoops(-1, LoopType.Restart);
       // cursor.transform.position = startPanel.ShopButton.transform.position;
        cursor.guideTip.text = sc.language.Get("Guide_Buy_Start");
        cursor.guideTip.transform.parent.localPosition = mainPanelOffsetPosition;
        //cursor.PlayAnimator("GuideCursor");
    }
    private void OnShopShow() {
        //if (IsActive)
        {
            //state = UITutorialUpgradeStateEnum.shop;
            shopPanel.Buttons.Upgrade.Interactable = false;
            shopPanel.Buttons.Buy.Interactable = false;
            shopPanel.ButtonExit.Interactable = false;
            shopPanel.Buttons.Select.Interactable = false;
            shopPanel.View.enabled = true;
            shopPanel.Tab.Select(0);
            shopPanel.Tab.SetInteractable(false);
            PlayViewCursorAnim();
        }
    }
    private void PlayViewCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        Vector2 r = shopPanel.View.transform.position + new Vector3(Screen.width / 4f, 0f, 0f);
        Vector2 l = shopPanel.View.transform.position - new Vector3(Screen.width / 4f, 0f, 0f);
        cursor.transform.position = r;
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(r, 0.0f));
        anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(l, 0.5f));
        //anim.Append(cursor.PlayClick(0.5f));
        anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.5f));
        anim.SetLoops(-1, LoopType.Restart);
        // cursor.transform.position = shopPanel.View.transform.position;
        //cursor.transform.GetComponent<Animator>().SetBool("IsLeft", true);
        cursor.guideTip.text = sc.language.Get("Guide_Buy_Swift_Start");
        cursor.guideTip.transform.parent.localPosition = subPanelOffsetPosition;
      //  cursor.StopAnimator("GuideCursor");
    }
    private void PlayShopCursorAnim() {
        anim?.Kill();
        anim = DOTween.Sequence();
        anim.Append(cursor.Transform.DOScale(cursor.Scale, 0f));
        anim.Append(cursor.Transform.DOMove(shopPanel.Buttons.transform.position + (Vector3.right * 75) + (Vector3.up * 25), 0.0f));
        //anim.Append(cursor.PlayFade(1f, 0.2f));
        anim.Append(cursor.Transform.DOMove(shopPanel.Buttons.transform.position + (Vector3.right * 75) + (Vector3.up * 25), 0.5f));
        anim.Append(cursor.PlayClick(0.5f));
        //anim.Append(cursor.PlayFade(0f, 0.2f));
        anim.Append(DOTween.To(() => 0f, (v) => { }, 0f, 0.5f));
        anim.SetLoops(-1, LoopType.Restart);
        // cursor.transform.position = shopPanel.Buttons.Buy.transform.position;
        cursor.guideTip.text = sc.language.Get("Guide_Buy_Click_Start");
        cursor.guideTip.transform.parent.localPosition = subPanelOffsetPosition;
        //cursor.PlayAnimator("GuideCursor");
    }
    private void OnShopViewChange(ShopDisplayInfo info) {
        if (!info.isSold) {
            //state = UITutorialUpgradeStateEnum.shop;
            shopPanel.Buttons.Upgrade.Interactable = false;
            shopPanel.Buttons.Buy.Interactable = true;
            shopPanel.ButtonExit.Interactable = false;
            shopPanel.Buttons.Select.Interactable = false;
            shopPanel.View.enabled = false;
            PlayShopCursorAnim();
        }
    }
    private void OnSelectChange(CharacterDataHolder.CharacterSlot slot) {
        isFinished = true;
        TutorialPassed = true;
        Deselect();
    }
}
