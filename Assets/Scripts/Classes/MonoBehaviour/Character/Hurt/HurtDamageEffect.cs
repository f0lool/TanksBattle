using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class HurtDamageEffect : HealthAction {
    [SerializeField] private EffectInfoDynamic effectPrefab;
    [SerializeField] private bool usePercent;
    protected override void OnHurt(DamageStruct damage) {
        Vector3 scale = Vector3.one * Mathf.Clamp(damage.scale, 0.5f, 2f);
        var effect = PoolManager.Default.Pop(effectPrefab, damage.point + damage.normal * 0.5f, Quaternion.identity) as EffectInfoDynamic;
        effect.IsCritical(damage.critical);
        //if(usePercent)
        //effect.SetText($"-{(((damage.delta)/health.MaxHealth)*100f).ToString("F1")}%", damage.color);
       // else
        effect.SetText($"-{(damage.amount * damage.scale).ToString("F0")}", damage.color);
        effect.SetScale(scale);
    }
    protected override void OnDeath(DamageStruct damage) {
        if (!health.LastHit)
            OnHurt(damage);
    }
}
