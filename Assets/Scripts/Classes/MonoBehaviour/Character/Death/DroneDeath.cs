using UnityEngine;

public class DroneDeath : DeathAction 
{
    [SerializeField] private DroneRagdoll ragdoll;
    protected override void OnDeath(DamageStruct damage) {
        health.gameObject.SetActive(false);
        Transform t = health.transform;
        //var r = Instantiate(ragdoll, t.parent);
        var r = PoolManager.Default.Pop(ragdoll, t.position, t.rotation) as DroneRagdoll;
        //r.transform.SetParent
        r.AddForce(damage);
    }
}
