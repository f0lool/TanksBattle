using System;
using System.Collections;
using System.Collections.Generic;
using Attribute;
using UnityEngine;

public class CameraFollow : MonoBehaviour {
    private bool inFollow;
    private Transform targetFollow;
    [SerializeField, ReadOnly] private Vector3 positionOffsetFollow;
    [SerializeField, ReadOnly] private Quaternion rotationOffsetFollow;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float angular = 360f;
    [SerializeField] private bool lookDir;
    [SerializeField] private Vector3 lookDirOffset = new Vector3(0f, 4f, -8f);
    public bool useMaxCamDist = true;
    public void Follow(Transform target) {
        Follow(target, transform.position - target.position, transform.rotation);
    }
    public void Follow(Transform target, Quaternion rotationOffset) {
        Follow(target, transform.position - target.position, rotationOffset);
    }
    public void Follow(Transform target, Vector3 positionOffset, Quaternion rotationOffset) {
        enabled = inFollow = true;
        targetFollow = target;
        if (useMaxCamDist)
            positionOffsetFollow = positionOffset.normalized * GameModel.Instance.Config.fMaxCameraDistance;
        else
            positionOffsetFollow = positionOffset;
        rotationOffsetFollow = rotationOffset;
    }
    public void Stop() {
        inFollow = false;
    }

    private void LateUpdate() {
        if (inFollow) {


            if (lookDir) {
                Quaternion rot = Quaternion.LookRotation(targetFollow.forward, Vector2.up);
                Vector3 pos = targetFollow.position + rot * lookDirOffset;
               
                transform.position = Vector3.MoveTowards(transform.position, pos, speed * Time.deltaTime);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, angular * Time.deltaTime);
            } else {
                Vector3 pos = targetFollow.position + positionOffsetFollow;
                Quaternion rot = rotationOffsetFollow;
                transform.position = Vector3.MoveTowards(transform.position, pos, speed * Time.deltaTime);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, angular * Time.deltaTime);

            }
        } else {
            enabled = false;
        }
    }
}
