using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelMasterOnActionUIChange : LevelMasterOnAction
{
    [SerializeField] private UIState toState;
    protected override void Action()
    {
        
        UIManager.Default.CurrentState = toState;
    }
}

