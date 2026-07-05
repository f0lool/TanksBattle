using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIShopButtons : MonoBehaviour
{
    [SerializeField] private UIButtonText buy, upgrade;
    [SerializeField] private UIButton select;
    //private Vector3 defPos, size;
    private ShopDisplayInfo info;
    private Action<ShopDisplayInfo> onBuy;
    private Action<ShopDisplayInfo> onUpgrade;
    private Action<ShopDisplayInfo> onSelect;
    public UIButtonText Buy { get => buy;  }
    public UIButtonText Upgrade { get => upgrade; }
    public UIButton Select { get => select;  }

    public void Init(Action<ShopDisplayInfo> onBuy, Action<ShopDisplayInfo> onUpgrade, Action<ShopDisplayInfo> onSelect) {
        this.onBuy = onBuy;
        this.onUpgrade = onUpgrade;
        this.onSelect = onSelect;
        buy.AddListener(OnBuy);
        upgrade.AddListener(OnUpgrade);
        select.AddListener(OnSelect);
        //defPos = buy.transform.localPosition;
        //size = (buy.transform as RectTransform).rect.size;
    }



    public void SetData(ShopDisplayInfo info) {

        this.info = info;
        if (info.count == -1) {

         //   buy.transform.localPosition = upgrade.transform.localPosition = defPos;

            if (!info.isSold) {
                buy.gameObject.SetActive(true);
                upgrade.gameObject.SetActive(false);
                select.gameObject.SetActive(false);
                buy.UpdateText(info.cost.ToString());
                var enav = sc.pay.GetGold() >= info.cost;
               // buy.Interactable = enav;
                buy.SetColor(enav ? Color.white : Color.red);
            } else if (info.isSelected && info.stats != null) {
                buy.gameObject.SetActive(false);
                upgrade.gameObject.SetActive(!info.isMaxLevel);
                select.gameObject.SetActive(false);
                upgrade.UpdateText(info.upgCost.ToString());
                var enav = sc.pay.GetGold() >= info.upgCost;
                //upgrade.Interactable = enav;
                upgrade.SetColor(enav ? Color.white : Color.red);
            } else {
                buy.gameObject.SetActive(false);
                upgrade.gameObject.SetActive(false);
                select.gameObject.SetActive(true);
                select.Interactable = !info.isSelected;
            }
        } else {


            buy.UpdateText(info.cost.ToString());
            var enav1 = sc.pay.GetGold() >= info.cost;
           // buy.Interactable = enav1;
            buy.SetColor(enav1 ? Color.white : Color.red);

            buy.gameObject.SetActive(true);
            select.gameObject.SetActive(false);
            if (info.isMaxLevel) {

                upgrade.gameObject.SetActive(false);
                //buy.transform.localPosition = upgrade.transform.localPosition = defPos;
            } else if (info.stats != null) {


                upgrade.gameObject.SetActive(true);


                upgrade.UpdateText(info.upgCost.ToString());
                var enav2 = sc.pay.GetGold() >= info.upgCost;
              //  upgrade.Interactable = enav2;
                upgrade.SetColor(enav2 ? Color.white : Color.red);
            } else { upgrade.gameObject.SetActive(false); }




        }
    }

    private void OnSelect() {
        onSelect?.Invoke(info);
    }

    private void OnUpgrade() {
        onUpgrade?.Invoke(info);
    }

    private void OnBuy() {

        onBuy?.Invoke(info);
    }

}
