using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILevelProgressHolder : MonoBehaviour
{
    [SerializeField] private LayoutElement element;
    [SerializeField] private Image image,icon;
    [SerializeField] private Sprite passed, unpassed, selected,boss;

    public void Show()
    {
        element.ignoreLayout = false;
        image.enabled = true;
        icon.enabled = true;
    }
    public void Hide()
    {
        element.ignoreLayout = true;
        image.enabled = false;
        icon.enabled = false;
    }
    public void SetPassed()
    {
        image.sprite = passed;
        image.transform.localScale = Vector3.one;
        icon.enabled = false;
    }
    public void SetSelected()
    {
        image.sprite = selected;
        image.transform.localScale = new Vector3(1f,1.5f,1f);
        icon.enabled = false;
    }
    public void SetUnpassed()
    {
        image.sprite = unpassed;
        image.transform.localScale = Vector3.one;
        icon.enabled = false;
    }
    public void SetBoss()
    {
        image.sprite = boss;
        image.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        icon.enabled = true;
    }

}
