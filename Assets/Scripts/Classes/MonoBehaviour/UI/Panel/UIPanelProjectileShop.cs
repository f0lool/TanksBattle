using SC;
using UnityEngine;
using UnityEngine.UI;

public class UIPanelProjectileShop : UIPanel
{

    [SerializeField] private UIProjectileShopView view;
    [SerializeField] private GameObject maxLevelText;
    [SerializeField] private GameObject upgradeText;
    [SerializeField] private GameObject CostInfo;
    [SerializeField] private UIButtonText buttonBuy, buttonUpgrade;
    [SerializeField] private UIButton buttonExit;
    [SerializeField] private string butSound, upgSound;
    [SerializeField] private UIText levelSelect;
    [SerializeField] private UIProjectileStat[] stats;
    [SerializeField] private UIShowcase showcase;
    [SerializeField] private Image projectileIcon;
    [SerializeField] private UIText projectileCount;
    public UIButton ButtonBuy => buttonBuy;
    public UIButton ButtonUpgrade => buttonUpgrade;
    public UIButton ButtonExit => buttonExit;
    public UIProjectileShopView View => view;
    public override UIState State => UIState.ProjectileShop;

    protected override void Awake() {
        base.Awake();
        maxLevelText.SetActive(false);
        view.OnViewChange += OnViewChange;
        buttonUpgrade.AddListener(OnUpgrade);
        buttonBuy.AddListener(OnBuy);
        buttonExit.AddListener(OnExit);
        ProjectileDataHolder.Default.AppendUpgrade();
    }
    protected override void OnDestroy() {
        base.OnDestroy();
        view.OnViewChange -= OnViewChange; ;
    }
    public override void Show(bool animate = true) {
        view.Show();
        base.Show(animate);

    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        view.Hide();
        showcase.Hide();
    }
    protected override void OnLevelLoaded(LevelMaster level) {
   
    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {

    }

    private void checkIsMaxLevel(bool isMaxLevel) {
        if (isMaxLevel) {
            buttonUpgrade.gameObject.SetActive(false);
            upgradeText.SetActive(false);
            CostInfo.SetActive(false);
            maxLevelText.SetActive(true);
        } else {
            upgradeText.SetActive(true);
            CostInfo.SetActive(true);
            maxLevelText.SetActive(false);
        }
    }
    public void OnViewChange(ProjectileDataHolder.ProjectileSlot slot) {

        buttonBuy.gameObject.SetActive(true);
        buttonUpgrade.gameObject.SetActive(true);
        projectileIcon.sprite = slot.icon;
        projectileCount.SetText("x" + slot.Count.ToString());

        if (slot.IsMaxLevel) {
            ShowBuyStats(slot);

            buttonUpgrade.Interactable = false;
            buttonUpgrade.SetColor(Color.white);
            // buttonUpgrade.UpdateTextDirect("MAX LEVEL");
            checkIsMaxLevel(true);
        } else {
            ShowBuyUpgrade(slot);

            checkIsMaxLevel(false);
            if (sc.pay.GetGold() >= slot.UpgradeCost) {
                buttonUpgrade.Interactable = true;
                buttonUpgrade.SetColor(Color.white);
                buttonUpgrade.UpdateText(slot.UpgradeCost.ToString());
            } else {
                buttonUpgrade.Interactable = false;
                buttonUpgrade.SetColor(Color.red);
                buttonUpgrade.UpdateText(slot.UpgradeCost.ToString());
            }
        }


        checkIsMaxLevel(false);
        //ShowBuyStats(slot);


        if (sc.pay.GetGold() >= slot.projectileCost) {
            buttonBuy.Interactable = true;
            buttonBuy.SetColor(Color.white);
            buttonBuy.UpdateText(slot.projectileCost.ToString());
        } else {
            //buttonBuy.Interactable = false;
            buttonBuy.SetColor(Color.red);
            buttonBuy.UpdateText(slot.projectileCost.ToString());
        }
    }
    private void ShowBuyStats(ProjectileDataHolder.ProjectileSlot slot) {
        levelSelect.SetText(sc.language.Get("UpgradeLevel") + " " +  slot.Level.ToString());
        float p = (slot.Level - 1) / (float)(slot.maxLevel - 1);
        if (slot.isFire) {
            stats[0].gameObject.SetActive(true);
            stats[0].SetStat(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p).ToString("F2"));
            stats[0].HideUpgrade();
            stats[1].gameObject.SetActive(true);
            stats[1].SetStat(Mathf.Lerp(slot.fireTime.x, slot.fireTime.y, p).ToString("F2"));
            stats[1].HideUpgrade();
            stats[2].gameObject.SetActive(true);
            stats[2].SetStat(Mathf.Lerp(slot.fireDamagePerSecond.x, slot.fireDamagePerSecond.y, p).ToString("F0"));
            stats[2].HideUpgrade();
        } else {
            stats[0].gameObject.SetActive(true);
            stats[0].SetStat(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p).ToString("F2"));
            stats[0].HideUpgrade();
            stats[1].gameObject.SetActive(false);
            stats[2].gameObject.SetActive(false);
        }
        
    }
    private void ShowBuyUpgrade(ProjectileDataHolder.ProjectileSlot slot) {
        levelSelect.SetText(sc.language.Get("UpgradeLevel") + " " + slot.Level.ToString());
        float p = (slot.Level - 1) / (float)(slot.maxLevel - 1);
        float p2 = (slot.Level) / (float)(slot.maxLevel - 1);
        if (slot.isFire) {
            stats[0].gameObject.SetActive(true);
            stats[0].SetStat(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p).ToString("F2"));
            stats[0].SetUpgrade(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p2).ToString("F2"));
            stats[1].gameObject.SetActive(true);
            stats[1].SetStat(Mathf.Lerp(slot.fireTime.x, slot.fireTime.y, p).ToString("F2"));
            stats[1].SetUpgrade(Mathf.Lerp(slot.fireTime.x, slot.fireTime.y, p2).ToString("F2"));
            stats[2].gameObject.SetActive(true);
            stats[2].SetStat(Mathf.Lerp(slot.fireDamagePerSecond.x, slot.fireDamagePerSecond.y, p).ToString("F0"));
            stats[2].SetUpgrade(Mathf.Lerp(slot.fireDamagePerSecond.x, slot.fireDamagePerSecond.y, p2).ToString("F0"));
        } else {
            stats[0].gameObject.SetActive(true);
            stats[0].SetStat(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p).ToString("F2"));
            stats[0].SetUpgrade(Mathf.Lerp(slot.damageScale.x, slot.damageScale.y, p2).ToString("F2"));
            stats[1].gameObject.SetActive(false);
            stats[2].gameObject.SetActive(false);
        }
        
    }

    private void OnBuy() {
        var slot = ProjectileDataHolder.Default[view.SelectViewSlotId];
        bool isSuccess = sc.pay.ReduceGold(slot.projectileCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            slot.Count++;
            SoundHolder.Default.PlayFromSoundPack(butSound);
            OnViewChange(ProjectileDataHolder.Default.Select(view.SelectViewSlotId));
            view.UpdateColors();
            projectileCount.SetText("x" + slot.Count.ToString());
            showcase.SetName(slot.name);
            showcase.Show();
        }
    }
    private void OnUpgrade() {
        var slot = ProjectileDataHolder.Default.Selected;
        if (slot.IsMaxLevel) {
            sc.ui.Tip("MaxLevel");
            return;
        }
        bool isSuccess = sc.pay.ReduceGold(slot.UpgradeCost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            //buttonUpgrade.Interactable = false;
            ProjectileDataHolder.Default.UpgradeSelected();
            SoundHolder.Default.PlayFromSoundPack(upgSound);
            OnViewChange(ProjectileDataHolder.Default.Selected);
            view.UpdateColors();
        }
    }

    private void OnExit() {
        UIManager.Default.CurrentState = UIManager.Default.DefaultPanel;
    }
}
