using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class WeaponMuzzleEffect : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private EffectDynamic muzzlePrefab;
    private void Start()
    {
        weapon.OnShoot += OnShoot;
    }
    private void OnDestroy()
    {
        weapon.OnShoot -= OnShoot;
    }
    private void OnShoot()
    {
        var t = weapon.MuzzlePoint;
        var p = PoolManager.Default.Pop(muzzlePrefab, t.position, t.rotation);
        p.SetParent(t);
    }
}