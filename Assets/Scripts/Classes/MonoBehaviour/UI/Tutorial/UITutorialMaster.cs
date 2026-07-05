using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UITutorialMaster : UIPanel {
    public override UIState State => UIState.Tutorial;

    [SerializeField] private UICursor cursor;
    [SerializeField] private UITutorialBase[] tutorials = new UITutorialBase[0];
    //private int activeTutorial = -1;
    // public UITutorialBase Active => tutorials[activeTutorial];


    protected override void OnLevelLoaded(LevelMaster level) {
        if (!LevelManager.Default.IsRestart && GameData.Default.enableTutorial) {
            for (int i = 0; i < tutorials.Length; i++) {
                if (!tutorials[i].IsPassed && tutorials[i].ShowCondition()) {
                    canvas.enabled = true;

                    tutorials[i].SetCursor(cursor);

                    tutorials[i].Select();
                    tutorials[i].Show();
                   
                    enabled = true;
                    group.alpha = 1.0f;
                    canvas.enabled = true;
                    return;
                }
            }

        }


        cursor.Hide();
        for (int i = 0; i < tutorials.Length; i++)
            tutorials[i].Hide(false);
        //canvas.enabled = false;
       // enabled = false;


    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level) {
        if (has) {

        }
    }

    //private void Next()
    //{

    //    Active.enabled = false;    
    //    Active.Deselect();
    //    Active.Hide();
    //    activeTutorial++;
    //    Active.enabled = true;
    //    Active.Select();
    //    Active.Show();
    //}

    //private void LateUpdate()
    //{
    //    if (activeTutorial +1 < tutorials.Length)
    //    {
    //        if (activeTutorial >= 0 && !tutorials[activeTutorial].IsPassed && tutorials[activeTutorial].IsFinished && tutorials[activeTutorial + 1].ShowCondition())
    //            Next();
    //        else if ((activeTutorial == -1 && !tutorials[0].IsPassed && tutorials[0].ShowCondition() || (activeTutorial >=  0 && !tutorials[activeTutorial].IsPassed && tutorials[activeTutorial].ShowCondition())) )
    //        {

    //            activeTutorial++;
    //            Active.Select();
    //            Active.Show();
    //        }
    //        else if (
    //            (activeTutorial == -1 && tutorials[0].IsPassed) ||
    //            (activeTutorial >= 0 && tutorials[activeTutorial].IsPassed))
    //            activeTutorial++;
    //    }
    //    else
    //    {
    //        enabled = false;
    //    }
    //}

}
