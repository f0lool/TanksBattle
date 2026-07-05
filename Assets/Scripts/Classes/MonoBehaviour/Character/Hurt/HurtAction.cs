using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HurtAction : MonoBehaviour
{
    [SerializeField] protected HealthComponent health;

    protected virtual void Start()
    {
        health.OnHurt += OnHurt;
    }
    private void OnDestroy()
    {
        health.OnHurt -= OnHurt;
    }
    protected abstract void OnHurt(DamageStruct damage);
}
