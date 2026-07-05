using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPowerupHolder : MonoBehaviour, IPointerClickHandler
{
    private PowerupType type;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text text;
    public System.Action<PowerupType> OnSelect;
    public void SetData(Sprite icon,PowerupType type, int count) {
        this.icon.sprite = icon;
        this.type = type;
        text.SetText('x' + count.ToString());
    }
    public void OnPointerClick(PointerEventData eventData) {
        OnSelect?.Invoke(type);
    }
}
