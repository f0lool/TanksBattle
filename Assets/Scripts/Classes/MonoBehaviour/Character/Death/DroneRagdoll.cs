using UnityEngine;

public class DroneRagdoll : PoolObject {
    [SerializeField] private Rigidbody[] parts;

    public override void Push() {
        foreach (var part in parts) {
            part.velocity = part.angularVelocity = Vector3.zero;
        }
    }
    public void AddForce(DamageStruct damage) {
        
        foreach (var part in parts) {
            part.AddForce((damage.direction + Vector3.up * 0.5f) * damage.power * Random.Range(0.5f, 1.5f), ForceMode.Impulse);
            part.AddTorque((Random.insideUnitSphere) * damage.power * Random.Range(0.5f, 1.5f), ForceMode.Impulse);
        }
    }
}
