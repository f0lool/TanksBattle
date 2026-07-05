using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAmmo : UIText
{
    private Weapon weapon;
    public void SetWeapon(Weapon weapon)
    {
        this.weapon = weapon;
        SetText(weapon.Clip.ToString());
        this.weapon.OnClipChange += OnClipChange;
    }
    public void ClearTargets()
    {
        if(weapon != null)
        weapon.OnClipChange -= OnClipChange;
    }
    private void OnClipChange(int count)
    {
        SetText(count.ToString());
    }
}