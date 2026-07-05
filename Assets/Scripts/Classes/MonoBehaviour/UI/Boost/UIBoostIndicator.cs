using SC;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIBoostIndicator : UIHint
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text hintDesc;


    public bool UpdateData() {
        hint.gameObject.SetActive(false);
        var boost = BoostDataHolder.Default.GetBoost();
        if (boost != null) {
            gameObject.SetActive(true);
            icon.sprite = boost.icon;
            hintDesc.SetText(sc.language.Get(boost.desc));
            return true;
        } else {
            gameObject.SetActive(false);
            return false;
        }
    }
}
