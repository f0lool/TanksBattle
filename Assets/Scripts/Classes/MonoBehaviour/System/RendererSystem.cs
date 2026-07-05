using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RendererSystem : Singleton<RendererSystem>
{
    [SerializeField] private CameraRenderer[] renders;

    public int Count => renders.Length;
    public CameraRenderer this[int id] { get => renders[id]; }

    public void Activate()
    {
        for (int i = 0; i < renders.Length; i++)
        {
            renders[i].Camera.enabled = true;
        }
    }
    public void Deactivate()
    {
        for (int i = 0; i < renders.Length; i++)
        {
            renders[i].Camera.enabled = false;
            renders[i].ClearModel();
        }
    }
}
