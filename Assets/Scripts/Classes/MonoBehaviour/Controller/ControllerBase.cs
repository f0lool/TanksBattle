using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ControllerBase : MonoBehaviour
{
    public enum ControllerState
    {
        none,
        inAppear,
        inProcess,
        inHide,
        finished
    }
    protected bool canInput = true;
    protected ControllerState state;
    protected float progress;
    [SerializeField, Min(0.01f)] protected float targetPercent = 0.9f;
    [SerializeField] private bool autoFinish = true;
    private bool finish;
    [SerializeField] protected float appearDelay = 0.0f, hideDelay = 1.0f;
    private float nextDelay;

    protected bool hasInput;
    protected Vector3 inputPositionUI;
    protected Vector2 inputDeltaUI;
    protected Vector3 lastInputPositionUI;
    protected Vector3 startInputPositionUI;
    [SerializeField] protected float inputScale = 1.0f;

    public virtual bool CanInput { get => canInput; set { if (canInput != value) { canInput = value; OnControlChange?.Invoke(value); } } }

    public System.Action<bool> OnControlChange;
    public System.Action OnFinish;
    public System.Action OnAppear;
    public System.Action OnHide;
    public System.Action OnAppearHandleEnd;
    public System.Action OnHideHandleEnd;

    public ControllerState State => state;
    public  virtual bool AffectOnAverageProgress => true;
    public virtual float Progress
    {
        get
        {
            return progress / targetPercent;
        }
    }
    public bool AutoFinish => autoFinish;
    public abstract void Init(LevelMaster levelMaster);
    public virtual bool Appear()
    {
        if (state != ControllerState.inAppear)
        {
            state = ControllerState.inAppear;
            nextDelay = Time.time + appearDelay;
            OnAppear?.Invoke();
            enabled = true;
            return true;
        }
        return false;
    }
    [ContextMenu("Hide")]
    public virtual bool Hide()
    {
        if (state != ControllerState.inHide && state != ControllerState.finished)
        {
            state = ControllerState.inHide;
            nextDelay = Time.time + hideDelay;
            OnHide?.Invoke();
            enabled = true;
            return true;
        }
        return false;
    }
    protected virtual bool CheckFinish()
    {
        float p = Progress;
        return p >= 1f || p <= -1f;
    }
    public virtual void Execute()
    {
        if (enabled)
        {
            switch (state)
            {
                case ControllerState.inAppear:
                    HandleAppear();
                    break;
                case ControllerState.inProcess:
                    HandleProcess();
                    break;
                case ControllerState.inHide:
                    HandleHide();
                    break;
                default:
                    break;
            }
        }
    }
    protected virtual bool HandleAppear()
    {
        if (CheckDelay())
        {
            state = ControllerState.inProcess;
            OnAppearHandleEnd?.Invoke();
            return true;
        }
        return false;
    }
    protected virtual bool HandleProcess()
    {
        if (CheckFinish() && autoFinish || finish)
        {
            Hide();
            hasInput = false;
            finish = false;
            return true;
        }
        return false;
    }
    protected virtual bool HandleHide()
    {
        if (CheckDelay())
        {
            state = ControllerState.finished;
            enabled = false;
            OnHideHandleEnd?.Invoke();
            OnFinish?.Invoke();
            return true;
        }
        return false;
    }
    public void Finish()
    {
        finish = true;
    }

    public virtual bool Restart()
    {
        if (state != ControllerState.inHide && state != ControllerState.finished)
        {

            state = ControllerState.inAppear;
            nextDelay = Time.time + appearDelay;
            enabled = true;
            finish = false;
            progress = 0f;
            return true;
        }
        return false;
    }
    protected bool CheckDelay() => Time.time >= nextDelay;
    public virtual void InputDown(UIDrag inputUI)
    {
        //if (state == ControllerState.inProcess)
        //{
        //    inputPositionUI = inputUI.Position;
        //    hasInput = true;
        //}
        //else
        //    hasInput = false;
        if (canInput)
        {
            if (state == ControllerState.inProcess)
            {
                if (hasInput)
                {
                    lastInputPositionUI = inputPositionUI;
                    startInputPositionUI = inputUI.StartPosition;
                    inputPositionUI = Vector2.Lerp(inputPositionUI, inputUI.Position, 10f * Time.deltaTime);
                    //inputPositionUI = inputUI.Position;
                    inputDeltaUI = Vector3.zero;
                    if (hasInput)
                    {

                        if ((lastInputPositionUI - (Vector3)inputUI.Position).sqrMagnitude >= GameData.Default.minInputDeltaToDrag * GameData.Default.minInputDeltaToDrag)
                        {
                            inputDeltaUI = inputPositionUI - lastInputPositionUI;
                            inputDeltaUI.x = inputDeltaUI.x / Screen.width;
                            inputDeltaUI.y = inputDeltaUI.y / Screen.height;

                            inputDeltaUI = inputDeltaUI * GameData.Default.inputScale * inputScale;
                        }
                    }
                }
                else
                {
                    lastInputPositionUI = startInputPositionUI = inputPositionUI = inputUI.Position;
                }
                hasInput = true;
            }
            else
                hasInput = false;
        }
    }
    public virtual void InputUp(UIDrag inputUI)
    {
        startInputPositionUI = inputPositionUI = inputDeltaUI = Vector3.zero;
        hasInput = false;
    }
}
