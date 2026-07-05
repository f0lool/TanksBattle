using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponShootSound : DynamicSound
{
    [SerializeField] protected Weapon weapon;
    private void Awake()
    {
        weapon.OnShoot += OnShoot;
    }
    private void OnDestroy()
    {
        weapon.OnShoot -= OnShoot;
    }
    private void OnShoot()
    {
        Play(weapon.MuzzlePoint);
    }
}
