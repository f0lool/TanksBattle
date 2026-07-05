using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LevelMasterOnAction : MonoBehaviour
{
    [SerializeField] private LevelMaster levelMaster;
    [SerializeField] private LevelState action;

    private void Awake()
    {
        levelMaster.OnChangeState += OnChangeState;

    }

    private void OnChangeState(LevelState state)
    {
        if (action == state)
            Action();
    }
    protected abstract void Action();
}
