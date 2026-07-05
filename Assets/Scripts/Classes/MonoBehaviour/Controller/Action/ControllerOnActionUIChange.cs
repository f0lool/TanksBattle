using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerOnActionUIChange : ControllerOnAction
{
    [SerializeField] private UIState toState;

    protected override void Execute()
    {
        UIManager.Default.CurrentState = toState;
    }
}
