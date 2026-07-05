using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShootEffect : MonoBehaviour
{
    [SerializeField] private Character character;
    [SerializeField] private ParticleSystem effect;
    private bool hasShoot,hasVisible;
    private void Start()
    {
        character.Weapon.OnShoot += OnShoot;
        character.Model.OnVisibilityChange += OnVisibilityChange;
        enabled = false;
    }
    private void OnDestroy()
    {
        character.Weapon.OnShoot -= OnShoot;
        character.Model.OnVisibilityChange -= OnVisibilityChange;
    }
    private void OnShoot()
    {
       enabled = hasShoot = true;
    }
    private void OnVisibilityChange(bool visible)
    {
        hasVisible = visible;
        if (!visible)
        {
            effect.Stop();
            effect.Clear();

        }
    }
    private void LateUpdate()
    {
        if (hasShoot && hasVisible)
        {
            
            effect.Play();
            hasShoot = enabled = false;
        }
    }
}
