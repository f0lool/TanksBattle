using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ResourcePrefabReference
{
    [SerializeField] private string resourcePath;
    public T Get<T>() where T : Object
    {
        return Resources.Load<T>(resourcePath);
    }
}
