using MoreMountains.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthHaptic : HealthAction
{
    [SerializeField] private HapticTypes hurtHapticType = HapticTypes.Success;
    [SerializeField] private HapticTypes deathHapticType = HapticTypes.Success;
    protected override void OnDeath(DamageStruct damage)
    {
        MMVibrationManager.Haptic(hurtHapticType);
    }

    protected override void OnHurt(DamageStruct damage)
    {
        MMVibrationManager.Haptic(deathHapticType);
    }
}
