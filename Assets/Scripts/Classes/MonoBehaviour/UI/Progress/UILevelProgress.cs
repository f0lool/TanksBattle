using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILevelProgress : UIElement
{
    [SerializeField] private UILevelProgressHolder prefab;
    [SerializeField] private LayoutGroup layout;
    private List<UILevelProgressHolder> holders = new List<UILevelProgressHolder>();
    public override void Show(bool animate = true)
    {
        base.Show(animate);
        int level = LevelManager.Default.GetStage(0).CurrentLevelCount;
        var minmax = GetMaxLevelBoss(level);
        SetProgress((minmax.x % minmax.y), minmax.y);

    }
    public override void Hide(bool animate = true)
    {
        base.Hide(animate);
    }
    public void SetProgress(int level, int max)
    {
        int i = 0;
        for (; i < max && i < holders.Count; i++)
        {
            holders[i].Show();
        }
        for (; i < max; i++)
        {
            var slider = Instantiate(prefab, layout.transform);
            holders.Add(slider);
            slider.Show();
        }
        for (; i < holders.Count; i++)
            holders[i].Hide();


        for (int j = 0; j < level && j < max - 1; j++)
        {
            holders[j].SetPassed();
            //holders[j].SetIndex(index - (level - j));
        }
        for (int j = level + 1; j < max - 1; j++)
        {
            holders[j].SetUnpassed();
            //holders[j].SetIndex(index + j - level);
        }
        if (level < max)
        {
            holders[level].SetSelected();
            //holders[level].SetIndex(index);
        }

        //if(level != max - 1)
        holders[max - 1].SetBoss();

        
    }
    private Vector2Int GetMaxLevelBoss(int level) {
        var s = LevelManager.Default.Stage;
        var bi = s.bossIndices;
        level = level % s.Count;
        for (int i =0; i < bi.Length; i++) {
            var index = bi[i];
            if(level <= index) {
                if(i != 0) {
                    var l = bi[i - 1];
                    return new Vector2Int(level - l - 1, index -l);
                }
                else
                    return new Vector2Int(level, index + 1); ;
            }
        }

        return Vector2Int.zero;
    }
}
