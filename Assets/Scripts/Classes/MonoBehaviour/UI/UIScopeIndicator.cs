using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIScopeIndicator : UIElement
{
    [SerializeField] private Image[] crosshair;
    [SerializeField] private Graphic[] graphics;
    [SerializeField] private float colorDuration = 0.25f;
    private Color color = Color.white, targetColor;
    private Tween tween;
    private void Start()
    {
        if (graphics.Length > 0)
        {
            color = graphics[0].color;
            color.a = 1f;
        }
    }
    public void ChangeCrosshair(Sprite[] sprites)
    {
        for (int i = 0; i < crosshair.Length && i < sprites.Length; i++)
        {
            crosshair[i].sprite = sprites[i];
        }
    }
    public void SetColorDirect(Color color)
    {
        tween?.Kill();
        this.color = targetColor = color;
        for (int i = 0; i < graphics.Length; i++)
        {
            var c = this.color;
            c.r = this.color.r;
            c.g = this.color.g;
            c.b = this.color.b;
            c.a = graphics[i].color.a;
            graphics[i].color = c;
        }
    }
    public void SetColor(Color color)
    {
        if (!targetColor.Equals(color))
        {
            
            tween?.Kill();
            targetColor = color;
            var sC = this.color;
            tween = DOTween.To(() => 0f,
                (v) =>
                {
                    this.color = Color.Lerp(sC, targetColor, v);
                    for (int i = 0; i < graphics.Length; i++)
                    {
                        var c = this.color;
                        c.r = this.color.r;
                        c.g = this.color.g;
                        c.b = this.color.b;
                        c.a = graphics[i].color.a;
                        graphics[i].color = c;
                    }
                },
                1f, colorDuration);


        }
    }
}
