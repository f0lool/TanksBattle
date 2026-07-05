using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraRotation : MonoBehaviour
{
    private bool isActive = true;
    private CameraObject cameraObject;

    [SerializeField] private Vector2 bounds = new Vector2(90, 90);
    [SerializeField] private float maxAngular = 360f;
    //[SerializeField] private bool reverseY = false;
    private Vector3 rotationAxis;
    private Vector3 targetRotation;
    private Quaternion rotationUp = Quaternion.identity;
    private Quaternion rotationSide = Quaternion.identity;
    public bool IsActive { get => isActive; set => isActive = value; }
    public Vector3 Forward => cameraObject.transform.forward;

    public Quaternion RotationUp { get => rotationUp; }
    public Quaternion RotationSide { get => rotationSide; }
    // public Quaternion AddRotation { get => addRotation; set => addRotation = value; }

    public void SetCamera(CameraObject cameraObject)
    {
        this.cameraObject = cameraObject;
    }
    public void ResetRotation(Vector3 rotation) {


        {
            var a = rotation.x;
            if (a > 180f)
                a -= 360f;
            else
                if (a < -180f)
                    a += 360f;
            targetRotation.x = a;

        }
        {
            var a = rotation.y;
            if (a > 180f)
                a -= 360f;
            else
                if (a < -180f)
                    a += 360f;
            targetRotation.y = a;

        }
        rotationAxis = targetRotation;

        rotationUp = Quaternion.AngleAxis(rotationAxis.x, Vector3.up);
        rotationSide = Quaternion.AngleAxis(-rotationAxis.y, Vector3.right);

    }
    public void SetRotation(Vector3 rotation)
    {
        targetRotation.x = Mathf.Clamp(rotation.x, -bounds.x, bounds.x);
        targetRotation.y = Mathf.Clamp(rotation.y, -bounds.y, bounds.y);
    }
    public void Rotate(Vector3 angle) {
        if (bounds.x < 180f)
            targetRotation.x = Mathf.Clamp(targetRotation.x + angle.x, -bounds.x, bounds.x);
        else {
            var a = targetRotation.x + angle.x;
            if (a > 180f)
                a -= 360f;
            else
                if (a < -180f)
                    a += 360f;
            targetRotation.x = a;

        }
        if (bounds.y < 180f)
            targetRotation.y = Mathf.Clamp(targetRotation.y + angle.y, -bounds.y, bounds.y);
        else {
            var a = targetRotation.y + angle.y;
            if (a > 180f)
                a -= 360f;
            else
                if (a < -180f)
                    a += 360f;
            targetRotation.y = a;

        }
    }

    public void Execute()
    {
        if (isActive)
        {
            rotationAxis.x = Mathf.MoveTowardsAngle(rotationAxis.x, targetRotation.x, maxAngular * Time.deltaTime);
            rotationAxis.y = Mathf.MoveTowardsAngle(rotationAxis.y, targetRotation.y, maxAngular * Time.deltaTime);
        }
        rotationUp = Quaternion.AngleAxis(rotationAxis.x, Vector3.up);
        rotationSide = Quaternion.AngleAxis(-rotationAxis.y, Vector3.right);
            
        //cameraObject.Virtual.transform.localRotation = 
        //    Quaternion.AngleAxis(rotation.x, Vector3.up) *
        //     Quaternion.AngleAxis(-rotation.y, Vector3.right) * addRotation ;
            
    }
}
