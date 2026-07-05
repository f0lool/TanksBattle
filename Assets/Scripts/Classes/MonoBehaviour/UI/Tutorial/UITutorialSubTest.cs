using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITutorialSubTest : UITutorialBase
{
    private Sequence anim;
    private Vector2 buttonPosition;
    private Vector2 cursorOffset;


    public override void SetCursor(UICursor cursor)
    {
        base.SetCursor(cursor);
        cursorOffset = buttonPosition + new Vector2(0, Screen.height / 5f);
    }
    private void OnDestroy()
    {
        //if (area != null)
        //    area.OnAdd -= OnAdd;
    }
    public override bool ShowCondition()
    {
        return true;
    }
    public override void Show(bool animate = true)
    {
        base.Show(animate);


    }
    public override void Hide(bool animate = true)
    {
        base.Hide(animate);
        anim?.Kill();
        cursor.PlayFade(0f, 0.2f);
    }
    public override void Select()
    {
        //panel.StartButton.Interactable = false;
        //panel.StartButton.Lock = true;
    }

    public override void Deselect()
    {
        //panel.StartButton.Lock = false;
        //panel.StartButton.Interactable = true;
    }
}

