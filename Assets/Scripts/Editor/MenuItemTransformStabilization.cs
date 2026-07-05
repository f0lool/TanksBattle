
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CharacterModel;

public class MenuItemTransformStabilization : MonoBehaviour
{
    [MenuItem("Tools/Transform Stabilization")]
    public static void TransformStabilization()
    {
        var refs = Selection.objects;
        for (int i = 0; i < refs.Length; i++)
        {
            Transform t = (refs[i] as GameObject).GetComponent<Transform>();
            MeshRenderer m = (refs[i] as GameObject).GetComponent<MeshRenderer>();
            GameObject go = new GameObject(t.name);
            if (m != null)
                go.transform.position = m.bounds.center;
            else
                go.transform.position = t.transform.position;
            go.transform.SetParent(t.parent, false);
            t.SetParent(go.transform, true);
        }
    }
}
