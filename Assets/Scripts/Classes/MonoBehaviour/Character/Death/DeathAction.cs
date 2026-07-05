using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeathAction : MonoBehaviour
{
    [SerializeField] protected HealthComponent health;

    protected virtual void Start()
    {
        health.OnDeath += OnDeath;
    }
    private void OnDestroy()
    {
        health.OnDeath -= OnDeath;
    }
    protected abstract void OnDeath(DamageStruct damage);
}