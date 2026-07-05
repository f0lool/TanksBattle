using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(menuName = "Scriptables/Level List")]
public class LevelListScriptableObject : ScriptableObject {
    [SerializeField] private string specifier = "Base";
    private int currentLevelIndex;
    [SerializeField] private bool useRandom = true,allwaysRandom;
    [SerializeField] private int startRandomFrom = 0;
    [SerializeField] private List<AssetReference> levels = new List<AssetReference>();
    [SerializeField] public int[] bossIndices;
    private HashSet<int> rand = new HashSet<int>();
    public bool ignoreCount;
    public bool IsRestart { get; private set; }
    private int LastLevelIndex {
        // get => PlayerPrefs.GetInt($"PREFS_{specifier}LastIndex", 0);
        // set => PlayerPrefs.SetInt($"PREFS_{specifier}LastIndex", Mathf.Max(0,value));
        get => SC.sc.localStorage.GetObject<int>($"PREFS_{specifier}LastIndex", 0, true);
        set => SC.sc.localStorage.SetObject($"PREFS_{specifier}LastIndex", Mathf.Max(0, value), true);
    }
    public int Count => levels.Count;
    public int CurrentLevelIndex {
        get => currentLevelIndex;
        set => currentLevelIndex = value;
    }
    public int CurrentLevelCount {
        // get => PlayerPrefs.GetInt($"PREFS_{specifier}CurrentCount", 0);
        // set => PlayerPrefs.SetInt($"PREFS_{specifier}CurrentCount", Mathf.Max(0, value));
        get => SC.sc.localStorage.GetObject<int>($"PREFS_{specifier}CurrentCount", 0, true);
        set => SC.sc.localStorage.SetObject($"PREFS_{specifier}CurrentCount", Mathf.Max(0, value), true);
    }
    public AssetReference GetLast() {
        currentLevelIndex = LastLevelIndex;
        return levels[currentLevelIndex];
    }
    public AssetReference this[int index] {
        get {
            currentLevelIndex = CorrectIndex(index);
            if(Application.isPlaying)
            LastLevelIndex = currentLevelIndex;
            return levels[currentLevelIndex];
        }
    }
    public AssetReference Next {
        get {
            CurrentLevelCount++;
            return this[currentLevelIndex + 1];
        }
    }
    public AssetReference Prev {
        get {
            CurrentLevelCount--;
            return this[currentLevelIndex - 1];
        }
    }
    public AssetReference Current {
        get {
            return this[currentLevelIndex];
        }
    }
    //public LevelMaster Last
    //{
    //    get
    //    {
    //        return this[LastLevelIndex];
    //    }
    //}
    private int CorrectIndex(int index) {
        if (useRandom) {
            if (CurrentLevelCount >= levels.Count) {
                index = UnityEngine.Random.Range(startRandomFrom, levels.Count);
                if (index == currentLevelIndex) {
                    index++;
                    if (index >= levels.Count)
                        index = startRandomFrom;
                }

            } else if (index < 0)
                index = levels.Count - 1;
            return index;
        } if (allwaysRandom) {
            if (rand.Count < levels.Count) {

                var start = index = UnityEngine.Random.Range(startRandomFrom, levels.Count);

                do {
                    if (rand.Contains(index)) {
                        index++;
                        if (index >= levels.Count)
                            index = startRandomFrom;
                    } else
                        break;
                } while (index != start);

                rand.Add(index);

                return index;
            } else {
                rand.Clear();
                index = UnityEngine.Random.Range(startRandomFrom, levels.Count);
                if (index == currentLevelIndex) {
                    index++;
                    if (index >= levels.Count)
                        index = startRandomFrom;
                }
                rand.Add(index);
                return index;
            }
        } else
            return index > levels.Count - 1 || index <= 0 ? 0 : index;
    }

    public void ClearAtIndex(int levelIndex) {
        levels[levelIndex] = null;
    }
    public void RemoveAtIndex(int levelIndex) {
        levels.RemoveAt(levelIndex);
    }
    
}