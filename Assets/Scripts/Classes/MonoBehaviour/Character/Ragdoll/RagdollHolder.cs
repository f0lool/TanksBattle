using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class RagdollHolder : MonoBehaviour
{
    [System.Serializable]
    private class RagdollPart
    {
        public Rigidbody rigid;
        public Vector3 defPos;
        public Quaternion defRot;

        public RagdollPart(Rigidbody rigid)
        {
            this.rigid = rigid;
            defPos = this.rigid.transform.localPosition;
            defRot = this.rigid.transform.localRotation;
        }

        public bool Kinematic { get => rigid.isKinematic; set => rigid.detectCollisions = !(rigid.isKinematic = value); }
        public void SetDef()
        {
            rigid.velocity = Vector3.zero;
            rigid.angularVelocity = Vector3.zero;
            rigid.detectCollisions = false;
            rigid.isKinematic = true;
            rigid.transform.localPosition = defPos;
            rigid.transform.localRotation = defRot;
        }
    }
    private bool isActive;
    [SerializeField] private bool autoStatic = true;
    private float nextStatic;
    [SerializeField] private RagdollPart[] parts;

    public void ToDynamic()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].Kinematic = false;
        }
        isActive = true;
        enabled = true;
        nextStatic = Time.time + 1f;
    }
    public void ToStatic()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].Kinematic = true;
        }
        isActive = false;
        enabled = false;
    }
    public void Restore()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].SetDef();
        }
    }
    public void AddForceToClosest(Vector3 point, Vector3 force)
    {
        if (parts.Length > 0)
        {
            Rigidbody closest = parts[0].rigid;
            float dist = (closest.position - point).sqrMagnitude;

            for (int i = 1; i < parts.Length; i++)
            {
                float tmp = (parts[i].rigid.position - point).sqrMagnitude;
                if (dist > tmp)
                {
                    dist = tmp;
                    closest = parts[i].rigid;
                }
            }
            closest.AddForceAtPosition(point, force, ForceMode.Impulse);
        }

    }
    private void LateUpdate()
    {
        if (isActive && autoStatic)
        {
            if (Time.time >= nextStatic)
                ToStatic();
        }
        else
        {
            enabled = false;
        }
    }
#if UNITY_EDITOR
    [ContextMenu("Find All Rigidbody")]
    public void FindAllRigidbody()
    {
        var refs = GetComponentsInChildren<Rigidbody>();
        parts = new RagdollPart[refs.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = new RagdollPart(refs[i]);
        }
        EditorUtility.SetDirty(this);
    }
    [ContextMenu("Set All Kinematic")]
    public void SetAllKinematic()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].Kinematic = !parts[i].Kinematic;
        }
        EditorUtility.SetDirty(this);
    }
#endif

}
