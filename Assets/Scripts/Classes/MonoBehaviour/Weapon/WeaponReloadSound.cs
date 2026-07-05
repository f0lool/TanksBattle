using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponReloadSound : DynamicSound
{
    [SerializeField] protected Weapon weapon;
    private void Awake()
    {
        weapon.OnReloadChange += OnReloadChange;
    }
    private void OnDestroy()
    {
        weapon.OnReloadChange -= OnReloadChange;
    }
    private void OnReloadChange(bool reload)
    {
        if (reload)
        {
            TryStop();
            Play(transform);
        }
    }
}
