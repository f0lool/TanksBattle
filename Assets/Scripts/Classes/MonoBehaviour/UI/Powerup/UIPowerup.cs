using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPowerup : UIElement
{
    [SerializeField] private Transform root;
    [SerializeField] private UIPowerupHolder prefab;
    [SerializeField] private GameObject hint;
    [SerializeField] private TMP_Text hintText;
    private List<UIPowerupHolder> holders = new List<UIPowerupHolder>();
    public void UpdateData(List<PowerupDataHolder.PowerupActive> infos) {
        int i = 0;
        for (; i < infos.Count && i < holders.Count; i++) {
            var r = infos[i];
            var holder = holders[i];
            var powerup = PowerupDataHolder.Default.Get(r.type);
            holder.SetData(powerup.icon, powerup.type, r.count);
            holder.gameObject.SetActive(true);
        }
        for (; i < infos.Count; i++) {
            var r = infos[i];
            var holder = Instantiate(prefab, root);
            var powerup = PowerupDataHolder.Default.Get(r.type);
            holder.SetData(powerup.icon, powerup.type, r.count);
            holder.OnSelect += OnSelect;
            holders.Add(holder);
            holder.gameObject.SetActive(true);
        }
        for (; i < holders.Count; i++) {
            var holder = holders[i];
            holder.gameObject.SetActive(false);
        }
    }
    private void OnDestroy() {
        for (int i = 0; i < holders.Count; i++) {
            holders[i].OnSelect -= OnSelect;
        }
    }

    private void OnSelect(PowerupType type) {
        hint.gameObject.SetActive(!hint.gameObject.activeSelf);
        var powerup = PowerupDataHolder.Default.Get(type);
        hintText.SetText(SC.sc.language.Get(powerup.desc));
    }
    public void HideHint() {
        hint.gameObject.SetActive(false);
    }
}
