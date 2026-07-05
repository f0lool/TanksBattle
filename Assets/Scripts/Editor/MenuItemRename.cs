
using UnityEngine;
using UnityEditor;
public class MenuItemRename : EditorWindow
{
    private string rename = "";
    [MenuItem("Tools/Rename")]
    public static void CustomEditorWindow()
    {
        GetWindow<MenuItemRename>("Rename Window").maxSize = new Vector2(500f,100f);
    }
    private void OnGUI()
    {
        GUILayout.Label("Name", EditorStyles.boldLabel);
        rename = EditorGUILayout.TextField("Name", rename);
        EditorGUILayout.Space();
        if (GUILayout.Button("Rename"))
        {
            var refs = Selection.objects;
            for (int i = 0; i < refs.Length; i++)
                refs[i].name = rename + (i + 1).ToString();
        }
    }
}