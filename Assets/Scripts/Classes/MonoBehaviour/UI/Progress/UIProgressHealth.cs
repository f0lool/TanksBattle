using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIProgressHealth : UIProgressBar
{
    [SerializeField] private TextMeshProUGUI info;
    private float maxHealth;

    public void SetHealth(float health)
    {
        maxHealth = health;
        info.SetText($"{(Percent * maxHealth).ToString("F0")}/{maxHealth.ToString("F0")}");

    }
    public override float Percent 
    { 
        get => base.Percent; 
        set 
        {
            if (ProgressImage.fillAmount != value)
            {
                base.Percent = value;

                var h = maxHealth * Percent;
                info.SetText($"{h.ToString("F0")}/{maxHealth.ToString("F0")}");
            }
        }
    }
}
