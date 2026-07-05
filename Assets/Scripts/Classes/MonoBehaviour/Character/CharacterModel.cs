using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class CharacterModel : MonoBehaviour
{
   
    [System.Serializable]
    public class ModelPart
    {
        public Transform transform;
        public MeshRenderer renderer;
        [SerializeField] private Vector3 defPos;
        [SerializeField] private Quaternion defRot;
       // public bool dynamic;
        [HideInInspector] public bool detached;
        public ModelPart(MeshRenderer renderer, Transform transform)
        {
            this.renderer = renderer;
            this.transform = transform;
            defPos = transform.localPosition;
            defRot = transform.localRotation;
            ///dynamic = this.transform.name.Contains("Part");
            detached = false;
        }
        public void SetDefault()
        {
            transform.localPosition = defPos;
            transform.localRotation = defRot;
            renderer.enabled = true;
            detached = false;
        }
        public void GetDefault()
        {
            defPos = transform.localPosition;
            defRot = transform.localRotation;
        }
        public void SetVisibility(bool visible)
        {
            if(!detached)
            renderer.enabled = visible;
        }
        
    }
    [SerializeField] private ModelPart[] bodies;
    [SerializeField] private ModelPart[] parts;
    [SerializeField] private ModelPart[] tracks;
    [SerializeField] private ModelPart[] wheels;

    public ModelPart[] Bodies => bodies;
    public ModelPart[] Parts => parts;
    public ModelPart[] Tracks => tracks;
    public ModelPart[] Wheels => wheels;

    public event System.Action<bool> OnVisibilityChange;
    private void OnValidate()
    {
        for (int i = 0; i < bodies.Length; i++)
            bodies[i].GetDefault();
        for (int i = 0; i < parts.Length; i++)
            parts[i].GetDefault();
        for (int i = 0; i < tracks.Length; i++)
            tracks[i].GetDefault();
        for (int i = 0; i < wheels.Length; i++)
            wheels[i].GetDefault();
#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
#endif
    }
    public void SetDefault()
    {
        for (int i = 0; i < bodies.Length; i++)
            bodies[i].SetDefault();
        for (int i = 0; i < parts.Length; i++)
            parts[i].SetDefault();
        for (int i = 0; i < tracks.Length; i++)
            tracks[i].SetDefault();
        for (int i = 0; i < wheels.Length; i++)
            wheels[i].SetDefault();
    }
    public void CopyFrom(CharacterModel model)
    {
        CopyFromParts(bodies, model.bodies);
        CopyFromParts(parts, model.parts);
        CopyFromParts(tracks, model.tracks);
        CopyFromParts(wheels, model.wheels);

    }
    private void CopyFromParts(ModelPart[] self, ModelPart[] other)
    {
        for (int i = 0; i < self.Length; i++)
        {
            for (int j = 0; j < other.Length; j++)
            {
                if (string.Equals(self[i].transform.name, other[j].transform.name))
                {
                    if ((!self[i].detached && !other[j].detached))
                    {

                        self[i].transform.position = other[i].transform.position;
                        self[i].transform.rotation = other[i].transform.rotation;
                        break;

                    }
                    else
                    {
                        self[i].renderer.enabled = false;
                    }
                }
            }
        }
    }

    public void SetVisibility(bool visible)
    {
        SetVisibilityParts(bodies, visible);
        SetVisibilityParts(parts, visible);
        SetVisibilityParts(tracks, visible);
        SetVisibilityParts(wheels, visible);
        OnVisibilityChange?.Invoke(visible);
    }
    public void SetVisibilityParts(ModelPart[] parts, bool visible)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].SetVisibility(visible);
        }
    }
#if UNITY_EDITOR
    [ContextMenu("Set All Selected To Bodies")]
    public void SetAllSelectedToBodies()
    {
        var refs = Selection.objects;        
        bodies = new ModelPart[refs.Length];
        for (int i = 0; i < bodies.Length; i++)
        {
            bodies[i] = new ModelPart((refs[i] as GameObject).GetComponentInChildren<MeshRenderer>(), (refs[i] as GameObject).GetComponent<Transform>());
        }
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("Set All Selected To Parts")]
    public void SetAllSelectedToParts()
    {
        var refs = Selection.objects;
        parts = new ModelPart[refs.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = new ModelPart((refs[i] as GameObject).GetComponentInChildren<MeshRenderer>(), (refs[i] as GameObject).GetComponent<Transform>());
        }
        EditorUtility.SetDirty(this);
    }
    [ContextMenu("Set All Selected To Tracks")]
    public void SetAllSelectedToTracks()
    {
        var refs = Selection.objects;
        tracks = new ModelPart[refs.Length];
        for (int i = 0; i < tracks.Length; i++)
        {
            tracks[i] = new ModelPart((refs[i] as GameObject).GetComponentInChildren<MeshRenderer>(), (refs[i] as GameObject).GetComponent<Transform>());
        }
        EditorUtility.SetDirty(this);
    }
    [ContextMenu("Set All Selected To Wheels")]
    public void SetAllSelectedToWheels()
    {
        var refs = Selection.objects;
        wheels = new ModelPart[refs.Length];
        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i] = new ModelPart((refs[i] as GameObject).GetComponentInChildren<MeshRenderer>(), (refs[i] as GameObject).GetComponent<Transform>());
        }
        EditorUtility.SetDirty(this);
    }
#endif
}
