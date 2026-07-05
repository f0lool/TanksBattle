using SC;
using SCParam;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBoostHolder : MonoBehaviour
{
    [SerializeField] private UIButton buttonGold,buttonAd;
    [SerializeField] private Image icon;
    [SerializeField] private Text info, info_desc, ad;
    [SerializeField] private UIText cost;
    [SerializeField] private UIHint hint;
    [SerializeField] private UITip tip;
    [SerializeField] private Image adIcon;
    [SerializeField] private GameObject acquired;
    private BoostDataHolder.BoostSlot boost;

    public BoostDataHolder.BoostSlot Boost => boost;
    public System.Action<UIBoostHolder> OnGold, OnAd;
    private BoostType type;
    private bool isFree;

    public UIButton Button => buttonGold;
    public void Init() {
        ad.text = (sc.language.Get(ad.text));
    }
    public void UpdateData() {
        if(boost != null && !isFree) 
         SetData(boost);
    }
    public void SetData(BoostDataHolder.BoostSlot boost) {

        buttonGold.RemoveAllListeners();
        buttonAd.RemoveAllListeners();
        hint.HideHint();
        buttonGold.RemoveAllListeners();
        buttonAd.RemoveAllListeners();
        buttonGold.Interactable = true;
        buttonAd.Interactable = true;
        this.boost = boost;
        adIcon.enabled = true;
        info.text = (sc.language.Get(boost.name));
        info_desc.text = (sc.language.Get(boost.desc));
        icon.sprite = boost.icon;
        type = boost.type;
        cost.SetText(boost.cost.ToString());
        cost.color =  Color.white ;

        var sold = BoostDataHolder.Default.Selected == boost;

        if (sold) {
            buttonGold.gameObject.SetActive(false);
            buttonAd.gameObject.SetActive(false);
            acquired.gameObject.SetActive(true);
            isFree = false;
            return;
        } else {
            acquired.gameObject.SetActive(false);
        }


        if (isFree) {
            adIcon.enabled = false;
            cost.color = Color.white;
            buttonGold.gameObject.SetActive(false);
            buttonAd.gameObject.SetActive(true);
            return;
        }

        var en = sc.pay.GetGold() >= boost.cost;
        tip.gameObject.SetActive(en);
        if (en) {
            buttonGold.gameObject.SetActive(true);
            buttonAd.gameObject.SetActive(false);
            buttonGold.AddListener(OnClick);
        } else
        if (sc.ad.IsVideoReady()) {
            sc.mobClick.Event("BoostFreeVideoWatch", "VideoReady");
            buttonGold.gameObject.SetActive(false);
            buttonAd.gameObject.SetActive(true);
            buttonAd.AddListener(OnClick);
        } else {
            sc.mobClick.Event("BoostFreeVideoWatch", "VideoNotReady");
            buttonGold.gameObject.SetActive(true);
            buttonAd.gameObject.SetActive(false);
            buttonGold.Interactable = false;
            cost.color = Color.red;

        }
    }
    private void OnClick() {

        hint.HideHint();

        if (isFree) {
            OnAd?.Invoke(this);
            isFree = false;
            return;
        }


        var en = sc.pay.GetGold() >= boost.cost;
        if(en)
        OnGold?.Invoke(this);
        else {
            sc.mobClick.Event("BoostFreeVideoWatch", "VideoWatchBegin");
            List<RewardShowTable> lReward = new List<RewardShowTable>
            {
                new RewardShowTable("boost", 1, "", boost.name)
            };
            buttonAd.Interactable = false;
            sc.ad.ShowVideoAdIncludeTip(fVideoCompletedCallback, null, lReward);
            void fVideoCompletedCallback(string type) {
                buttonAd.Interactable = true;
                if (type == sc.ad.EventType.Success) {
                    OnAd?.Invoke(this);
                    sc.mobClick.Event("BoostFreeVideoWatch", "VideoCompleted");
                    sc.sdk.common.AddPluginVedioCount();
                   sc.mobClick.Event("GainBoost", sc.package.GetCurrentPluginName());
                    sc.mobClick.OnVideoAD(sc.mobClick.EventType.VideoAD.ItemShop.ToString());
                    sc.ad.ShowMoreVideoRewards_Item("boost", 1);
                    
                } else if (type == sc.ad.EventType.NoFinished) {
                    sc.mobClick.Event("BoostFreeVideoWatch", "VideoEndNoCompleted");
                } else if (type == sc.ad.EventType.NoEnoughMemory) {
                    sc.mobClick.Event("ShopFreeVideoWatch", "LowMemorryShowVideoFail");
                    sc.ui.Tip("RannotadsText");
                } else if (!(type == sc.ad.EventType.Cancel)) {
                }
            }
        }


    }


    private void OnDestroy() {
    }
    public void SetFree() {
        buttonGold.RemoveAllListeners();
        buttonAd.RemoveAllListeners();
        isFree = true;
        adIcon.enabled = false;
        cost.color = Color.white;
        buttonGold.gameObject.SetActive(false);
        buttonAd.gameObject.SetActive(true);
        buttonAd.AddListener(OnClick);
    }

    public void ClearFree() {
        //buttonGold.RemoveAllListeners();
        //buttonAd.RemoveAllListeners();
        //isFree = false;
    }
}
