using Dreamteck.Splines;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ControllerFollow : ControllerCamera
{
    [SerializeField] protected float scaleSpeed = 1f;
    protected Character character;
    private bool hasLevel;
    protected LevelMaster levelMaster;
    protected CameraFollow cameraFollow;
    [SerializeField] private PathFollower pathFollower;
    [SerializeField] private SplineComputer spline;
#if UNITY_EDITOR
    public bool DEBUG_Wait;
#endif
    private void Awake()
    {
        cameraFollow = cam.GetComponent<CameraFollow>();
    }
    private void OnDestroy()
    {
        if(hasLevel)
            levelMaster.OnPlayerChange -= OnPlayerChange;
    }
    public override float Progress
    {
        get
        {
            return pathFollower.Progress;
        }
    }
    protected override bool CheckFinish()
    {
        return base.CheckFinish() && !levelMaster.Player.Movement.HasMovement;
    }
    public override void Init(LevelMaster levelMaster)
    {
        hasLevel = true;
        this.levelMaster = levelMaster;
        this.levelMaster.OnPlayerChange += OnPlayerChange;
        OnPlayerChange(this.levelMaster.Player);




        base.Init(levelMaster);
    }
    private void OnPlayerChange(Character character)
    {
        this.character = character;
        pathFollower.SetCharacter(character);
        
    }
    protected override bool HandleAppear()
    {
        if (base.HandleAppear())
        {
            cameraFollow.Follow(character.transform);
            pathFollower.ChangeSpline(spline);
            pathFollower.UpdateScaleSpeed(scaleSpeed);
            return true;

            
        }
        return false;
    }
    protected override bool HandleProcess()
    {
#if UNITY_EDITOR
        if (!DEBUG_Wait)
#endif
            pathFollower.Follow();
        character.Movement.Orientation.RotateToDefault();
        return base.HandleProcess();
    }
    public override bool Hide()
    {
        if (base.Hide())
        {
            pathFollower.Pause();
           // cameraFollow.Stop();
            return true;
        }
        return false;
    }

    public virtual void Pause() {
        enabled = false;
        pathFollower.Pause();
    }

    public virtual void Resume() {
        enabled = true;
        pathFollower.Resume();
    }
}
