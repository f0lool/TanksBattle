using DG.Tweening;
using System;
using UnityEngine;

public enum LevelType {
    Default,
    Defender,
    Attacker,
}

public class ControllerShooter : ControllerCamera {
    private bool hasLevel;
    protected LevelMaster levelMaster;
    [SerializeField] private LevelType levelType;
    [SerializeField] private float inputScopeScale = 1.0f;
    [SerializeField] private float timeToCast = 0.1f;
    private float nextCast;
    protected CharacterHolder characterHolder;
    [SerializeField] private bool canKillCamera = true;
    [SerializeField] private float damageTimeScale = 1f;
    [SerializeField] private bool inAlarm;
    [SerializeField] private bool alwaysDamage;
    [SerializeField] private Character building;
    protected Character player;
    private PlayerDamage playerDamage;
    private PlayerCamera playerCamera;
    private KillCamera killCamera;
    private PlayerCannonView playerCannonView;
    private bool inScope;
    [SerializeField] protected CharacterAI[] affectTargets;
    [SerializeField] private SpawnPoint[] spawnPoints;

    [SerializeField] private CharacterAI buildingTarget;

    public LevelType LevelType => levelType;

    public Character Building => building;
    public CharacterAI[] RawTargets => affectTargets;
    public bool InScope => inScope;
    public bool AlwaysDamage => alwaysDamage;
    public bool InReload => player.Weapon.InReload;
    public bool CanZoom => !player.Weapon.InReload;
    public System.Action<bool> OnScopeChange;
    public System.Action OnAlarm;
    public System.Action<bool> OnReload;
    private Vector3 inputSecondStart;
    private bool hasSecondStart;

    private void Awake() {
        playerCamera = cam as PlayerCamera;

    }
    protected virtual void OnDestroy() {
        PowerupDataHolder.Default.OnChange -= ApplyBoost;
        PowerupDataHolder.Default.OnAdd -= OnPowerupAdd;
        if (hasLevel) {
            levelMaster.OnPlayerChange -= OnPlayerChange;
            player.OnDeath -= OnPlayerDeath;
            player.OnHurt -= OnPlayerHurt;
        }
    }



    public override float Progress {
        get {

            if (levelType == LevelType.Defender) {
                if (building.IsAlive) {
                    bool alive = false;
                    for (int i = 0; i < affectTargets.Length; i++) {
                        if (affectTargets[i].Character.IsAlive) {
                            alive = true;
                            break;
                        }

                    }

                    return alive ? 0f : 1f;
                } else
                    return -1;
            } else if (levelType == LevelType.Attacker) {
                if (player.IsAlive) {
                    bool alive = false;
                    if (buildingTarget.Character.IsAlive) {
                        alive = true;
                    }

                    return alive ? 0f : 1f;
                } else
                    return -1;
            } else {
                if (player.IsAlive) {
                    bool alive = false;
                    for (int i = 0; i < affectTargets.Length; i++) {
                        if (affectTargets[i].Character.IsAlive) {
                            alive = true;
                            break;
                        }

                    }

                    return alive ? 0f : 1f;
                } else
                    return -1;
            }
        }
    }

    protected bool InAlarm { get => inAlarm; set { inAlarm = value; if(inAlarm) OnAlarm?.Invoke(); } }

    public virtual bool KillCameraCheck() {
        if(levelType == LevelType.Attacker)
            return false;
        else
            return canKillCamera && player.IsAlive && characterHolder.AliveCount <= 1;
    }
    public override void Init(LevelMaster levelMaster) {
        hasLevel = true;
        this.levelMaster = levelMaster;
        this.levelMaster.OnPlayerChange += OnPlayerChange;
        OnPlayerChange(this.levelMaster.Player);
        killCamera = levelMaster.KillCamera;
        characterHolder = levelMaster.CharacterHolder;
        playerDamage = levelMaster.PlayerDamage;
        playerCannonView = CinemachineBrain.Default.Camera.GetComponent<PlayerCannonView>();

        base.Init(levelMaster);

    }
    public override bool Appear() {
        if (base.Appear()) {
            if (levelMaster.isPvp) {
                PowerupDataHolder.Default.OnChange += ApplyBoost;
                PowerupDataHolder.Default.OnAdd += OnPowerupAdd;
                ApplyBoost();
            }
            return true;
        }
        return false;
    }

    private void OnPlayerChange(Character character) {
        if (player != null) {
            player.OnDeath -= OnPlayerDeath;
            player.Weapon.ReloadScale = 1f;
            player.Weapon.DamageScale = 1f;
        }
        player = character;
        player.OnDeath += OnPlayerDeath;
        player.OnHurt += OnPlayerHurt;
    }
    private void OnPlayerHurt(DamageStruct damage) {
        playerCamera.Animation.Hurt();
    }
    private void OnPlayerDeath(DamageStruct damage) {
        if (inScope) {
            playerCamera.Zoom.ZoomDefault();
            playerCannonView.SetVisibility(false);
        }
        inScope = false;
        CanInput = false;
        playerCamera.Rotation.SetRotation(Vector3.zero);
        player.Weapon.StopReload();
    }
    protected override bool HandleProcess() {
        HandleCameraRotation();
        HandleCast();
        player.Movement.Orientation.RotateToDirection(playerCamera.Rotation.Forward);
        if (!inScope)
            return base.HandleProcess();
        else
            return false;
    }
    private void HandleCameraRotation() {
        if (hasInput && CanInput) {
            playerCamera.Rotation.Rotate(inputDeltaUI);
        }
    }
    private void HandleCast() {
        if ((inScope || levelMaster.isAA) && hasInput && CanInput && Time.time >= nextCast) {
            Transform origin = playerCamera.Virtual.transform;
            player.Weapon.Cast(origin.position, origin.position + origin.forward * player.Weapon.Length);
            nextCast = Time.time + timeToCast;
        }
    }
    public override void InputDown(UIDrag inputUI) {
        base.InputDown(inputUI);
        if (hasInput) {

            var scale = inScope ? GameData.Default.inputScopeRotationScale * inputScopeScale : GameData.Default.inputScopeRotationScale;
            inputDeltaUI = inputDeltaUI * scale;
            hasSecondStart = false;
        }
    }
    public override void InputUp(UIDrag inputUI) {
        base.InputUp(inputUI);
        hasSecondStart = false;
    }
    public void RocketShoot() {
        Transform origin = playerCamera.Virtual.transform;

        CharacterAI randomTarget = null;

        foreach (var target in affectTargets) {
            if (target.Character.IsAlive) {
                randomTarget = target;
            }
        }

        if(randomTarget == null && levelType == LevelType.Attacker) {
            randomTarget = buildingTarget;
        }

        if(randomTarget == null) { return; }

        playerCannonView.PlayEffect();

        var d = new DamageStruct(player.Weapon.Damage * randomTarget.Character.DamageScale * ProjectileDataHolder.Default[2].projectile.DamageScale);

        randomTarget.Character.PiercingHurt(d);
        player.Weapon.ShootSimulate();
        playerCamera.Animation.Recoil();
        if (!InAlarm) {
            InAlarm = true;
            for (int i = 0; i < affectTargets.Length; i++) {
                if (levelType != LevelType.Defender)
                    affectTargets[i].SetTarget(player);
                else
                    affectTargets[i].SetTarget(building);
            }
            if (alwaysDamage && !playerDamage.IsActive)
                playerDamage.Execute();
           // OnAlarm?.Invoke();
        } else {
            if (!alwaysDamage)
                playerDamage.Stop();
        }
    }

    public void SetBuildingTarget() {
        if(levelType == LevelType.Defender) {
            for (int i = 0; i < spawnPoints.Length; i++) {
                spawnPoints[i].Spawn();
            }

            for (int i = 0; i < affectTargets.Length; i++) {
                affectTargets[i].SetTarget(building);
            }
        }
    }

    protected void ApplyBoost() {

        if (enabled && levelMaster != null && levelMaster.isPvp) {

            var boost = BoostDataHolder.Default.GetBoost();
            if (boost != null) {
                switch (boost.type) {
                    case BoostType.Reload:
                        player.Weapon.ReloadScale = boost.value;
                        break;
                    case BoostType.Damage:
                        player.Weapon.DamageScale = boost.value;
                        break;
                    default:
                        break;
                }
            }
            var active = PowerupDataHolder.Default.actives;
            for (int i = 0; i < active.Count; i++) {
                var a = active[i];
                var power = PowerupDataHolder.Default.Get(a.type);
                switch (power.type) {
                    case PowerupType.health:
                        player.Health = player.Health + player.MaxHealth * power.power;
                            a.count = 0;
                        active[i] = a;
                        break;
                    case PowerupType.damage:
                        player.Weapon.DamageScale = player.Weapon.DamageScale + power.power * a.count;
                        break;
                    case PowerupType.reload:
                        player.Weapon.ReloadScale = player.Weapon.ReloadScale + power.power * a.count;
                        break;
                    default:
                        break;
                }
            }
        }
    }
    private void OnPowerupAdd(PowerupType type) {
        if (enabled && levelMaster != null && levelMaster.isPvp) {
            var powerup = PowerupDataHolder.Default.Get(type);
            var obj = Instantiate(powerup.effect, player.transform);
            Destroy(obj.gameObject, obj.main.duration + 2f);
        }
    }
    public bool InputShoot(ProjectileDataHolder.ProjectileSlot currentProjectile) {
        if (CanInput && (inScope || levelMaster.isAA) && hasInput && UIManager.Default.Input.Has && !player.Weapon.InReload) {

            if (currentProjectile.isHoming) {
                RocketShoot();
                return true;
            } else {




                Transform origin = playerCamera.Virtual.transform;

                var hit = player.Weapon.GetHit();

                var projectileDamageScale = 1.0f;

                if (currentProjectile != null) {

                    projectileDamageScale = currentProjectile.projectile.DamageScale;

                    player.Weapon.currentProjectile = currentProjectile;
                } else {
                    projectileDamageScale = 1.0f;
                    player.Weapon.currentProjectile = null;
                }


                if (hit.type != HitType.none) {
                    if (KillCameraCheck() && hit.type == HitType.destructible &&
                        player.Weapon.Damage * hit.destructible.DamageScale * projectileDamageScale >= hit.destructible.Health) {
                        hit.destructible.LastHit = true;
                        player.Weapon.ShootSimulate();
                        killCamera.Execute(player.Weapon.MuzzlePoint.position, hit.point, () => { player.Weapon.HandleResult(hit); CanInput = true; });
                        InputZoomOut();
                        CanInput = false;

                    } else {
                        ShootProcess(hit);
                    }
                    if (!InAlarm) {
                        InAlarm = true;
                        for (int i = 0; i < affectTargets.Length; i++) {
                            if (levelType != LevelType.Defender)
                                affectTargets[i].SetTarget(player);
                            else
                                affectTargets[i].SetTarget(building);
                        }
                        if (alwaysDamage && !playerDamage.IsActive)
                            playerDamage.Execute();

                    } else {
                        if (!alwaysDamage)
                            playerDamage.Stop();
                    }
                    return true;
                }
                hit.type = HitType.solid;
                ShootProcess(hit);
                return true;
            }
        }
        return false;
    }
    private void ShootProcess(HitStruct hit) {
        if (player.Weapon.ShootSimulate()) {
            player.Weapon.HandleResult(hit);

            if (levelMaster.isAA) {
                //player.Weapon.PlayEffect();
                if (InAlarm && !alwaysDamage)
                    playerDamage.Stop();
                if (!killCamera.IsActive && player.Weapon.Clip <= 0 && player.Weapon.Clip != -1) {
                    player.Weapon.Reload();
                }
            } else {
                playerCamera.Animation.Recoil();
                playerCannonView.PlayEffect();
                canInput = false;
            }
        }
    }
    protected override bool HandleAppear() {
        if (base.HandleAppear()) {
            if (InAlarm) {
                for (int i = 0; i < affectTargets.Length; i++) 
                {
                    if(levelType != LevelType.Defender)
                        affectTargets[i].SetTarget(player);
                    else
                        affectTargets[i].SetTarget(building);
                }
                    
                if (alwaysDamage)
                    playerDamage.Execute();
                OnAlarm?.Invoke();
            }
            playerDamage.TimeScale = damageTimeScale;

            return true;
        } else
            return false;
    }
    public override bool Hide() {
        if (base.Hide()) {
            PowerupDataHolder.Default.OnChange -= ApplyBoost;
            PowerupDataHolder.Default.OnAdd -= OnPowerupAdd;
            player.Weapon.ReloadDirect();
            return true;
        } else
            return false;
    }
    protected override bool HandleHide() {
        if (base.HandleHide()) {
            playerDamage.TimeScale = 1f;
            return true;
        } else
            return false;
    }
    public void InputZoomIn() {
        if (!inScope && !player.Weapon.InReload && state == ControllerState.inProcess && CanInput) {
            playerCamera.Zoom.ZoomMin();
            player.Model.SetVisibility(false);
            inScope = true;

            if (InAlarm && !alwaysDamage)
                playerDamage.Execute();

            playerCannonView.SetVisibility(true);
            OnScopeChange?.Invoke(inScope);

        }
    }
    public void InputZoomOut() {
        if (inScope) {
            playerCamera.Zoom.ZoomDefault();

            player.Model.SetVisibility(true);
            inScope = false;
            canInput = true;
            playerCamera.Rotation.IsActive = true;
            if (InAlarm && !alwaysDamage)
                playerDamage.Stop();
            if (!killCamera.IsActive && player.Weapon.Clip <= 0 && player.Weapon.Clip != -1) {
                player.Weapon.Reload();
            }
            playerCannonView.SetVisibility(false);
            OnScopeChange?.Invoke(inScope);
        }
    }
    public virtual void Pause() {
        enabled = false;
        for (int i = 0; i < affectTargets.Length; i++) 
            {
            affectTargets[i].Character.LastHit = true;
            affectTargets[i].enabled = false;
            affectTargets[i].PathFollower.Pause();
        }
        if (hasLevel) {
            levelMaster.PlayerDamage.Pause();
        }
    }
    public virtual void Resume() {
        enabled = true;
        for (int i = 0; i < affectTargets.Length; i++) {
            affectTargets[i].Character.LastHit = false;
            affectTargets[i].enabled = true;
            affectTargets[i].PathFollower.Resume();
        }
        if (hasLevel) {
            levelMaster.PlayerDamage.Resume();
        }
    }
}
