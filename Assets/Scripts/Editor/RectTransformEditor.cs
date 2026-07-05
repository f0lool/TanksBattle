using UnityEngine;
using UnityEditor;
using System.Reflection;
using System;

[CustomEditor(typeof(RectTransform), true)]
public class RectTransformEditor : Editor
{
    private Editor editorInstance;
    GUIContent buttonGUIContent, button2GUIContent;

    private void OnEnable()
    {
        Assembly ass = Assembly.GetAssembly(typeof(Editor));
        Type rtEditor = ass.GetType("UnityEditor.RectTransformEditor");
        editorInstance = CreateEditor(target, rtEditor);
        buttonGUIContent = EditorGUIUtility.IconContent("d_Grid.MoveTool@2x");
        button2GUIContent = EditorGUIUtility.IconContent("d_Grid.BoxTool@2x");
    }
    
    void OnDisable()
    {
        DestroyImmediate(editorInstance);
    }

    public override void OnInspectorGUI()
    {
        editorInstance.OnInspectorGUI();

        Rect rect = GUILayoutUtility.GetLastRect();
        rect.y -= 82;
        rect.x += 55;
        rect.width = 30;
        rect.height = 30;

        if (GUI.Button(rect, buttonGUIContent))
        {
            foreach (var target in targets)
            {
                RectTransform rectTransform = target as RectTransform;
                if (rectTransform != null)
                {
                    Undo.RecordObject(rectTransform, $"Moved Anchors to the edges of the RectTransform({rectTransform.name}) size");
                    AdjustAnchorsToEdges(rectTransform);
                    EditorUtility.SetDirty(rectTransform);
                }
            }
        }
        rect.x += 35;
        if (GUI.Button(rect, button2GUIContent))
        {
            foreach (var target in targets)
            {
                RectTransform rectTransform = target as RectTransform;
                if (rectTransform != null)
                {
                    Undo.RecordObject(rectTransform, $"Moved Anchors to the center of the RectTransform({rectTransform.name}) size");
                    AdjustAnchorsToCenter(rectTransform);
                    EditorUtility.SetDirty(rectTransform);
                }
            }
        }
    }

    private void OnSceneGUI()
    {
        MethodInfo onSceneGUI_Method = editorInstance.GetType().GetMethod("OnSceneGUI", BindingFlags.NonPublic | BindingFlags.Instance);
        onSceneGUI_Method.Invoke(editorInstance, null);
    }

    private void AdjustAnchorsToEdges(RectTransform rectTransform)
    {
        RectTransform parent = rectTransform.parent.GetComponent<RectTransform>();
        if (parent == null)
        {
            Debug.LogWarning($"Parent of {rectTransform.name} is not a RectTransform. Skipping anchor adjustment.");
            return;
        }

        Vector2 parentPivotOffset = new Vector2(parent.pivot.x * parent.rect.width, parent.pivot.y * parent.rect.height);
        Rect oldRect = rectTransform.rect;
        Vector2 oldLocalPosition = rectTransform.localPosition;

        Vector2 minEdge = oldLocalPosition - rectTransform.pivot * oldRect.size;
        Vector2 maxEdge = oldLocalPosition + (Vector2.one - rectTransform.pivot) * oldRect.size;

        rectTransform.anchorMin = new Vector2((minEdge.x + parentPivotOffset.x) / parent.rect.width, (minEdge.y + parentPivotOffset.y) / parent.rect.height);
        rectTransform.anchorMax = new Vector2((maxEdge.x + parentPivotOffset.x) / parent.rect.width, (maxEdge.y + parentPivotOffset.y) / parent.rect.height);

        rectTransform.localPosition = oldLocalPosition;
        rectTransform.sizeDelta = Vector2.zero;
    }
    private void AdjustAnchorsToCenter(RectTransform rectTransform)
    {
        RectTransform parent = rectTransform.parent.GetComponent<RectTransform>();
        if (parent == null)
        {
            Debug.LogWarning($"Parent of {rectTransform.name} is not a RectTransform. Skipping anchor adjustment.");
            return;
        }

        Vector2 parentPivotOffset = new Vector2(parent.pivot.x * parent.rect.width, parent.pivot.y * parent.rect.height);
        Rect oldRect = rectTransform.rect;
        Vector2 oldLocalPosition = rectTransform.localPosition;

        Vector2 minEdge = oldLocalPosition - rectTransform.pivot;
        Vector2 maxEdge = oldLocalPosition + (Vector2.one - rectTransform.pivot);

        rectTransform.anchorMin = new Vector2((minEdge.x + parentPivotOffset.x) / parent.rect.width, (minEdge.y + parentPivotOffset.y) / parent.rect.height);
        rectTransform.anchorMax = new Vector2((maxEdge.x + parentPivotOffset.x) / parent.rect.width, (maxEdge.y + parentPivotOffset.y) / parent.rect.height);

        rectTransform.localPosition = oldLocalPosition;
        rectTransform.sizeDelta = oldRect.size - Vector2.one;

    }
}