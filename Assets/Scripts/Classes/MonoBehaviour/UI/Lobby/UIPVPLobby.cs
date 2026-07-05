using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIPVPLobby : UIElement
{
    [SerializeField] private UIPVPLobbyHolder prefab;
    [SerializeField] private int count;
    [SerializeField] private float delay = 0.25f;
    [SerializeField] private Transform root;
    private List<UIPVPLobbyHolder> holders = new List<UIPVPLobbyHolder>();
    private Tween anim;
    public void Init() {
        for (int i = 0; i < count; i++) {
            var holder = Instantiate(prefab, root);
            holder.Init(GameData.Default.opponents);
            holders.Add(holder);
        }
    }
    public void Play() {
        anim?.Kill();
        var s = DOTween.Sequence();
        for (int i = 0; i < holders.Count; i++) {
            var h = holders[i];
           
           s.Join(h.PlayAnim().SetDelay(i* delay));
        }
        s.Append(DOVirtual.DelayedCall(1.5f, () => 
        {
            for (int i = 0; i < 2; i++)
                GameData.Default.opponents.AddRandomToSave();

            UIManager.Default.TransitChangeStage(); 
        }));
        anim = s;
    }
    protected override void HideInvoke() {
        base.HideInvoke();
        for (int i = 0; i < holders.Count; i++) {
            holders[i].Restore();
        }
    }
    protected override void ShowInvoke() {
        base.ShowInvoke();
        Play();
    }
    public override void Show(bool animate = true) {
        base.Show(animate);
    }
}
