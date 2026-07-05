using SC;
using System;
using System.Collections;
using UnityEngine;


public class UIPanelProcess : UIPanel {
    protected bool hasLevel;
    protected LevelMaster levelMaster;
    [SerializeField] private UIArea scopeButton, unScopeButton;
    [SerializeField] private UIScopeIndicator scope;
    [SerializeField] private UIElement crosshair;
    [SerializeField] private UITargetProgress targetProgress;
    [SerializeField] private UIPVPTargetProgress pvpTargetProgress;
    [SerializeField] private UIProgressBar spotProgress, reloadProgress;
    [SerializeField] private UIProgressHealth healthProgress, buildingHealthProgress;
    [SerializeField] private UIAbilityButton abilityButton;
    [SerializeField] private UIText reloadInfo;
    [SerializeField] private UIHurt hurt;
    [SerializeField] private UIElement ammoUI;
    [SerializeField] private UIBoostIndicator boostIndicator;
    [SerializeField] private GameObject noAmmoInfo;
    [SerializeField] private UIBoostHealButton healButton;
    [SerializeField] private UIPVPTimer timer;
    [SerializeField] private UIButtonToggle boostButton;
    [SerializeField] private UIBoost boost;
    [SerializeField] private UIPowerup powerup;
    private bool scopeClicked;
    //[SerializeField] private UIProgressBar rocketReloadProgress;
    //[SerializeField] private UIText rocketReloadInfo;

    [SerializeField] private UIButton switchButton;
    [SerializeField] private UIWeaponInfo weapon;
    [SerializeField] private UIButton BtnBackMenu;

    [SerializeField] private UIButton winBtn, failBtn;
    private int currentProjectileId;
    public ProjectileDataHolder.ProjectileSlot currentProjectile;

  //  private float rocketReloadTimeLeft = 0;

    private float buildingMaxHealth = 0;

    //protected bool inScope;
    private float timeScope;

    private bool hasShooter,hasFollow;
    //private bool rocketIsReload = false;
    private ControllerShooter controllerShooter;
    private ControllerFollow controllerFollow;

    public UIArea ScopeButton => scopeButton;
    public override UIState State => UIState.Process;


    //[SerializeField] private UIButton BtnDefaultProjectile;
    //[SerializeField] private UIButton BtnPiercingProjectile;
    //[SerializeField] private UIButton BtnFireProjectile;
    //[SerializeField] private UIButton BtnRocketShoot;

  //  [SerializeField] private UIText piercingProjectileCount, fireProjectileCount, rocketProjectileCount;

    protected override void Awake() {
        base.Awake();
        UIManager.Default.Input.PointerDown += OnPointerDown;
        UIManager.Default.Input.PointerUp += OnPointerUp;
        scope.Hide(false);
        crosshair.Hide(false);
        scopeButton.Hide(false);
        //BtnRocketShoot.Hide(false);
        targetProgress.Show(false);
        pvpTargetProgress.Show(false);
        spotProgress.Hide(false);
        healthProgress.Hide(false);
        boost.Hide(false);
        buildingHealthProgress.Hide(false);
        reloadProgress.Hide(false);
        ammoUI.Hide(false);
        hurt.Hide(false);
        timer.gameObject.SetActive(false);
        BtnBackMenu.AddListener(OnBackMenu);
        boostButton.AddListener(ToBoost);
        switchButton.AddListener(OnSwitch);
        currentProjectileId = 0;
        boost.OnHide += OnBoostHide;
        winBtn.AddListener(() => { levelMaster.ForceWin(); });
        failBtn.AddListener(() => { levelMaster.ForceFail(); });
        PowerupDataHolder.Default.OnChange += OnPowerupChange;
    }
    private bool HasAmmo() => currentProjectile != null && (currentProjectile.Count > 0 || currentProjectile.infinity);
    private void OnSwitch() {
        currentProjectileId++;
        if (currentProjectileId >= ProjectileDataHolder.Default.Count + 1)
            currentProjectileId = 0;
        if (currentProjectileId == 0) {
            currentProjectile = ProjectileDataHolder.Default.defaultProjectile;
            ProjectileDataHolder.Default.Select(-1);
        } else {
            currentProjectile = ProjectileDataHolder.Default[currentProjectileId - 1];
            ProjectileDataHolder.Default.Select(currentProjectileId-1);
        }
        if (hasShooter)
            noAmmoInfo.gameObject.SetActive(!HasAmmo());
        weapon.SetData(currentProjectile);
    }
    private void SwitchDefault() {
        currentProjectileId = 0;
        currentProjectile = ProjectileDataHolder.Default.Selected;
        if(hasShooter)
        noAmmoInfo.gameObject.SetActive(!HasAmmo());
        weapon.SetData(currentProjectile);
    }
    //private void OnButtonRocketShoot() {
    //    controllerShooter.RocketShoot();
    //    ProjectileDataHolder.Default[2].Count--;
    //    rocketProjectileCount.SetText("x" + ProjectileDataHolder.Default[2].Count.ToString());
    //    //BtnRocketShoot.gameObject.SetActive(false);
    //    BtnRocketShoot.Interactable = false;

    //    if (ProjectileDataHolder.Default[2].Count > 0) {
    //        StartCoroutine(RocketReload());
    //    }
    //}

    //private IEnumerator RocketReload() {
    //    rocketIsReload = true;
    //    rocketReloadTimeLeft = GameData.Default.rocketReloadTime;

    //    rocketReloadProgress.Show();
    //    rocketReloadProgress.SetProgressDirect(0f);
        
    //    for(int i = 0; i  < GameData.Default.rocketReloadTime * 10;  i++) {
    //        rocketReloadTimeLeft -= 0.1f;
    //        rocketReloadProgress.SetProgress(1 - rocketReloadTimeLeft / GameData.Default.rocketReloadTime);
    //        //rocketReloadProgress.SetProgressDirect()
    //        rocketReloadInfo.SetText(rocketReloadTimeLeft.ToString("F1"));
    //        yield return new WaitForSeconds(0.1f);
    //    }
    //    //yield return new WaitForSeconds(GameData.Default.rocketReloadTime);
    //    //BtnRocketShoot.gameObject.SetActive(true);
    //    rocketReloadProgress.Hide();
    //    BtnRocketShoot.Interactable = true;
    //    rocketIsReload = false;
    //}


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
        boost.OnHide -= OnBoostHide;
        if (hasLevel) {
            levelMaster.OnPlayerChange -= OnPlayerChange;
            levelMaster.OnPlayerUpgrade -= OnPlayerUpgrade;
        }
        PowerupDataHolder.Default.OnChange -= OnPowerupChange;
    }

    public override void Show(bool animate = true) {
        base.Show(animate);
        scope.Hide(false);
        hurt.Hide(false);
        if (hasLevel && levelMaster.isPvp && !boostIndicator.UpdateData()) {
            boostButton.gameObject.SetActive(true);
            bool hasBoost = BoostDataHolder.Default.HasAvailable(sc.pay.GetGold());
            boostButton.Toggle = hasBoost;
        } else {
            boostButton.gameObject.SetActive(false);
            
            //boostIndicator.gameObject.SetActive(false);
        }
        if (hasLevel && !levelMaster.isPvp) {
            boostIndicator.gameObject.SetActive(false);

        }
        powerup.gameObject.SetActive(levelMaster.isPvp);
        powerup.UpdateData(PowerupDataHolder.Default.actives);
        if(hasLevel && levelMaster.isPvp)
        healButton.UpdateData();
        else
            healButton.gameObject.SetActive(false);
        scope.SetColorDirect(Color.gray);
        if (hasShooter) {
            scopeButton.Show();
            crosshair.Show();
            ammoUI.Show();
            noAmmoInfo.gameObject.SetActive(!HasAmmo());
        } else {
            crosshair.Hide(false);
            scopeButton.Hide(false);
            noAmmoInfo.gameObject.SetActive(false);
        }
        //if (hasLevel && levelMaster.PlayerDamage.IsActive && hasShooter) 
        //    spotProgress.Show();
        //else {
        //    spotProgress.Hide(false);
        //}

            SwitchDefault();




        ProjectileDataHolder.Default.AppendUpgrade();

        if (hasLevel) {
            if (levelMaster.isPvp) {
                abilityButton.Hide(false);
                targetProgress.Hide(false);
                BtnBackMenu.gameObject.SetActive(false);
                pvpTargetProgress.Show();
                pvpTargetProgress.SetTargets(levelMaster.CharacterHolder);
            } else {
                BtnBackMenu.gameObject.SetActive(true);
                pvpTargetProgress.Hide(false);
                targetProgress.Show();
                targetProgress.SetTargets(levelMaster.CharacterHolder);
            }
        }

    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        scope.Hide();
        crosshair.Hide();
        scopeButton.Hide();
        ammoUI.Hide();
        boostIndicator.HideHint();
        powerup.HideHint();
        //abilityButton.Hide();
        targetProgress.Hide();
        pvpTargetProgress.Hide();
        healthProgress.Hide();
        boost.Hide();
        buildingHealthProgress.Hide();
        reloadProgress.Hide(false);
        spotProgress.Hide(false);
       // BtnRocketShoot.gameObject.SetActive(false);
        hurt.Hide();
    }
    protected override void OnLevelLoaded(LevelMaster level) {
        levelMaster = level;
        hasLevel = true;
        boost.Init();
        OnPlayerChange(level.Player);
        level.OnPlayerChange += OnPlayerChange;
        level.OnPlayerUpgrade += OnPlayerUpgrade;

        //rocketIsReload = false;

        //rocketReloadProgress.Hide();


        if (level.isPvp) {
            timer.Init(level);
            timer.gameObject.SetActive(true);
        } else
            timer.gameObject.SetActive(false);

        level.Controllers.OnChange += OnChange;
        level.Controllers.OnPreChange += OnPreChange;


        abilityButton.SetLevel(levelMaster);
        healthProgress.SetProgressDirect(1f);

 


    }
    private void OnPlayerChange(Character character) {
        if (levelMaster.Player != null) {
            healButton.SetPlayer(levelMaster.Player);
            levelMaster.Player.Weapon.OnReloadChange -= OnControllerReload;
            levelMaster.Player.OnHurt -= OnPlayerHurt;
            levelMaster.Player.OnHeal -= OnPlayerHeal;
        }
        scope.ChangeCrosshair(CharacterDataHolder.Default.Selected.crosshair);
        healthProgress.SetHealth(character.Health);
        character.OnHurt += OnPlayerHurt;
        character.OnHeal += OnPlayerHeal ;

        character.Weapon.OnReloadChange += OnControllerReload;
    }
    private void OnPlayerUpgrade(Character character) {
        healthProgress.SetHealth(character.Health);
    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
        if (has) {
            levelMaster = level;
            level.Player.OnHurt -= OnPlayerHurt;
            level.Controllers.OnChange -= OnChange;
            level.Controllers.OnPreChange -= OnPreChange;
            level.OnPlayerChange -= OnPlayerChange;
            level.OnPlayerUpgrade -= OnPlayerUpgrade;
            buildingMaxHealth = 0;

            targetProgress.ClearTargets();
            pvpTargetProgress.ClearTargets();
            level.Player.Weapon.OnReloadChange -= OnControllerReload;
        }
    }
    protected virtual void OnChange(ControllerBase controller) {
        controller.OnAppear += OnAppearController;
        controller.OnAppearHandleEnd += OnAppearHandleEnd;
        controller.OnHide += OnHideController;
        if (hasShooter = controller is ControllerShooter) {

            controllerShooter = controller as ControllerShooter;
            controllerShooter.OnControlChange += OnControllerControlChange;
            controllerShooter.OnAlarm += OnControllerAlarm;
            controllerShooter.OnScopeChange += OnControllerScopeChange;


        } else {
            noAmmoInfo.gameObject.SetActive(false);
            crosshair.Hide(false);
            scopeButton.Hide(false);
            ammoUI.Hide(false);

            //BtnRocketShoot.gameObject.SetActive(false);
            reloadProgress.Hide(false);
            spotProgress.Hide(false);

            if (hasFollow = controller is ControllerFollow) {
                controllerFollow = controller as ControllerFollow;
            }

        }
        if (hasShooter && hasLevel && !levelMaster.isPvp)
            abilityButton.Show(true);
        else
            abilityButton.Hide(false);

    }
    protected virtual void OnPreChange(ControllerBase controller) {
        controller.OnAppear -= OnAppearController;
        controller.OnAppearHandleEnd -= OnAppearHandleEnd;
        controller.OnHide -= OnHideController;
        if (hasShooter) {
            controllerShooter.OnControlChange -= OnControllerControlChange;
            controllerShooter.OnAlarm -= OnControllerAlarm;
            controllerShooter.OnScopeChange -= OnControllerScopeChange;
        }
    }
    protected virtual void OnAppearController() {
        
    }
    protected virtual void OnAppearHandleEnd() {
        if (hasShooter) {
            
            if(controllerShooter.LevelType == LevelType.Defender) {
                buildingHealthProgress.Show();
                controllerShooter.Building.OnHurt += OnBuildHurt;
                if (buildingMaxHealth == 0) {
                    buildingHealthProgress.SetHealth(controllerShooter.Building.Health);
                    buildingMaxHealth = controllerShooter.Building.Health;
                } else {
                    buildingHealthProgress.SetHealth(buildingMaxHealth);
                }

                buildingHealthProgress.SetProgressDirect(controllerShooter.Building.Health / buildingMaxHealth);
            }

            
            ammoUI.Show();
            //if(!levelMaster.isPvp)
            //    abilityButton.Show();
            crosshair.Show();
            controllerShooter.SetBuildingTarget();
            scopeButton.Show();

            //if (ProjectileDataHolder.Default[2].Count > 0 && !rocketIsReload) {
            //    BtnRocketShoot.Interactable = true;
            //} else {
            //    BtnRocketShoot.Interactable = false;
            //}
            //BtnRocketShoot.gameObject.SetActive(true);
        }
    }
    protected virtual void OnHideController() {
        if (hasShooter) {
            Hide();
        }
    }
    private void OnControllerReload(bool reload) {
        if (hasShooter) {
            if (reload) {
                crosshair.Hide();
                scopeButton.Hide();
                //BtnRocketShoot.gameObject.SetActive(false);
                reloadProgress.Show();
                reloadProgress.SetProgressDirect(0f);
                spotProgress.Show();
                spotProgress.SetProgressDirect(0f);
                reloadInfo.SetText(levelMaster.Player.Weapon.ReloadTimeLeft.ToString("F1"));
                if (hasShooter)
                    noAmmoInfo.gameObject.SetActive(!HasAmmo());
            } else {
                reloadProgress.Hide();
                spotProgress.Hide();
                crosshair.Show();
                scopeButton.Show();
                //BtnRocketShoot.gameObject.SetActive(true);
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
    private void OnBuildHurt(DamageStruct damage) {
        buildingHealthProgress.SetProgress(controllerShooter.Building.Health / buildingMaxHealth);
    }

    private void OnControllerAlarm() {
        healthProgress.Show();
        //if (controllerShooter.AlwaysDamage)
        //    spotProgress.Show();
    }
    private void OnPointerDown(Vector3 inputUI) {
        if (canvas.enabled && hasShooter) {
            var input = UIManager.Default.Input;
            boostIndicator.HideHint();
            powerup.HideHint();
            if (!controllerShooter.InScope &&
                controllerShooter.CanZoom &&
                !input.InDrag &&
                scopeButton.Contains(inputUI)) {


                scopeClicked = true;

                if (levelMaster.isAA) {
                    
                    scopeButton.Hide();
                } else {

                    if (currentProjectile.isHoming && currentProjectile.Count > 0) {
                        if (currentProjectile.Count > 0 && !currentProjectile.infinity) {
                            currentProjectile.Count -= 1;
                            weapon.SetData(currentProjectile);
                            controllerShooter.RocketShoot();
                        }
                    } else
                        OnScopeClick();
                }

                
            } else {
                scopeButton.Hide();
                scopeClicked = false;
                //BtnRocketShoot.gameObject.SetActive(false);
            }

            if (hasLevel)
                levelMaster.Controllers.InputDown(input);

        }
    }
    private void OnPointerUp(Vector3 inputUI) {
       
        if (canvas.enabled && hasShooter) {
            if (Time.time - timeScope <= 0.15f) {
                UIManager.Default.Input.Has = false;
                if (hasLevel)
                    levelMaster.Controllers.InputUp(UIManager.Default.Input);
                return;
            }


            if (!levelMaster.isAA)
                Shoot();
            else if (!levelMaster.Player.Weapon.InReload) {
                crosshair.Show();
                scopeButton.Show();
                scopeClicked = false;
            }



            //BtnRocketShoot.gameObject.SetActive(true);

            if (hasLevel)
                levelMaster.Controllers.InputUp(UIManager.Default.Input);
        }
    }
    private void Shoot() {
        if (controllerShooter.InScope && (currentProjectile.Count > 0 || currentProjectile.infinity) && controllerShooter.InputShoot(currentProjectile)) {



            if (currentProjectile.Count > 0 && !currentProjectile.infinity) {
                currentProjectile.Count -= 1;
                weapon.SetData(currentProjectile);
            }
            if (UIManager.Default.Input.Has && this.gameObject.activeInHierarchy) {
                StartCoroutine(ScopeDelay());
            }
        } else {
            if (controllerShooter.InScope)
                controllerShooter.InputZoomOut();
            else if (!levelMaster.Player.Weapon.InReload) {
                crosshair.Show();
                scopeButton.Show();

            }
        }
    }
    private IEnumerator ScopeDelay() {
        yield return new WaitForSeconds(GameData.Default.scopeReturnDelay);
        controllerShooter.InputZoomOut();
    }
    protected virtual void Update() {
        if (canvas.enabled && hasLevel) {
            if (UIManager.Default.Input.Has && hasShooter) {
                levelMaster.Controllers.InputDown(UIManager.Default.Input);
                if (scopeClicked && levelMaster.isAA)
                    {
                    controllerShooter.InputShoot(currentProjectile);
                }
            }

            if (hasShooter) {
                //if (levelMaster.PlayerDamage.IsActive) {
                //    if (levelMaster.PlayerDamage.Percent >= spotProgress.Percent)
                //        spotProgress.SetProgress(levelMaster.PlayerDamage.Percent);
                //    else
                //        spotProgress.SetProgressDirect(levelMaster.PlayerDamage.Percent);

                //}
                if (levelMaster.Player.Weapon.InReload) {
                    var p = 1f - levelMaster.Player.Weapon.ReloadPercent;
                    reloadProgress.SetProgress(p);
                    spotProgress.SetProgress(p);
                    reloadInfo.SetText(levelMaster.Player.Weapon.ReloadTimeLeft.ToString("F1"));
                }
                if (controllerShooter.InScope) {
                    var hit = levelMaster.Player.Weapon.GetHit();
                    // Debug.Log("hit:" + hit.type);
                    if (hit.type == HitType.destructible)
                        scope.SetColor(hit.destructible.Color);
                    else
                        scope.SetColor(Color.gray);
                }
            }
        }

        

    }
    private void OnControllerScopeChange(bool change) {
        if (change) {
           // if (!controllerShooter.AlwaysDamage)
               // spotProgress.Show();
        } else {
           // if (!controllerShooter.AlwaysDamage)
               // spotProgress.Hide();
            scope.Hide();
            if (!levelMaster.Player.Weapon.InReload) {
                crosshair.Show();
                //Debug.Log("OnControllerScopeChange");
                scopeButton.Show();
                //BtnRocketShoot.gameObject.SetActive(true);
            }
        }

    }
    private void OnControllerControlChange(bool active) {
        if (!active) {
            Hide(false);
        }
    }
    public void OnScopeClick() {
        if (hasShooter && !controllerShooter.InScope && controllerShooter.State == ControllerBase.ControllerState.inProcess && !controllerShooter.InReload && HasAmmo()) {
            if (GameData.Default.doubleClickScopeControl) {
                timeScope = Time.time;
            }
            boostIndicator.HideHint();
            powerup.HideHint();
            controllerShooter.InputZoomIn();
            scope.Show();
            crosshair.Hide();

            //BtnRocketShoot.gameObject.SetActive(false);
        }
    }
    private void OnPowerupChange() {
        powerup.UpdateData(PowerupDataHolder.Default.actives);
    }
    private void ToBoost() {
        boost.Show();
        if (hasShooter)
            controllerShooter.Pause();
        if(hasFollow)
            controllerFollow.Pause();
    }
    private void OnBoostHide() {
        if (hasShooter)
            controllerShooter.Resume();
        if (hasFollow)
            controllerFollow.Resume();
    }
}