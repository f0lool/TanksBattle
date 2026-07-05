using MoreMountains.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHaptic : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private HapticTypes missHapticType = HapticTypes.Success;
    [SerializeField] private HapticTypes hitHapticType = HapticTypes.Success;
    [SerializeField] private HapticTypes killHapticType = HapticTypes.Success;
    private void Start()
    {
        weapon.OnHit += OnHit;
    }
    private void OnDestroy()
    {
        weapon.OnHit -= OnHit;
    }
    private void OnHit(HitStruct hit, DamageStruct damage, bool isKill)
    {
       if(hit.type == HitType.destructible)
        {
            if (isKill)
            {
                MMVibrationManager.Haptic(killHapticType);

            }
            else
            {
                MMVibrationManager.Haptic(hitHapticType);

            }
        }
        else
        {
            MMVibrationManager.Haptic(missHapticType);

        }
    }
}