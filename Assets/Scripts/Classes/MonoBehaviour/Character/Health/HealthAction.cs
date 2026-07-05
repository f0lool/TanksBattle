using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HealthAction : MonoBehaviour
{
    [SerializeField] protected HealthComponent health;

    protected virtual void Start()
    {
        health.OnHurt += OnHurt;
        health.OnDeath += OnDeath;
    }
    private void OnDestroy()
    {
        health.OnHurt -= OnHurt;
        health.OnDeath -= OnDeath;
    }
    protected abstract void OnHurt(DamageStruct damage);
    protected abstract void OnDeath(DamageStruct damage);
}
