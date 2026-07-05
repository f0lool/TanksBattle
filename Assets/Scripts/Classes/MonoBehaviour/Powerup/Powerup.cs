using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Powerup : HealthComponent {

    [SerializeField] private PowerupType type;
    [SerializeField] private string sound = "Powerup";
  
    protected override void HandleDeath(DamageStruct damage) {
        
        gameObject.SetActive(false);
        SoundHolder.Default.PlayFromSoundPack(sound);
        PowerupDataHolder.Default.AddPowerup(type);
        IsAlive = true;
        //damage.
        //base.HandleDeath(damage);
    }
}
