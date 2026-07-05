using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHitEffect : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private EffectDynamic hitPrefab;
    [SerializeField] private bool useOnMiss;
    [SerializeField] private float missDistance = 20;
    private void Start()
    {
        weapon.OnHit += OnHit;
        weapon.OnMiss += OnMiss;
    }
    private void OnDestroy()
    {
        weapon.OnHit -= OnHit;
        weapon.OnMiss -= OnMiss;
    }


    private void OnHit(HitStruct hit,DamageStruct damage,bool isKill)
    {
        var p = PoolManager.Default.Pop(hitPrefab, damage.point, Quaternion.identity);
    }
    private void OnMiss(HitStruct hit) {
        if(useOnMiss)
         PoolManager.Default.Pop(hitPrefab, hit.origin + hit.direction* missDistance+ UnityEngine.Random.insideUnitSphere*2f, Quaternion.identity);
    }

}