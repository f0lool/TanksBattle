using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathHide : DeathAction
{
	    [SerializeField] private Collider coll;
    [SerializeField] private GameObject model;
    protected override void OnDeath(DamageStruct damage)
    {
		        coll.enabled = false;
        model.SetActive(false);
    }
}
