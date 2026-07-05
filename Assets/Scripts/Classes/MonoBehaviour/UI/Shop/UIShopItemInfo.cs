using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopItemInfo : MonoBehaviour
{
    [SerializeField] private UIText level;
    [SerializeField] private TMP_Text itemName,itemDesc;
    [SerializeField] private Text count;
    [SerializeField] private UICharacterStats[] stats;

    public void SetData(ShopDisplayInfo info) {
        itemName.SetText(info.name);
        itemDesc.SetText(info.desc);
        if (info.count >= 0) {
            count.enabled = true;
            count.text = 'x' + info.count.ToString();
        } else
            count.enabled = false;
        if (info.level == 0) {
            level.gameObject.SetActive(false);

        } else {
            level.gameObject.SetActive(true);
            level.SetText(info.level.ToString());

        }
        var data = info.stats;
        int i = 0;
        if(data != null)
            for (; i < stats.Length && i < data.Count; i++) {
                var s = stats[i];
                var d = data[i];
                s.gameObject.SetActive(true);
                s.Set(d);
            }
        for (; i < stats.Length; i++) {
            stats[i].gameObject.SetActive(false);
        }
    }
}
