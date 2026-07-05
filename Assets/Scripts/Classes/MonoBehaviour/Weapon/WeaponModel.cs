using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class WeaponModel : RotationFollower
{
    [SerializeField] private Animator weaponAnimation;
    [SerializeField] private Renderer[] models;

    public Animator Animator => weaponAnimation;
    public void Show()
    {
        for (int i = 0; i < models.Length; i++)
        {
            models[i].enabled = true;
        }
    }
    public void Hide()
    {
        for (int i = 0; i < models.Length; i++)
        {
            models[i].enabled = false;
        }
    }
	#if UNITY_EDITOR
    [ContextMenu("Find All Models")]
    public void FindAllModels()
    {
        models = GetComponentsInChildren<Renderer>();
        EditorUtility.SetDirty(this);
    }
#endif
}
