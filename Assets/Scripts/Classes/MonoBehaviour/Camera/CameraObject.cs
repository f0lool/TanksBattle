using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraObject : MonoBehaviour
{
    [SerializeField] protected Cinemachine.CinemachineVirtualCamera cam;
    public Cinemachine.CinemachineVirtualCamera Virtual => cam;
    public void Select()
    {
        cam.Priority = CinemachineBrain.Default.GetPriority();
    }
}
