using UnityEngine;

public class BarricadeDeath : DeathAction
{
    [SerializeField] private BarricadeRagdoll ragdoll;
    protected override void OnDeath(DamageStruct damage) {
        health.gameObject.SetActive(false);
        Transform t = health.transform;
        //var r = Instantiate(ragdoll, t.parent);
        var r = PoolManager.Default.Pop(ragdoll, t.position, t.rotation) as BarricadeRagdoll;
        //r.transform.SetParent
        r.AddForce(damage);
    }
}
