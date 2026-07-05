using SC;
using UnityEngine;

public class UIPanelAntiAir : UIPanel {
    protected bool hasLevel;
    protected LevelMaster levelMaster;
    [SerializeField] private UIElement crosshair;
    [SerializeField] private UITargetProgress targetProgress;
    [SerializeField] private UIProgressHealth healthProgress;
    //[SerializeField] private UIProgressBar spotProgress;
    [SerializeField] private UIHurt hurt;
    [SerializeField] private UIWeaponInfo weapon;
    [SerializeField] private UIButton BtnBackMenu;
    [SerializeField] private UIButtonPress shootButton;
    [SerializeField] private UIZoom zoom;
    [SerializeField] private UIAAEnemyIndicator indicator;
    private bool hasController;
    private ControllerAntiAir controller;
    [SerializeField] private UIButton winBtn, failBtn;
    private Vector3 defaultCrosshairPos;

    public override UIState State => UIState.ProcessAA;

    protected override void Awake() {
        base.Awake();
        UIManager.Default.Input.PointerDown += OnPointerDown;
        UIManager.Default.Input.PointerUp += OnPointerUp;
        crosshair.Hide(false);
        targetProgress.Show(false);
        healthProgress.Hide(false);
        //spotProgress.Hide(false);
        hurt.Hide(false);
        BtnBackMenu.AddListener(OnBackMenu);
        zoom.Slider.onValueChanged.AddListener(OnZoomChange);
        defaultCrosshairPos = crosshair.transform.position;
        winBtn.AddListener(() => { levelMaster.ForceWin(); });
        failBtn.AddListener(() => { levelMaster.ForceFail(); });

    }


    private void OnBackMenu() {
        Debug.Log("OnBackMenu");
        LevelManager.Default.Clear();
        LevelManager.Default.Start();
        UIManager.Default.CurrentState = UIManager.Default.DefaultPanel;
        sc.sdk.OnCommonOpportunity(sc.app.events.EventType.Opportunity_GiveUp);
    }

    protected override void OnDestroy() {
        base.OnDestroy();
        UIManager.Default.Input.PointerDown -= OnPointerDown;
        UIManager.Default.Input.PointerUp -= OnPointerUp;
        if (hasLevel) {
            levelMaster.OnPlayerChange -= OnPlayerChange;
            levelMaster.OnPlayerUpgrade -= OnPlayerUpgrade;
        }
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        hurt.Hide(false);
        targetProgress.Show();
        //spotProgress.Show();
        healthProgress.Show();
        weapon.SetData(ProjectileDataHolder.Default.defaultAA);
        ProjectileDataHolder.Default.AppendUpgrade();
    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        crosshair.Hide();
        targetProgress.Hide();
        healthProgress.Hide();
        //spotProgress.Hide();
        hurt.Hide();
    }
    protected override void OnLevelLoaded(LevelMaster level) {
        levelMaster = level;
        hasLevel = true;
        OnPlayerChange(level.Player);
        level.OnPlayerChange += OnPlayerChange;
        level.OnPlayerUpgrade += OnPlayerUpgrade;

        level.Controllers.OnChange += OnChange;
        level.Controllers.OnPreChange += OnPreChange;
     //   spotProgress.SetProgressDirect(0f);
        targetProgress.SetTargets(levelMaster.CharacterHolder);
        indicator.SetTargets(levelMaster);
        healthProgress.SetProgressDirect(1f);
        zoom.Slider.value = 0f;
    }
    private void OnPlayerChange(Character character) {
        if (levelMaster.Player != null) {
            levelMaster.Player.Weapon.OnReloadChange -= OnControllerReload;
            levelMaster.Player.OnHurt -= OnPlayerHurt;
            levelMaster.Player.OnHeal -= OnPlayerHeal;
        }
        healthProgress.SetHealth(character.MaxHealth);
        character.OnHurt += OnPlayerHurt;
        character.OnHeal += OnPlayerHeal;
        character.Weapon.OnReloadChange += OnControllerReload;
    }
    private void OnPlayerUpgrade(Character character) {
        healthProgress.SetHealth(character.MaxHealth);
    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
        if (has) {
            levelMaster = level;
            level.Player.OnHurt -= OnPlayerHurt;
            level.Controllers.OnChange -= OnChange;
            level.Controllers.OnPreChange -= OnPreChange;
            level.OnPlayerChange -= OnPlayerChange;
            level.OnPlayerUpgrade -= OnPlayerUpgrade;
            targetProgress.ClearTargets();
            level.Player.Weapon.OnReloadChange -= OnControllerReload;
        }
    }
    protected virtual void OnChange(ControllerBase controller) {
        controller.OnAppear += OnAppearController;
        controller.OnAppearHandleEnd += OnAppearHandleEnd;
        controller.OnHide += OnHideController;
        this.controller = controller as ControllerAntiAir;
        if (this.controller != null) {

            hasController = true;
            this.controller.OnControlChange += OnControllerControlChange;

        } else {
            crosshair.Hide(false);
        }


    }
    protected virtual void OnPreChange(ControllerBase controller) {
        controller.OnAppear -= OnAppearController;
        controller.OnAppearHandleEnd -= OnAppearHandleEnd;
        controller.OnHide -= OnHideController;
        if (hasController) {
            hasController = false;
            this.controller.OnControlChange -= OnControllerControlChange;
        }
    }
    protected virtual void OnAppearController() {

    }
    protected virtual void OnAppearHandleEnd() {
        if (hasController) {
            crosshair.Show();
        }
    }
    protected virtual void OnHideController() {
        if (hasController) {
            Hide();
        }
    }
    private void OnControllerReload(bool reload) {
        if (hasController) {
            if (reload) {
                crosshair.Hide();
            } else {
                crosshair.Show();
            }
        }
    }
    private void OnPlayerHurt(DamageStruct damage) {
        healthProgress.SetProgress(levelMaster.Player.Percent);
        hurt.Show();
    }
    private void OnPlayerHeal() {
        healthProgress.SetProgress(levelMaster.Player.Percent);
    }
    private void OnPointerDown(Vector3 inputUI) {
        if (canvas.enabled && hasController) {
            var input = UIManager.Default.Input;

            if (hasLevel)
                levelMaster.Controllers.InputDown(input);

        }
    }
    private void OnPointerUp(Vector3 inputUI) {

        if (canvas.enabled && hasController) {
            if (hasLevel)
                levelMaster.Controllers.InputUp(UIManager.Default.Input);
        }
    }
    private void OnZoomChange(float arg0) {
        if (hasController) {
            controller.Zoom(arg0);
        }
    }

    protected virtual void Update() {
        if (canvas.enabled && hasLevel) {
            if (UIManager.Default.Input.Has && hasController) {
                levelMaster.Controllers.InputDown(UIManager.Default.Input);
                //if (scopeClicked && levelMaster.isAA) {
                //    controllerShooter.InputShoot(currentProjectile);
                //}
            }

            if (hasController) {
                var p = controller.Progress;
                //if (levelMaster.PlayerDamage.IsActive) {
                //    if (levelMaster.PlayerDamage.Percent >= spotProgress.Percent)
                //        spotProgress.SetProgress(levelMaster.PlayerDamage.Percent);
                //    else
                //        spotProgress.SetProgressDirect(levelMaster.PlayerDamage.Percent);

                //}
                if (p > -1f && p < 1f) {
                    if (shootButton.Pressed)
                    controller.InputShoot();
                    if (levelMaster.isAA)
                    indicator.Execute();
                }
                //if (levelMaster.Player.Weapon.InReload) {
                //    reloadProgress.SetProgress(1f - levelMaster.Player.Weapon.ReloadPercent);
                //    reloadInfo.SetText(levelMaster.Player.Weapon.ReloadTimeLeft.ToString("F1"));
                //}
            }
        }
    }
    private void LateUpdate() {
        if (canvas.enabled && hasLevel && controller.HasTarget) {
            var player = CinemachineBrain.Default.Camera;
            var pos = RectTransformUtility.WorldToScreenPoint(player, controller.Target.transform.position);
            crosshair.transform.position = pos;

        } else {
            crosshair.transform.position = defaultCrosshairPos;
        }
    }
    private void OnControllerControlChange(bool active) {
        if (!active) {
            Hide(false);
        }
    }
}