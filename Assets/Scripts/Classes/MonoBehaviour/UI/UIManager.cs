using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;

using UnityEngine;

public enum UIState { Start, Process, Win,Fail,Shop, Tutorial, ProjectileShop,
    ProcessAA
}
public class UIManager : Singleton<UIManager>
{
    //public GameObject LayerMainSDK;


    [SerializeField] private UIState startState;
    private UIState state;
    [SerializeField] private UIPanel[] panels;
    private Dictionary<UIState, UIPanel> panelsMap = new Dictionary<UIState, UIPanel>(8);
    [Space]
    [SerializeField] private UITransition transition;
    [Space]
    [SerializeField] private UIDrag input;


    public UIState DefaultPanel => startState
;    public Action<UIState, UIState> OnStateChanged;
    public UITransition Transition => transition;
    public UIDrag Input => input;
    public UIPanel Current => panelsMap[state];
    public UIPanel this[UIState state]
    { 
        get
        {
            Debug.Log(state.ToString());
            return panelsMap[state];
        } 
    }
    public UIState CurrentState
    {
        get => state;
        set
        {
            var from = state;
            var to = value;
            OnStateChanged?.Invoke(from, to);
            if (state != value)
                panelsMap[from].Hide();
            panelsMap[to].Show();
            state = to;
        }
    }
    protected override void OnAwake() {
        base.OnAwake();
        state = startState;
        for (int i = 0; i < panels.Length; i++) {
            var panel = panels[i];
            panelsMap.Add(panel.State, panel);
        }
        
        // UIManager.Default.CurrentState = UIState.Start;
    }
    private void Start()
    {
        for (int i = 0; i < panels.Length; i++)
            panels[i].Hide(false);
        LevelManager.Default.OnLevelLoaded += Init;
        panelsMap[startState].Show(false);
    }

    private void Init(LevelMaster master) {
        LevelManager.Default.OnLevelLoaded -= Init;
        //Debug.Log(startState.ToString());
        panelsMap[startState].Show();
    }

    public void TransitNextLevel()
    {
        if (!transition.InTransition)
        {
            panelsMap[state].Hide();
            Action action = () =>
            {
                LevelManager.Default.NextLevel();
               
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }
    }
    public void TransitPrevLevel()
    {
        if (!transition.InTransition)
        {
            panelsMap[state].Hide();
            Action action = () =>
            {
                LevelManager.Default.PrevLevel();
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }
    }
    public void TransitChangeStage() {
        if (!transition.InTransition) {
            panelsMap[state].Hide();
            Action action = () => {
                LevelManager.Default.ChangeStage();
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }

    }
    public void TransitNextStage() {
        if (!transition.InTransition) {
            panelsMap[state].Hide();
            Action action = () => {
                LevelManager.Default.NextStage();
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }
        
    }
    public void TransitRestartLevel()
    {
        if (!transition.InTransition)
        {
            panelsMap[state].Hide();
            Action action = () =>
            {
                LevelManager.Default.RestartLevel();
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }
    }

    public void TransitResetLevel() {
        if (!transition.InTransition) {
            panelsMap[state].Hide();
            Action action = () => {
                LevelManager.Default.SelectLevel(0,0);
            };
            Action end = () => {
                CurrentState = startState;
            };
            transition.Execute(action, end);
        }
    }
}