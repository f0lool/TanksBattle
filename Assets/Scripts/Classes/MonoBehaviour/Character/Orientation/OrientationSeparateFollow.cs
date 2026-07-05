using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrientationSeparateFollow : Orientation
{
    [SerializeField] private Transform followerHorizontal;
    [SerializeField] private bool useVertical = true;
    [SerializeField] private Transform followerVertical;

    protected override void HandleRotation(Quaternion parentRot)
    {
        base.HandleRotation(parentRot);
        followerHorizontal.localRotation = RotationHorizontal;
        if (useVertical)
            followerVertical.localRotation = RotationVertical;


    }
    protected override bool StopRotationCondition()
    {
        if (useVertical)
            return base.StopRotationCondition();
        else
            return Mathf.Approximately(angle.y, targetAngle.y);
    }
}
