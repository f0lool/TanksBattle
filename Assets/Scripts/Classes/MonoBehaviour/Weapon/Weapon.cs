using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{

    [SerializeField] private float damage = 10f;
    [SerializeField] private float power = 10f;
    [SerializeField] private int maxClip = 1;
    [SerializeField] private int clip;
    [SerializeField] protected float fireRate = 5f;
    private float timeToShoot, nextShoot;
    [SerializeField] private float length = 1000f;
    [SerializeField] LayerMask targetLayer;
    private bool inReload;
    [SerializeField] private float reloadTime = 0.5f;
    private float nextReload;
    private float reloadScale = 1f, damageScale = 1f;
    [SerializeField] private Transform muzzlePoint;
    private HitStruct hit;
    public int Clip { get => clip; set { if (clip != value) { clip = value; OnClipChange?.Invoke(clip); } } }
    public Transform MuzzlePoint => muzzlePoint;
    public float Damage { get => damage* damageScale; set => damage = value; }
    public float DamageScale { get => damageScale; set => damageScale = value; }

    public bool InReload => inReload;
    public float ReloadScale { get => reloadScale; set => reloadScale = value;  }
    public float ReloadTimeLeft => nextReload - Time.time;
    public float ReloadTime { get => reloadTime; set => reloadTime = value; }
    public float ReloadPercent => Mathf.Clamp01((nextReload - Time.time)/ reloadTime);
    public float Length => length;

    public ProjectileDataHolder.ProjectileSlot currentProjectile;

    public event System.Action OnShoot;
    public event System.Action<HitStruct,DamageStruct,bool> OnHit;
    public event System.Action<HitStruct>OnMiss;
    public event System.Action<bool> OnReloadChange;
    public event System.Action<int> OnClipChange;

    protected virtual void Awake()
    {
        Clip = maxClip;
        timeToShoot = 1.0f / fireRate;
    }
    public HitType GetHitType() => hit.type;
    public HitStruct GetHit() => hit;
    public void SetMaxClip()
    {
        Clip = maxClip;
    }
    public bool Shoot(Vector3 from, Vector3 to)
    {
        if (CanShoot())
        {
            if(Clip != -1)
            Clip--;
            nextShoot = Time.time + timeToShoot;
            HandleResult(Cast(from,to));
            OnShoot?.Invoke();
            return true;
        }
        return false;
    }
    public bool ShootDirect(HealthComponent health,Vector3 from,Vector3 to)
    {
        if (CanShoot())
        {
            if (Clip != -1)
                Clip--;
            nextShoot = Time.time + timeToShoot;
            var dir = (to - from).normalized;
            health.Hurt(new DamageStruct(damage, power, from, to, dir, -dir));
            hit = new HitStruct(from, to);
            OnShoot?.Invoke();
            return true;
        }
        return false;
    }
    public bool ShootSimulate()
    {
       if (CanShoot())
        {
            if (Clip != -1)
                Clip--;
            nextShoot = Time.time + timeToShoot;
            OnShoot?.Invoke();
            return true;
        }
       return false;
    }
    public bool CanShoot()
    {
        bool cc = clip > 0 || clip == -1;
        bool fc = Time.time >= nextShoot;
        return cc && fc && !inReload;
    }

    public HitStruct Cast(Vector3 from, Vector3 to)
    {
        RaycastHit hit;
        Vector3 direction = (to - from).normalized;
        if (Physics.Raycast(from, direction, out hit, length, targetLayer, QueryTriggerInteraction.Ignore))
        {
            this.hit = new HitStruct(hit.collider, from, hit.point, direction, hit.normal);
            return this.hit;
        }
        this.hit = new HitStruct(from, to);
        return this.hit;
    }


    public void HandleResult(HitStruct hitStruct)
    {
        if (hitStruct.type != HitType.none)
        {
            bool isKill = false;

            var projectileDamageScale = 1.0f;

            if(currentProjectile != null) {
                projectileDamageScale = currentProjectile.projectile.DamageScale;
            }

            var d = new DamageStruct(Damage * projectileDamageScale, power, hitStruct.origin, hitStruct.point, hitStruct.direction, hitStruct.normal);
            if (hitStruct.type == HitType.destructible)
            {
                if(currentProjectile == ProjectileDataHolder.Default[1]) {
                    isKill = hitStruct.destructible.FireHurt(d);
                } else if(currentProjectile == ProjectileDataHolder.Default[0]) {
                    isKill = hitStruct.destructible.PiercingHurt(d);
                }
                else {
                    isKill = hitStruct.destructible.Hurt(d);
                }
            }
            else if (hitStruct.type == HitType.rigidbody)
            {
                hitStruct.rigidbody.AddForceAtPosition(hitStruct.direction * power, hitStruct.point, ForceMode.Impulse);
            }
            //else if (hitStruct.type == HitType.solid)
            //{
            //    //PoolManager.Default.Pop(effectMiss, hitStruct.point, Quaternion.LookRotation(hitStruct.normal, Vector3.up));
            //}
            OnHit?.Invoke(hitStruct,d, isKill);
        } else {
            OnMiss?.Invoke(hitStruct);
        }
    }
    public void ReloadDirect()
    {
        Clip = maxClip;
        inReload = false;
        enabled = false;
        OnReloadChange?.Invoke(false);
    }
    public void Reload()
    {
        if (!inReload)
        {
            enabled = true;
            nextReload =Time.time + reloadTime * reloadScale;
            inReload = true;
            OnReloadChange?.Invoke(true);
        }
    }
    public void StopReload()
    {
        inReload = false;
        OnReloadChange?.Invoke(false);
    }
    private void LateUpdate()
    {
        if (inReload)
        {
            if(Time.time >= nextReload)
            {
                Clip = maxClip;
                inReload = false;
                enabled = false;
                OnReloadChange?.Invoke(false);
            }
        }
        else
            enabled = false;
    }
}
