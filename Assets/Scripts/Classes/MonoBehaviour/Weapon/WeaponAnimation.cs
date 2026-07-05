using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponAnimation : MonoBehaviour {
    [SerializeField] private Weapon weapon;
    [SerializeField] private Animation source;
    private void Awake() {
        weapon.OnShoot += OnShoot;
    }

    private void OnDestroy() {
        weapon.OnShoot -= OnShoot;

    }
    private void OnShoot() {
        source.Stop();
        source.Play();
    }
}