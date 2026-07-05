using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class GameInfoTableGeneratrorEditor
{
    private const string LEVEL_PATH = "Assets/Resources/Levels/";
    private const string GAMEDATA_PATH = "Assets/Settings/GameData.asset";
    private const string TANKDATA_PATH = "Assets/Settings/CharacterData.asset";
    [MenuItem("Tools/Level Table Generator")]
    public static void GenerateLevelTable() {
        StringBuilder sb = new StringBuilder();
        var gd = AssetDatabase.LoadAssetAtPath(GAMEDATA_PATH, typeof(GameData)) as GameData;
        sb.Append("Level\tType\tReward for kill\tEnemies\tAllys\tTotal Reward\n");
       var guids = AssetDatabase.FindAssets("t:Prefab", new string[] { LEVEL_PATH });

        for (int i = 0; i < guids.Length; i++) {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guids[i]));
            if (go != null) {
               var level = go.GetComponent<LevelMaster>();
                if (level != null) {
                    sb.Append(level.name).Append('\t').
                        Append(level.isPvp ? "Pvp" : level.isAA ? "AA" : "Other").Append('\t').
                        Append(gd.moneyForEnemy).Append('\t').
                        Append(level.CharacterHolder.Count).Append('\t').
                        Append(level.CharacterHolder.Allys.Length).Append('\t').
                        Append(gd.moneyForEnemy * level.CharacterHolder.Count).Append('\n');
                }
            }

        }
        Debug.Log(sb.ToString());
    }
    [MenuItem("Tools/Tank Table Generator")]
    public static void GenerateTankTable() {
        var tank = AssetDatabase.LoadAssetAtPath(TANKDATA_PATH, typeof(CharacterDataHolder)) as CharacterDataHolder;  
        Debug.Log(tank.TableInfo());
    }
}
