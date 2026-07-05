using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAAEnemyIndicator : UIElement {
    [SerializeField] private Transform root;
    [SerializeField] private UIAAEnemyHolder elementPrefab;
    private CharacterHolder holder;
    private List<UIAAEnemyHolder> elements = new List<UIAAEnemyHolder>();
    private LevelMaster level;

    public void SetTargets(LevelMaster level) {
        this.level = level;
        if (this.holder != null)
            return;

        this.holder = level.CharacterHolder;
        if (this.holder.Count > 0) {
                int i = 0;
                for (; i < this.elements.Count && i < holder.Count; i++) {
                    this.elements[i].gameObject.SetActive(true);
                    this.elements[i].Show();
                }
                for (; i < holder.Count; i++) {
                    var element = Instantiate(elementPrefab, root.transform);
                    element.Show();
                    this.elements.Add(element);
                }

                for (; i < this.elements.Count; i++)
                    this.elements[i].gameObject.SetActive(false);
            
        } else {
            Hide(false);
        }
    }
    public void Execute() {

        var f = level.Player.transform.forward;
        f.y = 0;
        f.Normalize();
        var r = level.Player.transform.right;
        r.y = 0;
        r.Normalize();
        for (int i = 0; i < holder.Count; i++) {
            var c = holder[i];
            var t = elements[i];
            if (c.IsAlive) {
                t.gameObject.SetActive(true);
                var d = c.transform.position - (level.Player.transform.position+level.Player.transform.forward*10f);
                d.y = 0;
                d.Normalize();
                var dot1 = Vector3.Dot(d, f);
                var dot2 = Vector3.Dot(d, r);
                var q = Quaternion.AngleAxis(Mathf.Acos(dot1) * Mathf.Rad2Deg * Mathf.Sign(-dot2), Vector3.forward);
                t.transform.localRotation = q.normalized;
                t.SetAlpha(Mathf.Max(((dot1 + 1f) * 0.5f), 0.1f));
            } else {
                t.gameObject.SetActive(false);
            }

        }
    }
}