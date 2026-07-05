using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orientation : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [SerializeField] private float angular;
    [SerializeField] private Vector2 defaultOffset;
    private bool inDefault;
    private Vector3 forward;
    //private Vector3 target;
    protected Vector2 angle;
    protected Vector2 targetAngle;
    private bool hasRotation;
    private Quaternion rotationHorizontal = Quaternion.identity;
    private Quaternion rotationVertical = Quaternion.identity;

    public event System.Action<bool> OnRotateChange;

    public bool HasRotation { get => hasRotation; set { if (hasRotation != value) { hasRotation = value; OnRotateChange?.Invoke(value); } } }
    public Transform Origin => origin;
    public Vector2 Angle => angle;
    public Vector3 Forward => forward;
    public Vector2 DefaultOffset { get => defaultOffset; set => defaultOffset = value; }
    public Quaternion RotationHorizontal => rotationHorizontal;
    public Quaternion RotationVertical => rotationVertical;
	
	private void Start()
	{
		var a = origin.rotation.eulerAngles;
		angle.x = 0f;
		angle.y = a.y;
        forward = origin.forward;

    }

    public void RotateTo(Vector3 point)
    {
        Vector3 dir = (point - origin.position).normalized;
        targetAngle = new Vector2(-dir.y * 90f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg) + (inDefault ? defaultOffset : Vector3.zero);
        //target = point;
        if (!StopRotationCondition())
            HasRotation = true;        
        inDefault = false;
    }

    public void RotateToDirection(Vector3 direction)
    {
        Vector3 point = origin.position + direction;
        RotateTo(point);
    }
    public void RotateToDefault()
    {
        RotateToDirection(origin.parent.rotation * Vector3.forward);
        inDefault = true;
    }

    protected virtual void HandleRotation(Quaternion parentRot)
    {
        if (hasRotation)// && !inDefault)
        {
            angle.y = Mathf.MoveTowardsAngle(angle.y, targetAngle.y, angular * Time.deltaTime);
            angle.x = Mathf.MoveTowardsAngle(angle.x, targetAngle.x, angular * Time.deltaTime);
            rotationHorizontal = Quaternion.Inverse(parentRot) * Quaternion.AngleAxis(angle.y, Vector3.up);
            rotationVertical = Quaternion.AngleAxis(angle.x, Vector3.right);
            forward = rotationHorizontal * rotationVertical * Vector3.forward;
            if (StopRotationCondition())
                HasRotation = false;
        }
        //else if (inDefault)
        //{
        //    Vector3 p = target = origin.parent.rotation * Vector3.forward;
        //    Vector3 dir = (p - origin.position).normalized;
        //    targetAngle = new Vector2(-dir.y * 90f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg) + defaultOffset;
        //    angle.y = Mathf.MoveTowardsAngle(angle.y, targetAngle.y, angular * Time.deltaTime);
        //    angle.x = Mathf.MoveTowardsAngle(angle.x, targetAngle.x, angular * Time.deltaTime);
        //    rotationHorizontal = Quaternion.Inverse(parentRot) * Quaternion.AngleAxis(angle.y, Vector3.up);
        //    rotationVertical = Quaternion.AngleAxis(angle.x, Vector3.right);
        //}
    }
    protected virtual bool StopRotationCondition()
    {
        return Mathf.Approximately(angle.x, targetAngle.x) && Mathf.Approximately(angle.y, targetAngle.y);
    }
    public void Stop()
    {
        targetAngle.y = angle.y;
        targetAngle.x = angle.x ;
        rotationHorizontal = Quaternion.AngleAxis(angle.y, Vector3.up);
        rotationVertical = Quaternion.AngleAxis(angle.x, Vector3.right);
        forward = rotationHorizontal * rotationVertical * Vector3.forward;
        HasRotation = false;
    }
    public void Execute(Quaternion parentRot)
    {
        HandleRotation(parentRot);
    }

}
