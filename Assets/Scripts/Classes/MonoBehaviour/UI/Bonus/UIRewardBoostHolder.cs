using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRewardBoostHolder : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Text text;

    public void SetData(Sprite icon, int count) {
        this.icon.sprite = icon;
        text.text = count.ToString();
    }
}
