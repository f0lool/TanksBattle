using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.AddressableAssets;

using System.Net;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class LevelManager : Singleton<LevelManager> {
    [SerializeField] private bool editorMode = false;
    [SerializeField] private List<LevelListScriptableObject> stages = new List<LevelListScriptableObject>();
    [SerializeField] private int[] currentLevelIndex;
    private bool hasLevel;
    private AssetReference currentReference;
    public Action<LevelMaster> OnLevelStarted;
    public Action<LevelMaster> OnLevelLoaded;
    public Action<bool, LevelMaster> OnLevelPreLoad;


    private void OnValidate() {
        var tmp = currentLevelIndex;
        currentLevelIndex = new int[stages.Count];
        if (tmp != null) {
            for (int i = 0; i < tmp.Length && i < currentLevelIndex.Length; i++) {
                currentLevelIndex[i] = tmp[i];
            }
        }
#if UNITY_EDITOR
        EditorUtility.SetDirty(gameObject);
#endif 
    }

    public int StageIndex {
        // get => (int)Mathf.Repeat(PlayerPrefs.GetInt($"PREFS_StageIndex", 0), stages.Count);
        // set => PlayerPrefs.SetInt($"PREFS_StageIndex", (int)Mathf.Repeat(value,stages.Count));
        get { return (int)Mathf.Repeat(SC.sc.localStorage.GetObject<int>($"PREFS_StageIndex", 0, true), stages.Count); }
        set { SC.sc.localStorage.SetObject($"PREFS_StageIndex", (int)Mathf.Repeat(value, stages.Count), true); }
    }


    public bool IsRestart { get; private set; }
    public LevelMaster CurrentLevel { get; private set; }
    public LevelListScriptableObject Stage => stages[StageIndex];
    public LevelListScriptableObject GetStage(int index) => stages[index];



    public void Start() {
#if !UNITY_EDITOR
        editorMode = false;
#endif
        if (!editorMode) {
            for (int i = 0; i < stages.Count; i++)
                stages[i].GetLast();
            SpawnLevel(Stage.GetLast());
        } else {
            for (int i = 0; i < stages.Count && i < currentLevelIndex.Length; i++)
                stages[i].CurrentLevelCount = currentLevelIndex[i];
            CurrentLevel = GetComponentInChildren<LevelMaster>();
            CurrentLevel.Init();
            OnLevelLoaded?.Invoke(CurrentLevel);
            hasLevel = true;
        }
    }
    public void StartLevel() {
        SendStart();
        OnLevelStarted?.Invoke(CurrentLevel);
        CurrentLevel.GameStart();
    }
    public void RestartLevel() {
        SendRestart();
        IsRestart = true;
        SpawnLevel(Stage.Current);
    }
    public void NextLevel() {
        SendComplete();
        IsRestart = false;
        SpawnLevel(Stage.Next);
    }
    public void ChangeStage() {
        IsRestart = false;
        StageIndex++;
        SpawnLevel(Stage.Current);
    }
    public void NextStage() {
        SendComplete();
        IsRestart = false;
        Stage.CurrentLevelCount++;
        StageIndex++;
        SpawnLevel(Stage.Next);
       // Stage.CurrentLevelCount--;
    }
    public void PrevLevel() {
        SendComplete();
        IsRestart = false;
        SpawnLevel(Stage.Prev);
    }
    public void SelectLevel(int stage, int level) {
        IsRestart = false;
        if (!editorMode)
        StageIndex = stage;
        SpawnLevel(stages[stage][level]);
    }
    public void Clear() {
        for (int i = 0; i < transform.childCount; i++)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
    private void SpawnLevel(AssetReference levelPrefab) {
        OnLevelPreLoad?.Invoke(hasLevel, CurrentLevel);
        //if (currentReference != null)
            //currentReference.ReleaseInstance(CurrentLevel.gameObject);
                currentReference = levelPrefab;
        Clear();
#if UNITY_EDITOR		
        if (Application.isPlaying) {
#endif
            var op = levelPrefab.InstantiateAsync(transform, false);
            op.Completed += (o) => {
                CurrentLevel = op.Result.GetComponent<LevelMaster>();
                CurrentLevel.Init();
                hasLevel = true;
                OnLevelLoaded?.Invoke(CurrentLevel);
            };


#if UNITY_EDITOR			
        } else {
            var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
            var entry = settings.FindAssetEntry(levelPrefab.AssetGUID); // or use GUID if you have it
            if (entry != null) {
                CurrentLevel = (PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(entry.AssetPath), transform) as GameObject).GetComponent<LevelMaster>();
            }
        }
#endif		
    }
    #region Analitics Events
    public void SendStart() {
        int content = (Stage.CurrentLevelCount + 1);
        Debug.Log($"Start Stage {StageIndex} Level {content}");

        SC.sc.mobClick.Event("LevelStart", content, false);
        SC.sc.mobClick.Event("DedupLevelStart", content, true);
        SC.sc.sdk.OnPluginGameStart();
        // HoopslyIntegration.RaiseLevelStartEvent(content.ToString());
        //SupersonicWisdom.Api.NotifyLevelStarted(content, null);

    }
    public void SendRestart() {
        int content = (Stage.CurrentLevelCount + 1);
        Debug.Log($"Fail Stage {StageIndex} Level {content}");

        SC.sc.sdk.OnCommonOpportunity(SC.sc.app.events.EventType.Opportunity_Restart);
        // HoopslyIntegration.RaiseLevelFinishedEvent(content.ToString(),LevelFinishedResult.lose);
        //SupersonicWisdom.Api.NotifyLevelFailed(content, null);
    }
    public void SendComplete() {
        int content = (Stage.CurrentLevelCount + 1);
        Debug.Log($"Complete {StageIndex} Level {content}");

        // HoopslyIntegration.RaiseLevelFinishedEvent(content.ToString(),LevelFinishedResult.win);
        //SupersonicWisdom.Api.NotifyLevelCompleted(content, null);
    }
    #endregion
}