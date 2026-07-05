using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterStats : MonoBehaviour
{
    [SerializeField] private Text nameStat;
    [SerializeField] private Image next;
    [SerializeField] private UIText stat;
    [SerializeField] private UIText upgrade;


    public void Set(ShopDisplayStatInfo info) {

        nameStat.text = (SC.sc.language.Get(info.name));

        stat.SetText(info.current.ToString("F1"));

        if (info.current != info.next) {
            upgrade.SetText(info.next.ToString("F1"));
            upgrade.enabled = true;
            next.enabled = true;
        } else {
            upgrade.enabled = false;
            next.enabled = false;

        }
    }
    public void SetStat(string text)
    {
        stat.SetText(text);
    }
    public void SetUpgrade(string text)
    {
        upgrade.gameObject.SetActive(true);
        upgrade.SetText(text);
    }
    public void HideUpgrade()
    {
        upgrade.gameObject.SetActive(false);
    }
}
