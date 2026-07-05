using UnityEngine;
using UnityEditor;

//[System.Serializable]
public class CopyTankWindow : EditorWindow
{
   [SerializeField] private GameObject[] from = new GameObject[0],to = new GameObject[0];
    private SerializedObject serializedObject;
    private SerializedProperty fromP;
    private SerializedProperty toP;
    [MenuItem("Tools/Copy Tank")]
    public static void CustomEditorWindow()
    {
        GetWindow<CopyTankWindow>("Copy Window");

    }
    private void OnEnable()
    {
        serializedObject = new SerializedObject(this);
        fromP = serializedObject.FindProperty("from");
        toP = serializedObject.FindProperty("to");
    }
    private void OnGUI()
    {
        EditorGUILayout.PropertyField(fromP, new GUIContent("From"), true);
        EditorGUILayout.PropertyField(toP, new GUIContent("To"), true);
        serializedObject.ApplyModifiedProperties();        
        EditorGUILayout.Space();
        if (GUILayout.Button("Copy"))
        {
            Copy(from, to);
        }
    }
    private void Copy(GameObject[] from, GameObject[] to)
    {
        for (int i = 0; i < to.Length; i++)
        {
            for (int j = 0; j < from.Length; j++)
            {
                if (string.Equals(from[j].name, to[i].name))
                {
                    Transform ft = from[j].transform;
                    Transform tt = to[i].transform;
                    Transform fct = ft.GetChild(0);
                    Transform tct = tt.GetChild(0);
                    MeshFilter fmf = fct.GetComponent<MeshFilter>();
                    MeshFilter tmf = tct.GetComponent<MeshFilter>();
                    MeshRenderer fmr = fct.GetComponent<MeshRenderer>();
                    MeshRenderer tmr = tct.GetComponent<MeshRenderer>();

                    
                    tt.localPosition = ft.localPosition;
                    tt.localRotation = ft.localRotation;
                    tt.localScale = ft.localScale;

                    tct.localPosition = fct.localPosition;
                    tct.localRotation = fct.localRotation;
                    tct.localScale = fct.localScale;

                    tmf.sharedMesh = fmf.sharedMesh;

                    tmr.sharedMaterials = fmr.sharedMaterials;


                    EditorUtility.SetDirty(tt);
                    EditorUtility.SetDirty(tct);
                    EditorUtility.SetDirty(tmf);
                    EditorUtility.SetDirty(tmr);
                    break;
                }
            }
        }
    }
}