
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPanelShop : UIPanel {
    private LevelMaster levelMaster;
    private bool hasLevel;
    [SerializeField] private UIShopTab tabs;
    [SerializeField] private UIShopDisplay display;
    [SerializeField] private UIShowcase showcase;
    [SerializeField] private UIButton buttonExit;
    [SerializeField] private UIShopItemInfo stats;
    [SerializeField] private UIShopButtons buttons;
    [SerializeField] private Button softShopButton;
    [SerializeField] private UIHint hint;
    [SerializeField] private string butSound, upgSound;
    private List<ShopDisplayInfo> infos;
    private int currentTab;

    //public UIButton ButtonBuy => buttonBuy;
    //public UIButton ButtonUpgrade => buttonUpgrade;
    //public UIButton ButtonSelect => buttonSelect;
    public UIButton ButtonExit => buttonExit;
    //public UIShopView View => view;
    public override UIState State => UIState.Shop;

    public UIShopTab Tab => tabs;
    public UIShopButtons Buttons => buttons;
    public UIShopDisplay View => display;
    protected override void Awake() {
        base.Awake();
        tabs.OnSelect += SelectTab;
        display.OnSelectedChange += OnSelectedChange;
        buttonExit.AddListener(OnExit);
        softShopButton.onClick.AddListener(ToGoldShop);
        display.OnMove += hint.HideHint;
        
    }
    private void Start() {
        display.Init();
        tabs.Init();
        buttons.Init(OnBuy, OnUpgrade, OnSelect);

    }
    protected override void OnDestroy() {
        base.OnDestroy();
        tabs.OnSelect -= SelectTab;
        display.OnMove -= hint.HideHint;
        display.OnSelectedChange -= OnSelectedChange;
    }

    private void OnSelectedChange(ShopDisplayInfo info) {
        hint.HideHint();
        hint.gameObject.SetActive(!string.IsNullOrEmpty(info.desc));
        stats.SetData(info);
        buttons.SetData(info);
    }

    public void SelectTab(int obj) {
        currentTab = obj;
        
        switch (obj) {
            case 1:
                infos = ProjectileDataHolder.Default.GetInfos();
                break;
                case 2:
                infos = AbilityDataHolder.Default.GetInfos();
                break;
            default:
                infos = CharacterDataHolder.Default.GetInfos();
                break;
        }
        hint.HideHint();
        hint.gameObject.SetActive(!string.IsNullOrEmpty(infos[0].desc));
        display.ReplaceData(infos,true);
        stats.SetData(infos[0]);
        buttons.SetData(infos[0]);
    }
    private void UpdateData(int obj) {

        currentTab = obj;
        switch (obj) {
            case 1:
                infos = ProjectileDataHolder.Default.GetInfos();
                break;
            case 2:
                infos = AbilityDataHolder.Default.GetInfos();
                break;
            default:
                infos = CharacterDataHolder.Default.GetInfos();
                break;
        }

        display.UpdateData(infos);
        hint.HideHint();
        hint.gameObject.SetActive(!string.IsNullOrEmpty(infos[display.Selected].desc));
        stats.SetData(infos[display.Selected]);
        buttons.SetData(infos[display.Selected]);
    }
    private void OnBuy(ShopDisplayInfo info) {
        bool has = false;
        switch (currentTab) {
            case 1:
                has = ProjectileDataHolder.Default.Buy(info);
                break;
            case 2:
                has = AbilityDataHolder.Default.Buy(info);
                break;
            default:
                if (has = CharacterDataHolder.Default.Buy(info)) {
                    showcase.SetName(info.name);
                    showcase.Show();
                }
                break;
        }
        UpdateData(currentTab);
        if (has) {
           
            SoundHolder.Default.PlayFromSoundPack(butSound);
        } else {
            ToGoldShop();
        }
        levelMaster.UpdatePVPData();
    }
    private void OnUpgrade(ShopDisplayInfo info) {
        bool has = false;
        switch (currentTab) {
            case 1:
                has = ProjectileDataHolder.Default.Upgrade(info);
                break;
            case 2:
               has = AbilityDataHolder.Default.Upgrade(info);
                break;
            default:
              has = CharacterDataHolder.Default.Upgrade(info);
                break;
        }
        UpdateData(currentTab);
        if (has) {
            SoundHolder.Default.PlayFromSoundPack(upgSound);
        } else {
            ToGoldShop();
        }
        levelMaster.UpdatePVPData();
    }
    private void OnSelect(ShopDisplayInfo info) {
        switch (currentTab) {
            case 1:
                ProjectileDataHolder.Default.Select(info);
                break;
            case 2:
                AbilityDataHolder.Default.Select(info);
                break;
            default:
                CharacterDataHolder.Default.Select(info);
                break;
        }
        UpdateData(currentTab);
        levelMaster.UpdatePVPData();
    }
    public override void Show(bool animate = true) {
        RendererSystem.Default.Activate();
        tabs.gameObject.SetActive(true);
        base.Show(animate);
        SelectTab(currentTab);
        if (hasLevel) {
            var controller = levelMaster.Controllers.Current as ControllerShooter;
            if (controller != null) {
                controller.Pause();
            }
        }
    }
    public override void Hide(bool animate = true) {
        hint.HideHint();
        RendererSystem.Default.Deactivate();
        base.Hide(animate);
        showcase.Hide();
        if (hasLevel) {
            var controller = levelMaster.Controllers.Current as ControllerShooter;
            if (controller != null) {
                controller.Resume();
            }
        }
    }

    private void ToGoldShop() {
       hint.HideHint();
        SC.sc.ui.ShowDialogShop(1, () => { UpdateData(currentTab); }, () => { UpdateData(currentTab); });
    }

    protected override void OnLevelLoaded(LevelMaster level) {
        levelMaster = level;
        hasLevel = true;
    }
    private void OnExit() {
        if(hasLevel && levelMaster.State == LevelState.process)
        UIManager.Default.CurrentState = UIState.Process;
        else
        UIManager.Default.CurrentState = UIManager.Default.DefaultPanel;
    }

    public void HideTabs() {
       tabs.gameObject.SetActive(false);
    }
}
