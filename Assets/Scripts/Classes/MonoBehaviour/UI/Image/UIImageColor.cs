using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIImageColor : MonoBehaviour
{
    [SerializeField] private Image[] images;
    private void Start()
    {
        for (int i = 0; i < images.Length; i++)
            images[i].color = GameData.Default.UIColor;
    }
}
