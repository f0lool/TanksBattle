using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWeaponInfo : MonoBehaviour {
    [SerializeField] private Image icon,infi;
    [SerializeField] private TMP_Text info;

    public void SetData(ProjectileDataHolder.ProjectileSlot currentProjectile) {
        icon.sprite = currentProjectile.icon;
        info.color = Color.white;
        if (currentProjectile.infinity) {
            info.enabled = false;
            infi.enabled = true;
        } else {
            info.enabled = true;
            infi.enabled = false;
            info.SetText('x' + currentProjectile.Count.ToString());
            if (currentProjectile.Count == 0)
                info.color = Color.red;
        }

    }
}
