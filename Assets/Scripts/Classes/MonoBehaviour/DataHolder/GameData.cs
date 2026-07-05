using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptables/GameData")]
public class GameData : DataHolder
{
    #region Singleton

    private static GameData _default;
    public static GameData Default => _default;

    #endregion

    [Header("GamePlay")]
    public long startMoney = 0;
    //public ulong moneyForLevel = 100UL;
    public long moneyForEnemy = 25;
    public float scopeReturnDelay = 1f;
    public float killCameraDuration = 3f;
    public float baseTimeToDamagePlayer = 4f;
    public bool moveAfterDisableMovement = false;
    public int levelsForBoss = 12;
    public int uiBoostCount = 3;
    public int gameShowPvpAfterLevel = 10;
    public float uiScreenWidthPercentToDrag = 0.9f;

    //public float ragdollDisableTime = 3f;
    [Header("Physics")]
    public int maxBounceCount = 3;
    public float gravityScale = 1f;
    [Header("Input")]
    public float inputScale = 1f;
    public float inputRotationScale = 360f;
    public float inputScopeRotationScale = 180f;
    public bool doubleClickScopeControl;
	public float minInputDeltaToDrag = 0.1f;
    public float inputDistToContinue = 200f;
    [Header("Other")]
    public int characterCountToChangeTargetUI = 5;
    public bool enableTutorial = true;
    public bool enableCursor = false;
    public float cursorAnimDurationScale = 1f;
    public bool enableLazyCursor = false;
    public bool lazyCursorUseLerp = true;
    public float lazyCursorSpeed = 5f;
    public float rocketReloadTime = 15f;
    [Header("UI")]
    public OpponentsData opponents;
    public Color UIColor;
    public Color UITitleColor;
  

    public override void Init()
    {
        _default = this;
    }
}
