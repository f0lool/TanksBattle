using System.IO;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using System.Collections.Generic;


[CustomEditor(typeof(LevelManager))]
public class LevelManagerEditor : Editor {
    private LevelManager levelManager;
    private SerializedProperty editorMode;
    private SerializedProperty stageProperty;
    private SerializedProperty currentLevelIndexProperty;
    private int stageCount;
    private ReorderableList[] levelLists = new ReorderableList[0];
    private SerializedObject[] objects = new SerializedObject[0];
    private void Awake() {
        levelManager = target as LevelManager;
    }

    private void OnEnable() {
        editorMode = serializedObject.FindProperty("editorMode");
        stageProperty = serializedObject.FindProperty("stages");
        currentLevelIndexProperty = serializedObject.FindProperty("currentLevelIndex");
        UpdateLists(stageProperty);
    }
    private void UpdateLists(SerializedProperty stageProperty) {
        {
            stageCount = stageProperty.arraySize;
            levelLists = new ReorderableList[stageCount];
            objects = new SerializedObject[stageCount];
            for (int i = 0; i < stageCount; i++) {
                var element = stageProperty.GetArrayElementAtIndex(i);

                if (element.objectReferenceValue != null) {

                    CreateLevelList(CreateEditor(element.objectReferenceValue).serializedObject, i);
                } else {
                    levelLists[i] = null;
                    objects[i] = null;
                }
            }
        }
    }
    private void CreateLevelList(SerializedObject serializedObject, int stage) {
        //var levelIndex = serializedObject.FindProperty("currentLevelIndex");
        var levelsProperty = serializedObject.FindProperty("levels");
        objects[stage] = serializedObject;
        levelLists[stage] = new ReorderableList(serializedObject, levelsProperty, true, true, true, true);
        levelLists[stage].drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) => {
            var element = levelLists[stage].serializedProperty.GetArrayElementAtIndex(index);


            EditorGUI.IntField(new Rect(rect.x, rect.y, 30, EditorGUIUtility.singleLineHeight), index + 1);

            if (GUI.Button(new Rect(rect.x + 36, rect.y, 50, EditorGUIUtility.singleLineHeight), new GUIContent("Select"))) {
                currentLevelIndexProperty.GetArrayElementAtIndex(stage).intValue = index;
                serializedObject.ApplyModifiedProperties();
                levelManager.SelectLevel(stage, index);
            }

            //var resourcePath = element.FindPropertyRelative("resourcePath");
            //Object resource = Resources.Load(resourcePath.stringValue);

            //Object obj = EditorGUI.ObjectField(
            //    new Rect(rect.x + 90, rect.y, 200, EditorGUIUtility.singleLineHeight),
            //    resource, typeof(Object), false);

            //string path = AssetDatabase.GetAssetPath(obj);
            //if (!string.IsNullOrEmpty(path)) {
            //    string extension = Path.GetExtension(path);
            //    path = path.Replace("Assets/Resources/", string.Empty);
            //    path = path.Replace(extension, string.Empty);
            //}
            //resourcePath.stringValue = path;

            EditorGUI.PropertyField(new Rect(rect.x + 90, rect.y, 200, EditorGUIUtility.singleLineHeight), element, new GUIContent(string.Empty));

            if (GUI.Button(new Rect(rect.x + 300, rect.y, 50, EditorGUIUtility.singleLineHeight), new GUIContent("Clear"))) {
                levelManager.GetStage(stage).ClearAtIndex(index);
            }

            if (GUI.Button(new Rect(rect.x + 347, rect.y, 50, EditorGUIUtility.singleLineHeight), new GUIContent("Delete"))) {
                levelManager.GetStage(stage).RemoveAtIndex(index);
            }
        };

        levelLists[stage].drawHeaderCallback = (Rect rect) => {
            EditorGUI.LabelField(rect, serializedObject.targetObject.name);
        };
    }
    public override void OnInspectorGUI() {
        //base.OnInspectorGUI();
        serializedObject.Update();
        EditorGUI.BeginChangeCheck();
        editorMode.boolValue = GUILayout.Toggle(editorMode.boolValue, new GUIContent("Editor Mode"), GUILayout.Width(100), GUILayout.Height(20));

        EditorGUILayout.PropertyField(stageProperty);

        if (EditorGUI.EndChangeCheck()) {
            UpdateLists(stageProperty);
        }




        for (int i = 0; i < levelLists.Length; i++) {

            if (levelLists[i] != null) {
                objects[i].Update();
                levelLists[i].DoLayoutList();
                EditorGUILayout.Space();
                objects[i].ApplyModifiedProperties();
            }
        }
        serializedObject.ApplyModifiedProperties();

        //原代码没有任何效果...

        if (GUILayout.Button("Clear Player Prefs", GUILayout.Width(200), GUILayout.Height(20)))
            // PlayerPrefs.DeleteAll();
            Debug.Log("Player Prefs Cleared,But PlayerPrefs is Deprecated,You need to clear LocalStorage Manually");
        if (GUILayout.Button("Add 1 Money", GUILayout.Width(200), GUILayout.Height(20))) {
            // PlayerPrefs.SetString("PREFS_Money", (ulong.Parse(PlayerPrefs.GetString("PREFS_Money", "0")) + 1UL).ToString());
            // SC.sc.localStorage.SetObject("PREFS_Money", SC.sc.localStorage.GetObject<long>("PREFS_Money", 0, true) + 1, true);
            MoneyService.Default.AddMoney(1);
        }
        if (GUILayout.Button("Add 500 Money", GUILayout.Width(200), GUILayout.Height(20))) {
            // PlayerPrefs.SetString("PREFS_Money", (ulong.Parse(PlayerPrefs.GetString("PREFS_Money", "0")) + 500UL).ToString());
            // SC.sc.localStorage.SetObject("PREFS_Money", SC.sc.localStorage.GetObject<long>("PREFS_Money", 0, true) + 500, true);
            MoneyService.Default.AddMoney(500);
        }
        GUILayout.Space(EditorGUIUtility.singleLineHeight / 2);
        EditorGUILayout.HelpBox("Before creating a build, you need to clear the levels to disable dual boot", MessageType.Info);
        GUILayout.Space(EditorGUIUtility.singleLineHeight / 2);
        if (GUILayout.Button("Clear Levels", GUILayout.Width(200), GUILayout.Height(20))) {
            levelManager.Clear();
            EditorUtility.SetDirty(levelManager);
        }
    }
}