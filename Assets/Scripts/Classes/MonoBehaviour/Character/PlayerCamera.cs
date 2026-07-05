using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : CameraObject
{
    [SerializeField] private CameraRotation rotation;
    [SerializeField] private CameraAnimation recoil;
    [SerializeField] private CameraZoom zoom;
    private Vector3 defaultPosition;
    private Quaternion defaultRotation = Quaternion.identity;
    private bool hasLock;
    private Transform target;
    private void Awake()
    {
        defaultPosition = transform.position;
        defaultRotation = transform.rotation;
        recoil.SetCamera(this);
        //recoil.SetCameraRotation(rotation);
        rotation.SetCamera(this);
		//rotation.SetOffset(defaultRotation);
        //rotation.SetOffset(Virtual.transform.localRotation);
    }
    public void SetTarget(Transform target) {
        
        this.target = target; 
        hasLock = target != null;   
    }
    public CameraRotation Rotation => rotation;
    public CameraAnimation Animation => recoil;
    public CameraZoom Zoom => zoom;

    private void Update() {
        rotation.Execute();
        transform.position = defaultPosition;

        if (hasLock) {
            var q = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation((target.position - transform.position).normalized, Vector3.up) * recoil.Rotation, 60*Time.deltaTime);
            transform.rotation = q ;
            var a = (transform.rotation * Quaternion.Inverse(defaultRotation * recoil.Rotation)).eulerAngles;
            rotation.ResetRotation(new Vector3(a.y,-a.x));
        } else {
            transform.rotation = rotation.RotationUp * defaultRotation * rotation.RotationSide * recoil.Rotation;
        }

       
    }
}
