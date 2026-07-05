using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationEffect : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float angular = 360f;
    [SerializeField] private Vector3 axis = Vector3.right;
    private float angle;
    private void LateUpdate()
    {
        angle += Time.deltaTime * angular;
        target.localRotation = Quaternion.AngleAxis(angle, axis);
    }
}
