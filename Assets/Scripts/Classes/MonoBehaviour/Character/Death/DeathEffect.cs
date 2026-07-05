using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathEffect : DeathAction
{
    [SerializeField] private Transform point;
    [SerializeField] private EffectDynamic effectPrefab;
    protected override void OnDeath(DamageStruct damage)
    {
        PoolManager.Default.Pop(effectPrefab, point.position, point.rotation);
    }
}
