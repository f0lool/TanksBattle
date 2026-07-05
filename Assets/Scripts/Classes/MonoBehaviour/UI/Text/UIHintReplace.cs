using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHintReplace : UIHint
{
    [SerializeField] private GameObject replace;
    protected override void HintState(bool state) {
        base.HintState(state);
        replace.gameObject.SetActive(!state);
    }
}
