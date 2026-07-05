using UnityEngine;

public class UIProjectileStat : MonoBehaviour
{
    [SerializeField] private UIText stat;
    [SerializeField] private UIText upgrade;

    public void SetStat(string text) {
        stat.SetText(text);
    }
    public void SetUpgrade(string text) {
        upgrade.gameObject.SetActive(true);
        upgrade.SetText(text);
    }
    public void HideUpgrade() {
        upgrade.gameObject.SetActive(false);
    }
}
