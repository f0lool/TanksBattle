using System;

using UnityEngine;

public class UIButtonSwitchPanel : UIButton
{
    enum LevelManagerAction { None, Start, Restart, Next }


    [SerializeField] private UIState state;
    [SerializeField] private CameraState cam;
    [SerializeField] private LevelManagerAction level;
    private bool inTransition;

    public override void Click()
    {
        if (!inTransition)
        {
            inTransition = true;
            Action action = () =>
            {
                switch (level)
                {
                    case LevelManagerAction.Start:
                        LevelManager.Default.Start();
                        break;
                    case LevelManagerAction.Restart:
                        LevelManager.Default.RestartLevel();
                        break;
                    case LevelManagerAction.Next:
                        LevelManager.Default.NextLevel();
                        break;
                    default:
                        break;
                }
                UIManager.Default.CurrentState = state;

                if (CameraSystem.Default)
                    CameraSystem.Default.CurentState = cam;
                inTransition = false;
            };

            if (level == LevelManagerAction.Next || level == LevelManagerAction.Restart)
            {
                UIManager.Default.Transition.Execute(action,null);
            }
            else
            {
                action.Invoke();
            }
            OnClickAction?.Invoke();
        }
    }
}