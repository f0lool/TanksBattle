using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathRagdoll : DeathAction
{
    [SerializeField] protected CharacterModel model;
    [SerializeField] protected TankRagdoll ragdoll;
    protected override void OnDeath(DamageStruct damage)
    {
        health.gameObject.SetActive(false);
        Transform t = health.transform;
        //var r = Instantiate(ragdoll, t.parent);
        var r = PoolManager.Default.Pop(ragdoll, t.position, t.rotation) as TankRagdoll;
        //r.transform.SetParent
        r.Model.CopyFrom(model);
        r.AddForce(damage);

    }
}
