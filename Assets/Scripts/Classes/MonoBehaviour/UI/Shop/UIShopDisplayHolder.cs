using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIShopDisplayHolder : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private RawImage raw;
    private int id;

    public int Id { get => id; protected set => id = value; }

    //private bool isSelected;
    //public event System.Action<int> OnSelect;
    //public bool IsSelected { get => isSelected; protected set => isSelected = value; }

    public void SetColor(bool isSold, bool isSelected) {
       image.color = raw.color = isSold ? (isSelected ? Color.white : Color.gray) : Color.black;
    }
    public void Set(int localId, ShopDisplayInfo info) {

        this.Id = info.id;
        if (info.icon != null) {
            Set(info.icon);
            image.transform.localScale = Vector3.one * info.uiScale;
        } else if (info.prefab != null) {
            Set(localId, Instantiate(info.prefab), info.view);
        }
        SetColor(info.isSold, info.isSelected);
    }
    public void Set(Sprite icon) {
        image.enabled = true;
        raw.enabled = false;
        image.sprite = icon;
    }
    public void Set(int localId,GameObject obj, CameraRenderer.ViewData view) {
        image.enabled = false;
        raw.enabled = true;
        RendererSystem.Default[localId].SetModel(obj.transform, view);
    }
}
