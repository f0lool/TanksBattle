using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : HealthComponent
{
    [SerializeField] private float rewardScale = 1f;
    [SerializeField] private CharacterModel model;
    [SerializeField] private Movement movement;
    [SerializeField] private Weapon weapon;

    public float RewardScale => rewardScale;
    private void OnDisable()
    {
        Movement.enabled = false;
    }
    public CharacterModel Model => model;
    public Movement Movement => movement;

    public Weapon Weapon => weapon;


    public override bool LastHit { get => base.LastHit; set { base.LastHit = value; Movement.enabled = !value; } }

    // public CharacterAI AI => characterAI;
    //public PathFollower PathFollower => pathFollower;
    //public void AttachModel(CharacterModel model)
    //{
    //    if (model != this.model)
    //    {
    //        var tmp = this.model;
    //        model.transform.SetParent(transform);
    //        model.transform.localPosition = Vector3.zero;
    //        model.transform.localRotation = Quaternion.identity;
    //        Transform o;
    //        if (model.TryGetPart(out o, movement.Orientation.Part))
    //            movement.Orientation.SetOrigin(o);
    //        this.model = model;
    //        if (model != null)
    //            Destroy(model);
    //    }
    //}
    protected override void HandleDeath(DamageStruct damage)
    {
        base.HandleDeath(damage);
        movement.Stop();
        movement.Orientation.Stop();
        movement.Orientation.enabled = false;
    }
}
