using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITutorialShooter : UITutorialBase
{
    private LevelMaster level;
    private MeshRenderer meshRenderer;
    private UIArea scopeButton;
    [SerializeField] private ControllerShooter controller;
    [SerializeField] private RectTransform enemyCircle,enemyInfo;
    [SerializeField] private Vector2 infoOffset;
    //[SerializeField] private
    // private Sequence anim;
    private Tween tween;

    public override void SetCursor(UICursor cursor)
    {
        base.SetCursor(cursor);
       
    }
    private void OnDestroy()
    {

    }
    public override bool ShowCondition()
    {
        return controller.State == ControllerBase.ControllerState.inProcess;
    }
    public override void Show(bool animate = true)
    {
        base.Show(animate);
        //buttonCircle.position = (UIManager.Default[UIState.Process] as UIPanelProcess).ScopeButtonPosition;

    }
    public override void Hide(bool animate = true)
    {
        base.Hide(animate);

    }
    public override void Select()
    {
        //level = LevelManager.Default.CurrentLevel;
        ////panel.StartButton.Interactable = false;
        ////panel.StartButton.Lock = true;
        //meshRenderer = level.CharacterHolder[0].GetComponentInChildren<MeshRenderer>();
        //scopeButton = (UIManager.Default[UIState.Process] as UIPanelProcess).ScopeButton;
        //PlayIdle();
    }

    public override void Deselect()
    {
        //tween?.Kill();
        //scopeButton.transform.localScale = Vector3.one;
    }
    private void PlayIdle()
    {
        //tween?.Kill();
        //scopeButton.transform.localScale = Vector3.one;
        //tween = scopeButton.transform.DOScale(1.2f, 1.0f).SetEase(Ease.InOutBack).SetLoops(-1, LoopType.Yoyo);
    }
    private void LateUpdate()
    {
        //if (IsActive)
        //{
        //    Vector2 pos = CinemachineBrain.Default.Camera.WorldToScreenPoint(meshRenderer.bounds.center);
        //    enemyInfo.position = pos + infoOffset;
        //    enemyCircle.position = pos;
        //    canvas.enabled = !controller.InScope;
        //    if (isFinished = level.KillCamera.IsActive)
        //    {
        //        Deselect();
        //        Hide(false);
        //    }
        //}
    }
}

