using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIShopTab : MonoBehaviour {
    [SerializeField] private UIShopTabHolder[] holders;



    public event System.Action<int> OnSelect;


    public void Init() {
        for (int i = 0; i < holders.Length; i++) {
            
            var h = holders[i];
            h.Init(i, i == 0);
            h.OnSelect += OnSelected;
        }

    }
    public void SetInteractable(bool inter) {

        for (int i = 0; i < holders.Length; i++) {
            holders[i].Interactable = inter;
        }
    }
    public void Select(int v) {

        OnSelected(v);
    }

    private void OnDestroy() {
        for (int i = 0; i < holders.Length; i++) {
            holders[i].OnSelect -= OnSelected;
        }
    }
    private void OnSelected(int obj) {
        for (int i = 0; i < holders.Length; i++) {

            var h = holders[i];
            if(i != obj)
                h.Deselect();
            
        }
        OnSelect?.Invoke(obj);
    }
}
