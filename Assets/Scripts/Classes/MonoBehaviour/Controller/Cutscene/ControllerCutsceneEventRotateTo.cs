using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventRotateTo : ControllerCutsceneEvent
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 rotation;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Ease ease;
    protected override void Execute()
    {
        target.DOKill();
        target.DORotate(rotation, duration).SetEase(ease);
    }
}
