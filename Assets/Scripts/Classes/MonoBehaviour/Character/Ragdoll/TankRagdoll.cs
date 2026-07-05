using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class TankRagdoll : PoolObject
{
    [SerializeField] private CharacterModel model;
    [SerializeField] private Rigidbody tower,body;

    public override void Push()
    {
        body.velocity = body.angularVelocity = Vector3.zero;
        if (tower != null)
            tower.velocity = tower.angularVelocity = Vector3.zero;
        model.SetDefault();
    }
    public CharacterModel Model => model;
    public void SetVelocity(Vector3 velocity) {
        body.velocity = velocity;
        if (tower != null) {
            tower.velocity = velocity;
        }
    }
    public void AddForce(DamageStruct damage) {
        body.AddForce((damage.direction + Vector3.up * 0.5f) * damage.power * Random.Range(0.5f, 1.5f), ForceMode.Impulse);
        body.AddTorque((Random.insideUnitSphere) * damage.power * Random.Range(0.5f, 1.5f), ForceMode.Impulse);

        if (tower != null) {
            tower.AddForce(Vector3.up * damage.power * 1.5f * Random.Range(0.5f, 1.5f), ForceMode.Impulse);
            tower.AddTorque(Random.insideUnitSphere * damage.power * Random.Range(0.5f, 1.5f), ForceMode.Impulse);
        }
    }
}
