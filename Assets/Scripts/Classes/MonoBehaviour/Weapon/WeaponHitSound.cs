using MoreMountains.NiceVibrations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHitSound : MonoBehaviour {
    [SerializeField] private Weapon weapon;
    [SerializeField] private string sound;
    private void Start() {
        weapon.OnHit += OnHit;
    }
    private void OnDestroy() {
        weapon.OnHit -= OnHit;
    }
    private void OnHit(HitStruct hit, DamageStruct damage, bool isKill) {
        if (hit.type == HitType.destructible && !hit.destructible.IsAlive)          
            StartCoroutine(Sound());
    }

    private IEnumerator Sound() {
        
       yield return new WaitForSeconds(1.0f);
        SoundHolder.Default.PlayFromSoundPack(sound);
    }
}