using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum HitType {
    none,
    solid,
    rigidbody,
    destructible,
}
public struct HitStruct {
    public HitType type;
    public Collider collider;
    public Rigidbody rigidbody;
    public IHealth destructible;
    public Vector3 origin, point, direction, normal;
    public HitStruct(Collider collider, Vector3 origin, Vector3 point, Vector3 direction, Vector3 normal) : this() {
        this.collider = collider;
        this.origin = origin;
        this.point = point;
        this.direction = direction;
        this.normal = normal;
        if (!DefineDestructible())
            if (!DefineRigidbody())
                type = HitType.solid;
    }
    public HitStruct(Vector3 origin, Vector3 point) : this() {
        this.origin = origin;
        this.point = point;
        this.direction = (point - origin).normalized;
        type = HitType.none;
    }
    private bool DefineDestructible() {
        destructible = collider.GetComponent<IHealth>();
        //if (destructible == null) {
        //    Debug.Log("DefineDestructible:nill  " + collider.name);
        //} else {
        //    Debug.Log("destructible.Invincible:" + destructible.Invincible + ",destructible.IsAlive:" + destructible.IsAlive);
        //}

        if (!object.Equals(destructible, null) && destructible.IsAlive && !destructible.Invincible) {
            type = HitType.destructible;
            return true;
        }
        return false;
    }
    private bool DefineRigidbody() {
        if (!object.Equals(collider.attachedRigidbody, null)) {
            rigidbody = collider.attachedRigidbody;
            if (!rigidbody.isKinematic) {
                type = HitType.rigidbody;
                return true;
            }
        }
        return false;
    }
}
public class WeaponSniper : MonoBehaviour {
    [SerializeField] private Transform attach;
    [SerializeField] private float damage = 10;
    [SerializeField] private float power = 10;
    [SerializeField] private float length = 100f;
    [SerializeField] LayerMask targetLayer;
    [SerializeField] private int clipBonus = 0;
    private int clip = 5;
    //[SerializeField] private Animator weaponAnimation;
    [SerializeField] private EffectDynamic effectMiss;
    [Space]
    [SerializeField] private string shootSound = "Shoot";
    [SerializeField] private string reloadSound = "Reload";
    [SerializeField] private WeaponModel model;
    [SerializeField] private Transform muzzlePoint;
    private HitStruct hitStruct;

    public int Clip => clip;
    public float Damage => damage;
    public float Power => power;
    //public WeaponModel Model => model;
    public Transform MuzzlePoint => muzzlePoint;

    public event System.Action OnShoot;
    public event System.Action<int> OnClipChange;
    public HitStruct GetHit() => hitStruct;

    private void Awake() {
        clip = 5 + clipBonus;
    }

    public void AttachModel(WeaponModel model) {
        if (this.model != null)
            RemoveModel();
        this.model = model;
        model.transform.SetParent(attach);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;

    }
    public void RemoveModel() {
        Destroy(model.gameObject);
        model = null;
    }
    public bool AppendDamage() {
        clip--;
        OnClipChange?.Invoke(clip);
        bool r = false;
        if (hitStruct.type == HitType.destructible) {
            hitStruct.destructible.Hurt(new DamageStruct(damage, power, hitStruct.origin, hitStruct.point, hitStruct.direction, hitStruct.normal));
            r = true;
        } else if (hitStruct.type == HitType.rigidbody) {
            hitStruct.rigidbody.AddForceAtPosition(hitStruct.direction * power, hitStruct.point, ForceMode.Impulse);
        } else if (hitStruct.type == HitType.solid) {
            PoolManager.Default.Pop(effectMiss, hitStruct.point, Quaternion.LookRotation(hitStruct.normal, Vector3.up));
        }

        OnShoot?.Invoke();
        return r;
    }

    public HitStruct Cast(Transform originTran, Vector3 target) {
        RaycastHit hit;
        Vector3 origin = originTran.position;
        Vector3 direction = (target - origin).normalized;
        if (Physics.Raycast(origin, direction, out hit, length, targetLayer, QueryTriggerInteraction.Ignore)) {
            hitStruct = new HitStruct(hit.collider, origin, hit.point, direction, hit.normal);
            return hitStruct;
        }
        hitStruct = new HitStruct();
        return hitStruct;
    }
    public void PlaySound() {
        SoundHolder.Default.PlayFromSoundPack(shootSound);
    }
    public void PlayReload() {
        model.Animator.CrossFade("Reload", 0.2f);
        SoundHolder.Default.PlayFromSoundPack(reloadSound);
    }
    public void PlaySequence() {
        if (gameObject.activeSelf)
            StartCoroutine(SoundSequence());
    }
    private IEnumerator SoundSequence() {
        SoundHolder.Default.PlayFromSoundPack(shootSound);
        yield return new WaitForSeconds(1f);
        SoundHolder.Default.PlayFromSoundPack(reloadSound);
    }
    public void Show() {
        model.Show();
    }
    public void Hide() {
        model.Hide();
    }
}
