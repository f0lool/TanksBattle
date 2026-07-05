using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerAntiAir : ControllerCamera {
    [SerializeField] private float damageTimeScale = 1f;
    private bool hasLevel;
    protected LevelMaster levelMaster;
    protected CharacterHolder characterHolder;
    protected Character player;
    private PlayerDamage playerDamage;
    private PlayerCamera playerCamera;
    private CharacterAI[] targets;
    [SerializeField] private float autoAim = 0.975f;
    private bool hasTarget;
    private Character target;
    public bool HasTarget => hasTarget;
    public Character Target => target;
    private void Awake() {
        playerCamera = cam as PlayerCamera;
    }

    public override float Progress {
        get {
            if (player.IsAlive) {
                bool alive = false;
                for (int i = 0; i < characterHolder.Count; i++) {
                    if (characterHolder[i].IsAlive) {
                        alive = true;
                        break;
                    }

                }

                return alive ? 0f : 1f;
            } else
                return -1;
        }
    }

    public void Zoom(float percent) {
        playerCamera.Zoom.ZoomPercent(percent);
    }
    public override void Init(LevelMaster levelMaster) {
        hasLevel = true;
        this.levelMaster = levelMaster;
        OnPlayerSpawn(this.levelMaster.Player);
        characterHolder = levelMaster.CharacterHolder;
        playerDamage = levelMaster.PlayerDamage;
        targets = new CharacterAI[characterHolder.Count];
        for (int i = 0; i < targets.Length; i++) {
            targets[i] = characterHolder[i].GetComponent<CharacterAI>();
        }

        base.Init(levelMaster);

    }
    private void OnDestroy() {
        if (hasLevel) {
            levelMaster.OnPlayerChange -= OnPlayerSpawn;
            player.OnDeath -= OnPlayerDeath;
            player.OnHurt -= OnPlayerHurt;
        }
    }
    public override bool Appear() {
        if (base.Appear()) {
            return true;
        }
        return false;
    }
    protected override bool HandleAppear() {
        if (base.HandleAppear()) {
            playerDamage.Execute();

            for (int i = 0; i < targets.Length; i++) {
                targets[i].SetTarget(player);
            }
            playerDamage.TimeScale = damageTimeScale;
            player.transform.position = playerCamera.transform.position;
            player.transform.rotation = playerCamera.transform.rotation;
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
    protected override bool HandleProcess() {
        HandleCameraRotation();
        HandleCast();
        //player.Movement.Orientation.RotateToDirection(playerCamera.Rotation.Forward);

        return base.HandleProcess();
    }
    private void HandleCameraRotation() {
        if (hasInput && CanInput) {
            playerCamera.SetTarget(null);
            playerCamera.Rotation.Rotate(inputDeltaUI);
        }else if (hasTarget && target.IsAlive) {
            playerCamera.SetTarget(target.transform);
        }
    }
    private void Update() {
        if(hasLevel) {
            player.Movement.Position = Vector3.Lerp(player.transform.position, playerCamera.transform.position,20f * Time.fixedDeltaTime);
            player.Movement.Rotation = Quaternion.Slerp(player.transform.rotation, playerCamera.transform.rotation, 20f * Time.fixedDeltaTime);

        }
    }
    private void HandleCast() {
        Transform origin = playerCamera.Virtual.transform;
        var end = origin.position + origin.forward * player.Weapon.Length;
           if (!hasTarget) {
            for (int i = 0; i < levelMaster.CharacterHolder.Count; i++) {
                var c = levelMaster.CharacterHolder[i];
                if (c.IsAlive) {
                    var dot = Vector3.Dot(player.transform.forward, (c.transform.position - player.transform.position).normalized);
                    if (dot >= autoAim) {
                        hasTarget = !hasInput;
                        target = c;
                        end = c.transform.position;
                        break;
                    }
                }
            }
        }

        player.Weapon.Cast(origin.position, end);

    }
    public override void InputDown(UIDrag inputUI) {
        base.InputDown(inputUI);
        //if (hasInput) {
        //    inputDeltaUI = (inputPositionUI - startInputPositionUI).normalized*1.5f  * GameData.Default.inputScale * inputScale;
        //}
        if (hasInput) {

            inputDeltaUI = inputDeltaUI * GameData.Default.inputScopeRotationScale;
            hasTarget = false;
        }
    }
    public bool InputShoot() {

        Transform origin = playerCamera.Virtual.transform;
        var hit = player.Weapon.GetHit();
        player.Weapon.currentProjectile = ProjectileDataHolder.Default.defaultAA;
        //if (hit.type != HitType.none) {
        //    ShootProcess(hit);
        //    return true;
        //}
        //hit.type = HitType.solid;
        ShootProcess(hit);
        return true;
    }
    private void ShootProcess(HitStruct hit) {
        if (player.Weapon.ShootSimulate()) {
            player.Weapon.HandleResult(hit);

            playerCamera.Animation.Recoil();
            if (player.Weapon.Clip <= 0 && player.Weapon.Clip != -1) {
                player.Weapon.Reload();
            }
        }
    }
    private void OnPlayerSpawn(Character character) {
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
        playerCamera.Zoom.ZoomDefault();
        CanInput = false;
        playerCamera.Rotation.SetRotation(Vector3.zero);
        player.Weapon.StopReload();
    }
}