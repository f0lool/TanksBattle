using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponTracerEffect : MonoBehaviour
{
    [SerializeField] protected Weapon weapon;
    [SerializeField] protected EffectDynamicTracer tracer;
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
        var hit = weapon.GetHit();
        var p = PoolManager.Default.Pop(tracer, hit.origin, Quaternion.identity) as EffectDynamicTracer;
        p.SetPoints(hit.origin, hit.point);

    }
}