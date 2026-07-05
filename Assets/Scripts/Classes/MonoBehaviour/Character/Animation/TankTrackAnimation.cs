using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankTrackAnimation : MonoBehaviour
{

    [SerializeField] private Character character;
    [SerializeField] private bool useTrackAnim = true;
    [SerializeField] private float trackMoveScale = 1f;
    [SerializeField] private Vector2 trackMoveAxis = Vector2.up;
    private Vector2 trackOffset;
    private Vector2 trackVelocity;
    [SerializeField] private float wheelRotateScale = 1f;
    [SerializeField] private Vector3 wheelRotateAxis = Vector3.right;
    private float wheelAngle = 0f;
    private float wheelAngular = 0f;
    private bool inMove;
    private bool inRotate;
    private float lastMoveTime;
#if UNITY_EDITOR
    public bool DEBUG_Move;
#endif

    private bool InMove 
    { 
        get => inMove; 
        set 
        {
            if (inMove != value && (Time.time - lastMoveTime) >= 0.75f)
            {
                inMove = value;
                lastMoveTime = Time.time;               
            }
        } 
    }
    private bool InRotate
    {
        get => inRotate;
        set
        {
            if (inRotate != value && (Time.time - lastMoveTime) >= 0.75f)
            {
                inRotate = value;
                lastMoveTime = Time.time;
            }
        }
    }
    private void Awake()
    {
        if (character != null)
        {
            InMove = character.Movement.HasMovement;
            InRotate = character.Movement.HasRotation;
        }
        else
        {
            enabled = false;
        }
    }

    private void LateUpdate()
    {
#if UNITY_EDITOR
        if ((InMove = character.Movement.HasMovement) ||
            (InRotate = character.Movement.HasRotation) ||
            DEBUG_Move)
#else
        if ((InMove = character.Movement.HasMovement) || 
            (InRotate = character.Movement.HasRotation))
#endif

        {
            if (useTrackAnim)
            {
                if (character.Model.Tracks.Length > 0 && character.Movement.CanMove)
                {
                    trackVelocity = trackMoveAxis * trackMoveScale * character.Movement.Speed;
                    trackOffset.x = Mathf.Repeat(trackOffset.x + trackVelocity.x * Time.deltaTime, 1f);
                    trackOffset.y = Mathf.Repeat(trackOffset.y + trackVelocity.y * Time.deltaTime, 1f);
                    for (int i = 0; i < character.Model.Tracks.Length; i++)
                        character.Model.Tracks[i].renderer.material.SetTextureOffset("_MainTex", trackOffset);
                }
            }
            if (character.Model.Wheels.Length > 0 && character.Movement.CanMove &&   !character.Movement.IsDisable)
            {
                wheelAngular = wheelRotateScale * character.Movement.Speed;
                wheelAngle += wheelAngular * Time.deltaTime;
                Quaternion q = Quaternion.AngleAxis(wheelAngle, wheelRotateAxis);
                for (int i = 0; i < character.Model.Wheels.Length; i++)
                    character.Model.Wheels[i].transform.localRotation = q;
            }
        }
        else
        {
            wheelAngular = 0f;
            trackVelocity = Vector2.zero;
        }
    }
}
