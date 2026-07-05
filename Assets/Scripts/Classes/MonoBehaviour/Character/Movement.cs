using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private Orientation orientation;
    [SerializeField] private float speed;
    private float speedScale = 1f;
    [SerializeField] private float angular;
    private float angularScale = 1f;
    private Vector3 targetPosition;
    private Quaternion targetRotation = Quaternion.identity;
    //private float angle;
    private bool hasMovement;
    private bool hasRotation;
    private float stopRotDir = 0;
    private bool inDisable;
    private bool canMove = true;
    private float disableMoveTime;

    public System.Action<bool> OnMoveChange;
    public System.Action<bool> OnRotateChange;

    public bool CanMove => canMove;
    public bool IsDisable => inDisable;
    public Rigidbody Body => rigid;
    public Orientation Orientation => orientation;
    public Vector3 Position { get => rigid.position; set { rigid.MovePosition(value); hasMovement = false; } }
    public Quaternion Rotation { get => rigid.rotation; set { rigid.MoveRotation(value); hasRotation = false; } }

    //public float Angel => angle;
    public Quaternion TargetRotation => targetRotation;
    public bool HasMovement { get => hasMovement; set { if (hasMovement != value) { hasMovement = value; OnMoveChange?.Invoke(value); } } }
    public bool HasRotation { get => hasRotation; set { if (hasRotation != value) { hasRotation = value; OnRotateChange?.Invoke(value); } } }
    public Vector3 Forward => transform.forward;
    public float Speed => speed* speedScale;
    public float Angular => angular* angularScale;

    public float SpeedScale { get => speedScale; set => speedScale = value; }
    public float AngularScale { get => angularScale; set => angularScale = value; }

    public void SetTargetPosition(Vector3 position) { targetPosition = position; HasMovement = true; }
    public bool MoveTo(Vector3 point)
    {
        if (!canMove || (rigid.position - point).sqrMagnitude < 0.001f)
        {
            return true;
        }
        else
        {
            targetPosition = point;
            HasMovement = true;
            return false;
        }
    }
    public bool RotateTo(Vector3 point)
    {
        if (canMove)
        {
            Vector3 dir = point - rigid.position;
            dir.y = 0f;
            dir.Normalize();
            Quaternion angle = Quaternion.AngleAxis(Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, Vector3.up);
            return RotateTo(angle);
        }
        else
            return true;
    }
    public bool RotateTo(Quaternion angle)
    {
        if (!canMove || Mathf.Approximately(rigid.rotation.eulerAngles.y,angle.eulerAngles.y))
        {
            return true;
        }
        else
        {
            targetRotation = angle;
            hasRotation = true;
            return false;
        }
    }
    public void DisableMovement(float rotateDir)
    {
        if (!inDisable)
        {
            if (hasMovement && GameData.Default.moveAfterDisableMovement)
            {

                stopRotDir = rotateDir;
                inDisable = true;
                disableMoveTime = Time.time;
            }
            else
            {
                canMove = false;
                Stop();
            }
        }
    }
    public void StopMove()
    {
        targetPosition = rigid.position;
        HasMovement = false;
    }
    public void StopRotate()
    {
        targetRotation = rigid.rotation;
        hasRotation = false;
    }
    public void Stop()
    {
        StopRotate();
        StopMove();
    }
    private void HandleMovement()
    {
        if (HasMovement)
        {
            rigid.MovePosition(Vector3.MoveTowards(rigid.position, targetPosition, speed* speedScale * Time.fixedDeltaTime));
            if (Mathf.Approximately((rigid.position - targetPosition).sqrMagnitude, 0f))
                HasMovement = false;
        }
    }

    public void HitMovement(Vector3 targetPosition, float force) {
        rigid.MovePosition(Vector3.MoveTowards(rigid.position, targetPosition, force * Time.fixedDeltaTime));    
    }

    private void HandleRotation()
    {
        if (hasRotation)
        {
            rigid.MoveRotation(Quaternion.RotateTowards(rigid.rotation, targetRotation, angular * angularScale * Time.fixedDeltaTime));
            if (Mathf.Approximately(rigid.rotation.eulerAngles.y, targetRotation.eulerAngles.y))
                hasRotation = false;
        }
    }
    private void Update()
    {
        if (canMove)
        {
            if (inDisable)
            {
                MoveTo(transform.forward + rigid.position);
                RotateTo(rigid.position + transform.forward + transform.right * stopRotDir);
                if((Time.time - disableMoveTime) >= 2f)
                {
                    canMove = false;
                    Stop();
                    return;
                }
            }
 
            HandleMovement();
            HandleRotation();
        }
        orientation.Execute(transform.rotation);

    }
    [ContextMenu("Test Disable")]
    private void TestDisableMovement()
    {
        DisableMovement(Random.value >= 0.5f ? 1f : -1f);

    }
}
