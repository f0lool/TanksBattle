using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonToggle : UIButton
{
    private bool toggle = true;
    [SerializeField] private Image[] images;
    [SerializeField] private Sprite[] sprites;
    public bool Toggle 
    { 
        get => toggle; 
        set 
        { 
            toggle = value;

            for (int i = 0; i < images.Length; i++)
            {
                Sprite s = sprites[toggle ? i * 2 + 1 : i * 2];
                
                images[i].sprite = s;
                images[i].enabled = s != null;
            }
        } 
    }

    //public override void Click()
    //{
    //    Toggle = !Toggle;
    //    base.Click();
        
    //}
}
