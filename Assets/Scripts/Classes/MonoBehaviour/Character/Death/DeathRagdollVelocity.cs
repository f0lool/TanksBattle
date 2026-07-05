using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathRagdollVelocity : DeathRagdoll
{
    [SerializeField] private Rigidbody body;
    protected override void OnDeath(DamageStruct damage) {

        Transform t = health.transform;
        var r = PoolManager.Default.Pop(ragdoll, t.position, t.rotation) as TankRagdoll;
        r.Model.CopyFrom(model);
        r.SetVelocity(body.velocity*2);
        r.AddForce(damage);
        health.gameObject.SetActive(false);
    }
}
