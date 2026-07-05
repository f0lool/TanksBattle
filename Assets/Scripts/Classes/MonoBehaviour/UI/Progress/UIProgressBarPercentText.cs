using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIProgressBarPercentText : UIText
{
    [SerializeField] private UIProgressBar progress;
    private void Awake()
    {
        progress.OnPercentChange += OnPercentChange;
        SetText((progress.Percent * 100).ToString());
    }
    private void OnDestroy()
    {
        progress.OnPercentChange -= OnPercentChange;
    }
    private void OnPercentChange(float percent)
    {
        SetText((Mathf.RoundToInt(percent * 100)).ToString());
    }
}
