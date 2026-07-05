using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHealth
{
    bool IsAlive { get; }
    bool LastHit { get; set; }
    bool Invincible { get; set; }
    public float Health { get; }
    public float DamageScale { get; }
    bool Hurt(DamageStruct damage);
    bool PiercingHurt(DamageStruct damage);
    bool FireHurt(DamageStruct damage);
    Color Color { get; }
    void Resurrect();
}
public struct DamageStruct
{
    public float amount;
    public float power;
    public Vector3 origin;
    public Vector3 point;
    public Vector3 direction;
    public Vector3 normal;
	public Color color;
    public bool critical;
    public float scale;
    public float delta;
    public DamageStruct(float amount)
    {
        this.amount = amount;
        this.power = amount;
        this.origin = Vector3.zero;
        this.point = Vector3.zero;
        this.direction = Vector3.forward;
        this.normal = Vector3.back;
		color = Color.white;
        critical = false;
        scale = 1f;
        delta = 0f;
    }
    public DamageStruct(float amount, float power, Vector3 origin, Vector3 point, Vector3 direction, Vector3 normal)
    {
        this.amount = amount;
        this.power = power;
        this.origin = origin;
        this.point = point;
        this.direction = direction;
        this.normal = normal;
		color = Color.white;
        critical = false;
        scale = 1f;
        delta = 0f;
    }
    public DamageStruct(WeaponSniper weapon, Transform target)
    {
        amount = weapon.Damage;
        power = weapon.Power;
        origin = weapon.transform.position;
        point = target.position;
        direction = (point - origin).normalized;
        normal = -direction;
		color = Color.white;
        critical = false;
        scale = 1f;
        delta = 0f;
    }

    
}

public class HealthComponent : MonoBehaviour, IHealth
{
    private bool isAlive = true;
    [SerializeField] private bool invincible = false;
    [SerializeField,Min(1f)] private float maxHealth = 100f;
    [SerializeField] private GameObject effectPrefabFire;
    [SerializeField] private ParticleSystem effectPiercieng;
    public System.Func<float, float, float, float> healthInject;
    public event System.Action<bool> OnInvincibleChange;
    private float health;
    private float percent;
    private bool lastHit;
    private bool isFire;
    public bool IsAlive {get => isAlive; protected set => isAlive = value; }
    public float Health {
        get => health;
        set {
            bool isDamage = health > value;
            health = Mathf.Min( value,maxHealth);
            percent = health / maxHealth;
            if(isDamage)
                OnHurt?.Invoke(new DamageStruct());
            else
                OnHeal?.Invoke();
        }
    }
    public float DamageScale => 1f;
    public virtual bool  LastHit  { get => lastHit; set => lastHit = value; }
    public float MaxHealth { get => maxHealth; set { maxHealth = health = value; percent = 1; } }
    public float Percent => percent;
    public bool Invincible { get => invincible; set { if (invincible != value) { invincible = value; OnInvincibleChange?.Invoke(value); } } }
    public Color Color => new Color();

    public System.Action<DamageStruct> OnDeath;
    public System.Action<DamageStruct> OnHurt;
    public System.Action OnResurrect, OnHeal;

    private void Start() {
        if (health == 0) {
            health = maxHealth;
            percent = 1f;
        }
    }

    public bool Hurt(DamageStruct damage)
    {
        if (isAlive && !invincible)
        {
            var last = health;
            if (healthInject != null)
                health = healthInject(health, maxHealth, damage.amount * damage.scale);
            else
                health -= damage.amount * damage.scale;
            percent = health / maxHealth;

            damage.delta = last - health;

            if (isAlive = health > 0f)
            {
                HandleHurt(damage);
                return true;
            }
            else
            {
                HandleDeath(damage);
                return true;
            }
        }
        else
            return false;
    }

    public bool PiercingHurt(DamageStruct damage) {
        effectPiercieng.Play();
        if (isAlive && !invincible) {
            var last = health;
            if (healthInject != null)
                health = healthInject(health, maxHealth, damage.amount * damage.scale);
            else
                health -= damage.amount * damage.scale; percent = health / maxHealth;


            damage.delta = last - health;

            if (isAlive = health > 0f) {
                
                HandleHurt(damage);
                return true;
            } else {
                
                HandleDeath(damage);
                return true;
            }
        } else
            return false;
    }

    private IEnumerator FireHurt(int seconds, DamageStruct damage) {
        var fire = Instantiate(effectPrefabFire, transform);
        fire.transform.localPosition = new Vector3(0, 2, 0);
        for (int i = 0; i < seconds; i++)
        {
            yield return new WaitForSeconds(1.0f);
            if(isAlive && !invincible) {
                if (healthInject != null)
                    health = healthInject(health, maxHealth, damage.amount * damage.scale);
                else
                    health -= damage.amount * damage.scale;
                percent = health / maxHealth;
                
                if (isAlive = health > 0f) {
                    HandleHurt(damage);
                } else {
                    HandleDeath(damage);
                }
            } else {
                yield break;
            }
            
        }
        fire.GetComponent<ParticleSystem>().Stop();
        Destroy(fire,10);
    }

    public bool FireHurt(DamageStruct damage) {
        var d = new DamageStruct(ProjectileDataHolder.Default[1].projectile.FireDamagePerSecond);
        if (isAlive && !invincible) {
            var last = health;
            if (healthInject != null)
                health = healthInject(health, maxHealth, damage.amount * damage.scale);
            else
                health -= damage.amount * damage.scale;
            percent = health / maxHealth;
            damage.delta = last - health;
            if (isAlive = health > 0f) {
                HandleHurt(damage);
                StartCoroutine(FireHurt((int)ProjectileDataHolder.Default[1].projectile.FireTime, d));
                return true;
            } else {
                HandleDeath(damage);
                return true;
            }
        } else
            return false;
    }

    public void Resurrect()
    {
        if (!isAlive)
        {
            health = maxHealth;
            isAlive = true;
            OnResurrect?.Invoke();
        }
    }
    public void Kill() {
        Hurt(new DamageStruct(maxHealth,100,transform.position,transform.position,Vector3.down,Vector3.up));
    }
    protected virtual void HandleDeath(DamageStruct damage)
    {
        OnDeath?.Invoke(damage);
    }
    protected virtual void HandleHurt(DamageStruct damage)
    {
        OnHurt?.Invoke(damage);
    }
}
