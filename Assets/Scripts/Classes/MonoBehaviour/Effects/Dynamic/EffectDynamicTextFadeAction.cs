using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EffectDynamicTextFadeAction : EffectDynamicAction {
    [SerializeField] private Transform text;
    [SerializeField] private AnimationCurve fadeCurve;
    private float startTime;
    public override void Execute() {
        enabled = true;
        startTime = Time.time;
        if (text != null)
            text.localScale = Vector3.zero;
    }

    public override void Stop() {
        text.localScale = Vector3.one;
    }
    private void LateUpdate() {
        float value = fadeCurve.Evaluate(Time.time - startTime);
        text.localScale = new Vector3(value, value, value);
    }
}
