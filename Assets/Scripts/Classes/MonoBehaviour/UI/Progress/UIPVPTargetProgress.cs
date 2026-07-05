using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPVPTargetProgress : UIElement {
    [SerializeField] private LayoutGroup enemyLayout, allyLayout;
    [SerializeField] private UITargetHolder enemyPrefab,allyPrefab;

    private CharacterHolder characterHolder;
    private List<UITargetHolder> enemys = new List<UITargetHolder>();
    private List<UITargetHolder> allys = new List<UITargetHolder>();
    public void SetTargets(CharacterHolder characterHolder) {


        if(this.characterHolder != null)
            return;


        this.characterHolder = characterHolder;

        //if (this.characterHolder.Count > 0) {
            this.characterHolder.OnAliveChange += OnTargetAliveChange;
            this.characterHolder.OnAllyChange += OnAllyAliveChange;
            
            int i = 0;
            for (; i < enemys.Count && i < characterHolder.Count; i++) {
                enemys[i].gameObject.SetActive(true);
                enemys[i].Restore();
            }
            for (; i < characterHolder.Count; i++) {
                var element = Instantiate(enemyPrefab, enemyLayout.transform);
                element.Restore();
                enemys.Add(element);
            }

            for (; i < enemys.Count; i++)
                enemys[i].gameObject.SetActive(false);

            i = 0;
            for (; i < allys.Count && i < characterHolder.Allys.Length + 1; i++) {
                allys[i].gameObject.SetActive(true);
                allys[i].Restore();
            }
            for (; i < characterHolder.Allys.Length + 1; i++) {
                var element = Instantiate(allyPrefab, allyLayout.transform);
                element.Restore();
                allys.Add(element);
            }

            for (; i < allys.Count; i++)
                allys[i].gameObject.SetActive(false);


        //} else {
        //    Hide(false);
        //}
    }
    public void ClearTargets() {
        if (characterHolder != null && characterHolder.Count > 0)
            characterHolder.OnAliveChange -= OnTargetAliveChange;
        characterHolder = null;
    }

    private void OnTargetAliveChange(int count) {

        if (enemyLayout.gameObject.activeSelf) {
            for (int i = characterHolder.Count - 1; i >= count; i--) {
                enemys[i].Mark();
            }
        }
    }
    private void OnAllyAliveChange(int count) {

        if (allyLayout.gameObject.activeSelf) {
            for (int i = characterHolder.Allys.Length; i >= count+1; i--) {
                allys[i].Mark();
            }
        }
    }
    public override void Show(bool animate = true) {
        base.Show(animate);

    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);

    }
}