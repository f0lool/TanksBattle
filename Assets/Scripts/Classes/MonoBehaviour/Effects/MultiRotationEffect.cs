using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiRotationEffect : MonoBehaviour
{
    [System.Serializable]
    public class RotationHolder {
        public Vector3 axis = Vector3.forward;
        public Transform target;
        public float scale = 1f;
        public void Rotate() {
            target.rotation = Quaternion.AngleAxis(Time.time * scale, axis);
        }
    }

    public RotationHolder[] rotations;

    private void LateUpdate() {
        for (int i = 0; i < rotations.Length; i++) {
            rotations[i].Rotate();
        }
    }

}
