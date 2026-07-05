using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Flags]
public enum LevelState {
    start = 0,
    process = 1,
    win = 2,
    fail = 4,
}
public class LevelMaster : MonoBehaviour {

    private LevelState state;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Character customPlayer;
    private Character player;
    [SerializeField] private PlayerDamage playerDamage;
    [SerializeField] private KillCamera killCamera;
    [SerializeField] private CharacterHolder characterHolder;
    [SerializeField] private ControllerStateMachine controllers;
    [SerializeField] private ControllerAbility ability;
    public bool isDefender = false, isPvp = false, isAA = false;
    public float timer;
    private float nextTime;
    public ControllerStateMachine Controllers => controllers;
    public Character Player => player;
    public PlayerDamage PlayerDamage => playerDamage;
    public CharacterHolder CharacterHolder => characterHolder;
    public KillCamera KillCamera => killCamera;
    public float RemainTime => nextTime - Time.time;

    public event Action<Character> OnPlayerChange;
    public event Action<Character> OnPlayerUpgrade;
    public event Action<LevelState> OnChangeState;
    public event Action<float> OnFinish;
    public LevelState State => state;

    public ControllerAbility Ability { get => ability;}

    public void Init() {
        if (customPlayer == null) {
            ChangePlayer(CharacterDataHolder.Default.SpawnSelected());
            CharacterDataHolder.Default.OnSelectChange += OnCharacterDataChange;
            CharacterDataHolder.Default.OnSelectedUpgrade += OnCharacterDataUpgrade;
        } else {
            ChangePlayer(Instantiate(customPlayer));
        }
        if (ability != null)
            ability.Init(this);
        controllers.Init(this);
        controllers.OnFinish += GameFinish;
        characterHolder.Init(isPvp);
    }
#if UNITY_EDITOR
    private void OnValidate() {
        if (ability == null) {
            ability = GetComponentInChildren<ControllerAbility>();
            if (ability != null) {
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
    }
#endif
    private void OnCharacterDataChange(CharacterDataHolder.CharacterSlot slot) {
        ChangePlayer(slot.Spawn());
    }
    private void OnCharacterDataUpgrade(CharacterDataHolder.CharacterSlot slot) {
        slot.AppendUpgrade(player);
        OnPlayerUpgrade?.Invoke(player);
    }
    public void ChangePlayer(Character player) {
        var tmp = this.player;

        this.player = player;
        playerDamage.SetCharacter(this.player);

        this.player.transform.position = playerSpawnPoint.position;
        this.player.transform.rotation = playerSpawnPoint.rotation;

        //this.player.Movement.SetTargetPosition(playerSpawnPoint.position);
        //this.player.Movement.Position = playerSpawnPoint.position;
        //this.player.Movement.Rotation = playerSpawnPoint.rotation;
        //this.player.Movement.HasMovement = true;

        this.player.transform.SetParent(transform, false);
        OnPlayerChange?.Invoke(this.player);
        if (tmp != null) {
            Destroy(tmp.gameObject);
        }
    }
    private void OnDestroy() {
        controllers.OnFinish -= GameFinish;
        CharacterDataHolder.Default.OnSelectChange -= OnCharacterDataChange;
        CharacterDataHolder.Default.OnSelectedUpgrade -= OnCharacterDataUpgrade;
        PowerupDataHolder.Default.ClearPowerups();
    }
    public void GameStart() {
        this.player.transform.position = playerSpawnPoint.position;
        this.player.transform.rotation = playerSpawnPoint.rotation;
        OnChangeState?.Invoke(LevelState.process);
        if(isDefender)
            StartCoroutine(Wait());
        else
            controllers.Execute();
        if (isPvp) {
            nextTime = Time.time + timer;
        }
        state = LevelState.process;
        enabled = true;

    }

    public IEnumerator Wait() {
        yield return new WaitForSeconds(3);

        controllers.Execute();

    }
    public void ForceWin() {
        GameFinish(1);
    }

    public void ForceFail() {
        GameFinish(-1);
    }
    public void GameFinish(float progress) {

        state = progress >= 1 ? LevelState.win : LevelState.fail;
        OnFinish?.Invoke(progress);
        OnChangeState?.Invoke(state);
        if (state == LevelState.win) {
            GameData.Default.opponents.ClearSave();
            if (isPvp) {
                PVPDataHolder.Default.IncreaseStep();
            }
        } else
            GameData.Default.opponents.Generate(5);
        PowerupDataHolder.Default.ClearPowerups();
    }
    public void UpdatePVPData() {
        if(isPvp)
        characterHolder.UpdatePVPData();
    }
    private void LateUpdate() {
        if(state == LevelState.start && player != null) {
            this.player.transform.position = playerSpawnPoint.position;
            this.player.transform.rotation = playerSpawnPoint.rotation;
        }
        if (isPvp && state == LevelState.process && controllers.enabled) {
            if (Time.time > nextTime) {
                GameFinish(-1);
            }
        }
    }
    private void OnDrawGizmos() {
        if (playerSpawnPoint != null) {
            Gizmos.color = Color.magenta;
            var m = Gizmos.matrix;
            Gizmos.matrix = playerSpawnPoint.localToWorldMatrix;
            Gizmos.DrawSphere(Vector3.up * 0.5f + Vector3.forward, 0.5f);
            Gizmos.DrawCube(Vector3.up * 0.5f, Vector3.one);
            Gizmos.matrix = m;
        }
    }


}
