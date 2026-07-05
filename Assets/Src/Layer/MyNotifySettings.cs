using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyNotifySettings : SC.WindowNotify {
    /// <summary>
    /// 界面初始化。 只调用一次
    /// </summary>
    /// <param name="userData">用户自定义数据。</param>
    public override void OnInit(object userData) {
        base.OnInit(userData);
    }
    /// <summary>
    /// 界面打开。
    /// </summary>
    /// <param name="userData">用户自定义数据。</param>
    public override void OnShow(object userData) {
        base.OnShow(userData);
    }

    protected override void onClick_BtnClose() {
        this.Hide();
    }
}
