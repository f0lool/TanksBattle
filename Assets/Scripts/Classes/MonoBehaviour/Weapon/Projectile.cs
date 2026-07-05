using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float damageScale = 1.25f;
    [SerializeField] private float fireTime = 0;
    [SerializeField] private float fireDamagePerSecond = 0;

    public float DamageScale {  get { return damageScale; } set { damageScale = value; } }
    public float FireTime { get { return fireTime; } set { fireTime = value; } }
    public float FireDamagePerSecond { get { return fireDamagePerSecond; } set { fireDamagePerSecond = value; } }
}
