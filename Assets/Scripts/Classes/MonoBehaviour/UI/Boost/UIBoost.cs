using SC;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIBoost : UIElement
{
    [SerializeField] private TMP_Text header;
    [SerializeField] private Transform root;
    [SerializeField] private UIBoostHolder prefab;
    [SerializeField] private string butSound,headerEmpty,headerSold;
    [SerializeField] private UIButton exitButton;
    private List<UIBoostHolder> holders = new List<UIBoostHolder>();
    public int Count => holders.Count;
    public UIBoostHolder Get(int id) => holders[id];
    private void Awake() {
        exitButton.AddListener(OnExitClick);
    }
    public void Init() {
       
        InitHolders(BoostDataHolder.Default.GetRandom(GameData.Default.uiBoostCount));
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
        for (int i = 0; i < holders.Count; i++) {
            var h = holders[i];
            h.UpdateData();
        }
        if(BoostDataHolder.Default.Selected == null)
            header.SetText(sc.language.Get(headerEmpty));
        else
            header.SetText(sc.language.Get(headerSold));

    }

    private void InitHolders(BoostDataHolder.BoostSlot[] slots) {
        int i = 0;
        for (; i < slots.Length && i < holders.Count; i++) {
            holders[i].SetData(slots[i]);
        }
        for (; i < slots.Length; i++) {
            var holder = Instantiate(prefab, root);
            holder.Init();
            holder.SetData(slots[i]);
            holder.OnGold += OnBoostGold;
            holder.OnAd += OnBoostAd;
            holders.Add(holder);
        }
        for (; i < holders.Count; i++) {
            holders[i].gameObject.SetActive(false);
        }
    }
    private void OnDestroy() {
        for (int i = 0; i < holders.Count; i++) {
            var holder = holders[i];
            holder.OnGold -= OnBoostGold;
            holder.OnAd -= OnBoostAd;
        }
    }
    private void OnBoostAd(UIBoostHolder holder) {
        BoostDataHolder.Default.Select(holder.Boost);
        SoundHolder.Default.PlayFromSoundPack(butSound);
        Hide();
    }
    private void OnBoostGold(UIBoostHolder holder) {
        bool isSuccess = sc.pay.ReduceGold(holder.Boost.cost, true, sc.pay.EventType.Other);
        if (isSuccess) {
            BoostDataHolder.Default.Select(holder.Boost);
            SoundHolder.Default.PlayFromSoundPack(butSound);
            Hide();
        }
    }
    private void OnExitClick() {
        Hide();

    }

    public void SetFree() {
        for (int i = 0; i < holders.Count; i++) {
            var h = holders[i];
            h.SetFree();
        }
    }
}
