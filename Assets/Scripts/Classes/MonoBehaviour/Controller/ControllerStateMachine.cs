using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ControllerStateMachine : MonoBehaviour {
    [SerializeField] private ControllerBase[] controllers;
    private int current = -1;

    public System.Action<ControllerBase> OnPreChange;
    public System.Action<ControllerBase> OnChange;
    public System.Action<float> OnFinish;
    public ControllerBase Current { get { if (current < 0) return null; else return controllers[current]; } }
    private void Awake() {
        for (int i = 0; i < controllers.Length; i++)
            controllers[i].enabled = false;
    }
    private void OnDestroy() {
        for (int i = 0; i < controllers.Length; i++)
            UnsetController(controllers[i]);
    }
    public void Init(LevelMaster levelMaster) {
        for (int i = 0; i < controllers.Length; i++)
            controllers[i].Init(levelMaster);
    }
    public bool TryGetController<T>(out T controller) where T : ControllerBase {
        controller = null;
        for (int i = 0; i < controllers.Length; i++) {
            if (controllers[i] is T) {
                controller = controllers[i] as T;
                return true;
            }
        }
        return false;
    }
    public bool TryGetControllerFromEnd<T>(out T controller) where T : ControllerBase {
        controller = null;
        for (int i = controllers.Length - 1; i >= 0; i--) {
            if (controllers[i] is T) {
                controller = controllers[i] as T;
                return true;
            }
        }
        return false;
    }
    public void Execute() {
        current = 0;
        enabled = true;
        SetController(Current);
        Current.Appear();
    }
    public void Stop() {
        for (int i = 0; i < controllers.Length; i++)
            UnsetController(controllers[i]);
    }
    private void SetController(ControllerBase controller) {
        controller.OnAppear += OnControllerAppear;
        controller.OnFinish += OnControllerFinish;
        controller.OnHide += OnControllerHide;
        controller.enabled = true;
        OnChange?.Invoke(controller);
    }
    private void UnsetController(ControllerBase controller) {
        controller.OnAppear -= OnControllerAppear;
        controller.OnFinish -= OnControllerFinish;
        controller.OnHide -= OnControllerHide;
        controller.enabled = false;

    }
    private bool NextController() {
        UnsetController(Current);
        if (current + 1 >= controllers.Length)
            return false;
        else {
            current++;
            SetController(Current);
            return true;
        }
    }
    private void OnControllerAppear() { }
    private void OnControllerFinish() {
        if (Current.Progress >= 0f && NextController())
            Current.Appear();
        else {
            Stop();
            enabled = false;
            Invoke(nameof(delayOnFinish), GameModel.Instance.Config.fDelaySettle);
        }
    }

    private void delayOnFinish() {
        OnFinish?.Invoke(Current.Progress);
    }
    private void OnControllerHide() {
        OnPreChange?.Invoke(Current);
    }
    private void Update() {
        if (enabled && current >= 0 && current < controllers.Length) {
            Current.Execute();
        } else
            enabled = false;
    }

    public void InputDown(UIDrag input) {
        if (current >= 0 && current < controllers.Length)
            Current.InputDown(input);
    }
    public void InputUp(UIDrag input) {
        if (current >= 0 && current < controllers.Length && Current.enabled)
            Current.InputUp(input);

    }
#if UNITY_EDITOR
    [ContextMenu("Find All Controllers")]
    public void FindAllControllers() {
        controllers = GetComponentsInChildren<ControllerBase>();
        EditorUtility.SetDirty(this);
    }
#endif

}
