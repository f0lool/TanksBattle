using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PVPNickname : MonoBehaviour
{
    [SerializeField] private SpriteRenderer flag;
    [SerializeField] private TMP_Text nickname;

    public void SetData(Sprite flag, string nickname) {
        this.flag.sprite = flag;
        this.nickname.SetText(SC.sc.language.Get(nickname));
    }
    public void SetColor(Color color) {
        this.nickname.color = color;
    }
    public void Show() {
        flag.gameObject.SetActive(true);
        nickname.gameObject.SetActive(true);
        nickname.enabled = true;
    }
    public void Hide() {
        flag.gameObject.SetActive(false);
        nickname.gameObject.SetActive(false);
        nickname.enabled = false;
    }
}
