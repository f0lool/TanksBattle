using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class CharacterHealthBar : MonoBehaviour
{
    [SerializeField] private HealthComponent health;
    [SerializeField] private SpriteRenderer bar;
    [SerializeField] private TMP_Text info;
    [SerializeField] private Renderer icon;
    [SerializeField] private Renderer[] graphic;
    [SerializeField] private bool usePercent;
    private Vector3 healthBarSize;
    private Color defaultColor;
    public Renderer Icon => icon;
    private void Awake()
    {
        bar.transform.localPosition = Vector3.zero;
        health.OnDeath += OnDeath;
        health.OnHurt += OnHurt;
        health.OnInvincibleChange += OnInvincibleChange;
        healthBarSize = bar.size;
        for (int i = 0; i < graphic.Length; i++)
            graphic[i].enabled = false;
        defaultColor = bar.color;
    }


    private void OnDestroy()
    {
        health.OnDeath -= OnDeath;
        health.OnHurt -= OnHurt;
        health.OnInvincibleChange -= OnInvincibleChange;
    }
    private void OnInvincibleChange(bool obj) {
       bar.color = obj ? Color.gray : defaultColor;
    }

    private void OnHurt(DamageStruct ds)
    {
        for (int i = 0; i < graphic.Length; i++)
            graphic[i].enabled = true;
        icon.enabled = false;
        UpdateBar();
    }
    private void OnDeath(DamageStruct ds)
    {
        gameObject.SetActive(false);
    }
    private void UpdateBar()
    {
        float percent = health.Percent;
        Vector3 size = healthBarSize;
        size.x *= percent;
        Vector3 pos = Vector3.right * bar.transform.localScale.x * (healthBarSize.x - size.x) * 0.5f;
        bar.size = size;
        bar.transform.localPosition = pos;
        //if(usePercent)
        //    info.SetText($"{((health.Health / health.MaxHealth)*100f).ToString("F0")}%");
        //else
            info.SetText($"{health.Health.ToString("F0")}/{health.MaxHealth.ToString("F0")}");
    }
}
