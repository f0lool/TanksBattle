using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPVPLobbyHolder : MonoBehaviour
{
    [SerializeField] private Image icon1, icon2;
    [SerializeField] private Text text;
    [SerializeField] private int spinCount = 4;
    [SerializeField] private float duration = 1f;
    private int avatarId, nickId;
    private Vector3[] pos = new Vector3[3];
    private Tween anim;
    private OpponentsData opponents;

    public void Init(OpponentsData opponents) {
        this.opponents = opponents;
        pos[0] = icon2.transform.localPosition;
        pos[1] = icon1.transform.localPosition;
        pos[2] = pos[1] - Vector3.up * (icon2.transform as RectTransform).rect.size.y; ;

        Restore();
    }
    public void Restore() {
        anim?.Kill();
        icon1.sprite = opponents.unknow;
        avatarId = opponents.RandomAvatarId;
        icon2.sprite = opponents.avatars[avatarId];
        nickId = opponents.RandomNicknameId;
        text.text = (SC.sc.language.Get(opponents.nicknames[nickId]));
        var color = text.color;
        color.a = 0f;
        text.color = color;
        icon2.transform.localPosition = pos[0];
        icon1.transform.localPosition = pos[1];
    }
    public Tween PlayAnim() {
        anim?.Kill();
        var s = DOTween.Sequence();
        var d = duration/spinCount;
        for (int i = 0; i < spinCount-2; i++) {
            s.Append(DOVirtual.Float(0f, 1f, d, (p) => {
                icon2.transform.localPosition = Vector3.Lerp(pos[0], pos[1], p);
                icon1.transform.localPosition = Vector3.Lerp(pos[1], pos[2], p);
            }).OnComplete(() => {
                icon1.sprite = icon2.sprite;
                avatarId = opponents.RandomAvatarId;
                icon2.sprite = opponents.avatars[avatarId];
                icon2.transform.localPosition = pos[0];
                icon1.transform.localPosition = pos[1];
            }));
        }
        s.Append(DOVirtual.Float(0f, 1f, d, (p) => {
            icon2.transform.localPosition = Vector3.Lerp(pos[0], pos[1], p);
            icon1.transform.localPosition = Vector3.Lerp(pos[1], pos[2], p);
        }));
        s.Append(DOVirtual.Float(0f, 1f, 0.2f, (p) => {
            var color = text.color;
            color.a = p;
            text.color = color;
        }));
        s.OnComplete(() => { opponents.AddToSave(avatarId, nickId); });
        anim = s;
        return s;
    }
}
