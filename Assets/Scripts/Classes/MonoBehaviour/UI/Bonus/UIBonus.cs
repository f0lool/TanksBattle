using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIBonus : MonoBehaviour
{
    [SerializeField] private Transform root;
    [SerializeField] private UIRewardBoostHolder prefab;
    private List<UIRewardBoostHolder> holders = new List<UIRewardBoostHolder>();
    public void UpdateData(List<ShopDisplayInfo> infos) {
        int i = 0;
        for (; i < infos.Count && i < holders.Count; i++) {
            var r = infos[i];
            var holder = holders[i];
            holder.SetData(r.icon, r.count);
            holder.gameObject.SetActive(true);
        }
        for (; i < infos.Count; i++) {
            var r = infos[i];
            var holder = Instantiate(prefab, root);
            holder.SetData(r.icon,r.count);
            holders.Add(holder);
            holder.gameObject.SetActive(true);
        }
        for (; i < holders.Count; i++) {
            var holder = holders[i];
            holder.gameObject.SetActive(false);
        }
    }
}
