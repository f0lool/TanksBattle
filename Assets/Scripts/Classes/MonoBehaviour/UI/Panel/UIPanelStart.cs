using SC;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPanelStart : UIPanel {

    public GameObject LayerMainSdk;

    [SerializeField] private UIText levelTitle;
    [SerializeField] private UIButton startButton, settingButton;
    [SerializeField] private UIButton prevButton, nextButton, clearBtn;
    [SerializeField] private UIButton cheatMoneyButton;
    [SerializeField] private UIButtonToggle shopButton;
    [SerializeField] private UIMenuBoostButton boostButton;
    [SerializeField] private UIButton pvpButton,pveButton;
    [SerializeField] private UISetting setting;
    [SerializeField] private UIBoost boost;
    [SerializeField] private UIPVPLobby lobby;
    [SerializeField] private UITextLevelDesc levelDesc;
    [SerializeField] private UILevelProgress levelProgress;
    private bool hasLevel;
    private LevelMaster level;

    public UIButton StartButton => startButton;
    public UIButton SettingButton => settingButton;
    public UIButton PrevButton => prevButton;
    public UIButton NextButton => nextButton;
    public UIButton ShopButton => shopButton;
    public UIButton PVPButton => pvpButton;
    public UIButton PVEButton => pveButton;
    public UIButton BoostButton => boostButton;
    public UIBoost Boost => boost;
    public UIButton CheatMoneyButton => cheatMoneyButton;

    public override UIState State => UIState.Start;
    protected override void Awake() {
        base.Awake();
        boost.Init();
        startButton.AddListener(OnStartClick);
        shopButton.AddListener(ToShop);
        settingButton.AddListener(ToSetting);
        boostButton.AddListener(ToBoost);
        pvpButton.AddListener(ToPVP);
        pveButton.AddListener(ToPVE);
        setting.Hide(false);
        boost.Hide(false);
        lobby.Hide(false);
        prevButton.AddListener(OnPrevClick);
        nextButton.AddListener(OnNextClick);
        cheatMoneyButton.AddListener(OnCheatMoneyClick);
        clearBtn.AddListener(() => { PlayerPrefs.DeleteAll(); Application.Quit(); });
        lobby.Init();
    }

    private void OnCheatMoneyClick() {
        sc.pay.AddGold(10000, "cheat");
        Debug.Log("Click");
    }

    protected override void OnLevelLoaded(LevelMaster level) {
        base.OnLevelLoaded(level);
        hasLevel = true;
        this.level = level;
        
        levelDesc.SetText(string.Empty);
        if (level.isPvp) {
            pvpButton.Hide(false);
            pvpButton.gameObject.SetActive(false);
            pveButton.Show(false);
            pveButton.gameObject.SetActive(true);
            boostButton.gameObject.SetActive(true);
            shopButton.gameObject.SetActive(true);
            levelProgress.gameObject.SetActive(false);
        } else {
            pvpButton.Show(false);
            pvpButton.gameObject.SetActive(true);
            pveButton.Hide(false);
            pveButton.gameObject.SetActive(false);
            boostButton.gameObject.SetActive(false);
            shopButton.gameObject.SetActive(true);
            levelProgress.gameObject.SetActive(true);
        }

    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
        base.OnLevelPreLoad(has, level);
        hasLevel = false;
    }
    protected override void OnDestroy() {
        base.OnDestroy();
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        boostButton.UpdateData();
        LayerMainSdk.SetActive(true);
        levelTitle.SetText(string.Empty);
        setting.Hide(false);
        boost.Hide(false);
        lobby.Hide(false); 
        bool has = (CharacterDataHolder.Default.HasAvailable(sc.pay.GetGold()) ||
                    CharacterDataHolder.Default.HasAvailableUpgrade(sc.pay.GetGold()));
        shopButton.Toggle = has;
        bool hasBoost = BoostDataHolder.Default.HasAvailable(sc.pay.GetGold());
        boostButton.Toggle = hasBoost;

        if (hasLevel) {

            if (level.isPvp) {
                levelProgress.Hide(false);
                pvpButton.Hide(false);
                pveButton.Show(false);
            } else {
                pvpButton.Show(false);
                pveButton.Hide(false);
                levelProgress.Show(false);
            }
        }
    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        pvpButton.Hide(false);
        pveButton.Hide(false);
        LayerMainSdk.SetActive(false);
        setting.Hide();
        boost.Hide();
        lobby.Hide();
        shopButton.Toggle = false;
        levelProgress.Hide();


    }
    private void OnPrevClick() {
        UIManager.Default.TransitPrevLevel();
    }
    private void OnNextClick() {
        UIManager.Default.TransitNextLevel();
    }
    private void OnStartClick() {
        Hide();
        LevelManager.Default.StartLevel();
    } 
    private void ToShop() {
        UIManager.Default.CurrentState = UIState.Shop;
    }
    private void ToSetting() {
        setting.Show();
    }
    private void ToBoost() {
        boost.Show();
    }
    private void ToPVP() {
        lobby.Show();
    }
    private void ToPVE() {
        GameData.Default.opponents.ClearSave();
        LevelManager.Default.Stage.CurrentLevelCount++;
        UIManager.Default.TransitChangeStage();
    }
}
