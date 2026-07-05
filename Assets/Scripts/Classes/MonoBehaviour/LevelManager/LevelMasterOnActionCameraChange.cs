using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelMasterOnActionCameraChange : LevelMasterOnAction
{
    [SerializeField] private CameraObject cameraObject;
    protected override void Action()
    {
        cameraObject.Select();
    }
}
