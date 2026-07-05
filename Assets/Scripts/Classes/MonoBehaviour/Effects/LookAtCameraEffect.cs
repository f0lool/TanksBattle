using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCameraEffect : MonoBehaviour
{
    private void LateUpdate()
    {
        Transform cam = CinemachineBrain.Default.transform;
        transform.LookAt(cam, cam.up);
    }
}
