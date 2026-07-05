using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour, IHealth {
    [SerializeField] protected HealthComponent health;
	[SerializeField] private float damageScale = 1f;
	[SerializeField] private Color color = Color.white;
    [SerializeField] private bool isCritical;
    
    public bool IsAlive => health.IsAlive;
    public float DamageScale => damageScale;
    public float Health => health.Health;
    public bool Invincible { get => health.Invincible; set => health.Invincible = value; }
    public bool LastHit { get => health.LastHit; set => health.LastHit = value; }
    public Color Color => color;

    public bool FireHurt(DamageStruct damage) {
        damage.scale = damageScale;
        damage.color = color;
        damage.critical = isCritical;

        return health.FireHurt(damage);
    }

    public virtual bool Hurt(DamageStruct damage)
    {
		damage.scale = damageScale;
		damage.color = color;
        damage.critical = isCritical;

        return health.Hurt(damage);
    }

    public bool PiercingHurt(DamageStruct damage) {
        damage.scale = damageScale;
        damage.color = color;
        damage.critical = isCritical;

        return health.PiercingHurt(damage);
    }

    public void Resurrect()
    {
        health.Resurrect();
    }
}
