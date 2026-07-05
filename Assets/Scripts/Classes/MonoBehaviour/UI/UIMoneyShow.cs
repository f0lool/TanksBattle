using UnityEngine;
using UnityEngine.UI;

public class UIMoneyShow : UIElement {
    [SerializeField] private Transform origin;
    [SerializeField] private MoneyAnimation moneyAnimation;
    [SerializeField] private Text info, target;
    //private bool blocked;
    public void SetMoney(long money) {
        info.text = money + "";
    }
    public void SetTarget(int count) {
        target.text = "x" + count.ToString();
    }
    public override void Show(bool anim = true) {
        //blocked = false;
        base.Show(anim);
    }
    public override void Hide(bool anim = true) {
        base.Hide(anim);
        ForceAddMoney();
    }


    private void ForceAddMoney() {
        //blocked = true;
    }
}