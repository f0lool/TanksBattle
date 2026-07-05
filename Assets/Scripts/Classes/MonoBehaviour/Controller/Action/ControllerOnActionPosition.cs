using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ControllerOnActionPosition : ControllerOnAction
{
    [SerializeField] private Transform origin;
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;
#if UNITY_EDITOR
    [SerializeField] private bool debugUpdate;
#endif
    protected override void Execute()
    {
        origin.position = target.position + offset;
    }
#if UNITY_EDITOR
    private void Update()
    {
        if (debugUpdate)
        {
            Execute();
        }
    }
#endif
}
