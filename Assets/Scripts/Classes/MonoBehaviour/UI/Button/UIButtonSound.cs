using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    [SerializeField] private UIButton button;
    [SerializeField] private string sound = "UIClick";

    private void Awake()
    {
        button.OnClickAction += OnClickAction;
    }
    private void OnDestroy()
    {
        button.OnClickAction -= OnClickAction;
    }
    private void OnClickAction()
    {
        //按钮点击的声音
        SoundHolder.Default.PlayFromSoundPack(sound);

    }
}
