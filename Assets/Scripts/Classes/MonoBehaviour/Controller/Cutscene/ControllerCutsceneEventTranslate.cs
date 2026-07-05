using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCutsceneEventTranslate : ControllerCutsceneEvent
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform startPoint, endPoint;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Ease ease;
    protected override void Execute()
    {
        DOTween.Kill(target);
        target.position = startPoint.position;
        target.rotation = startPoint.rotation;

        DOTween.To(() => 0f,
            (v) =>
            {
                target.position = Vector3.Lerp(startPoint.position, endPoint.position,v);
                target.rotation = Quaternion.Slerp(startPoint.rotation, endPoint.rotation, v);
            },
            1f, duration).SetEase(ease);

    }
}
