using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class ControllerCutsceneHolder : MonoBehaviour
{
    [SerializeField] private float time;
    [SerializeField] private ControllerCutsceneEvent[] events;
    private int currentEvent = 0;

    private void Start()
    {
        for (int i = 0; i < events.Length; i++)
            events[i].Check(0f);
    }
    public bool Evaluate(float time)
    {
        if (currentEvent < events.Length && events[currentEvent].Check(time))
        {
            currentEvent++;
            Evaluate(time);
        }
        return time >= this.time;
    }
#if UNITY_EDITOR
    [ContextMenu("Find All Events")]
    public void FindAllControllers()
    {
        events = GetComponentsInChildren<ControllerCutsceneEvent>();
        EditorUtility.SetDirty(this);
    }
#endif
}