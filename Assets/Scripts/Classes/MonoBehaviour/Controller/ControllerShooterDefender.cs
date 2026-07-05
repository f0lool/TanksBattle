using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class ControllerShooterDefender : ControllerCamera {
    private bool hasLevel;
    private LevelMaster levelMaster;
    [SerializeField] private float inputScopeScale = 1.0f;
    [SerializeField] private float timeToCast = 0.1f;
    private float nextCast;
    private CharacterHolder characterHolder;
    [SerializeField] private bool canKillCamera = true;
    [SerializeField] private float damageTimeScale = 1f;
    [SerializeField] private bool inAlarm;
    [SerializeField] private bool alwaysDamage;
    [SerializeField] private Character building;
    private Character player;
    private PlayerDamage playerDamage;
    private PlayerCamera playerCamera;
    private KillCamera killCamera;
    private PlayerCannonView playerCannonView;
    private bool inScope;
    [SerializeField] private CharacterAI[] affectTargets;


    public bool InScope => inScope;
    public bool AlwaysDamage => alwaysDamage;
    public bool InReload => player.Weapon.InReload;
    public bool CanZoom => !player.Weapon.InReload;
    public System.Action<bool> OnScopeChange;
    public System.Action OnAlarm;
    public System.Action<bool> OnReload;
    private void Awake() {
        playerCamera = cam as PlayerCamera;
    }

    public override float Progress {
        get {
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
    public virtual bool KillCameraCheck() {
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
    private void OnPlayerChange(Character character) {
        if (player != null)
            player.OnDeath -= OnPlayerDeath;
        player = character;
        player.OnDeath += OnPlayerDeath;
        player.OnHurt += OnPlayerHurt;
    }
    private void OnDestroy() {
        if (hasLevel) {
            levelMaster.OnPlayerChange -= OnPlayerChange;
            player.OnDeath -= OnPlayerDeath;
            player.OnHurt -= OnPlayerHurt;
        }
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
        if (inScope && hasInput && CanInput && Time.time >= nextCast) {
            Transform origin = playerCamera.Virtual.transform;
            player.Weapon.Cast(origin.position, origin.position + origin.forward * player.Weapon.Length);
            nextCast = Time.time + timeToCast;
        }
    }
    public override void InputDown(UIDrag inputUI) {
        base.InputDown(inputUI);
        if (hasInput) {
            if (inScope)
                inputDeltaUI = inputDeltaUI * GameData.Default.inputScopeRotationScale * inputScopeScale;
            else
                inputDeltaUI = inputDeltaUI * GameData.Default.inputRotationScale;
        }
    }
    public bool InputShoot() {
        if (CanInput && inScope && hasInput && UIManager.Default.Input.Has && !player.Weapon.InReload) {
            Transform origin = playerCamera.Virtual.transform;

            var hit = player.Weapon.GetHit();
            if (hit.type != HitType.none) {
                if (KillCameraCheck() && hit.type == HitType.destructible &&
                    player.Weapon.Damage * hit.destructible.DamageScale >= hit.destructible.Health) {
                    hit.destructible.LastHit = true;
                    player.Weapon.ShootSimulate();
                    killCamera.Execute(player.Weapon.MuzzlePoint.position, hit.point, () => { player.Weapon.HandleResult(hit); CanInput = true; });
                    InputZoomOut();
                    CanInput = false;

                } else {
                    player.Weapon.ShootSimulate();
                    player.Weapon.HandleResult(hit);
                    playerCamera.Animation.Recoil();
                    playerCannonView.PlayEffect();
                    canInput = false;

                }
                if (!inAlarm) {
                    inAlarm = true;
                    for (int i = 0; i < affectTargets.Length; i++)
                        affectTargets[i].SetTarget(building);
                    if (alwaysDamage && !playerDamage.IsActive)
                        playerDamage.Execute();
                    OnAlarm?.Invoke();
                } else {
                    if (!alwaysDamage)
                        playerDamage.Stop();
                }
                return true;
            }
            hit.type = HitType.solid;
            player.Weapon.ShootSimulate();
            player.Weapon.HandleResult(hit);
            playerCamera.Animation.Recoil();
            playerCannonView.PlayEffect();
            canInput = false;
            return true;
        }
        return false;
    }
    protected override bool HandleAppear() {
        if (base.HandleAppear()) {
            if (inAlarm) {
                for (int i = 0; i < affectTargets.Length; i++)
                    affectTargets[i].SetTarget(building);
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

            if (inAlarm && !alwaysDamage)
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
            if (inAlarm && !alwaysDamage)
                playerDamage.Stop();
            if (!killCamera.IsActive && player.Weapon.Clip <= 0) {
                player.Weapon.Reload();
            }
            playerCannonView.SetVisibility(false);
            OnScopeChange?.Invoke(inScope);
        }
    }
}
