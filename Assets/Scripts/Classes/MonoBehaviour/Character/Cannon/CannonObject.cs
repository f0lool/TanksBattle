using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonObject : MonoBehaviour
{
    [SerializeField] private CannonModel model;
    [SerializeField] private ParticleSystem muzzleFlash;

    public void SetVisibility(bool visible)
    {
        if (!visible)
        {
            muzzleFlash.Stop();
            muzzleFlash.Clear();
        }
        model.SetVisibility(visible);
    }
    public void PlayEffect()
    {
        muzzleFlash.Play();
    }
}
