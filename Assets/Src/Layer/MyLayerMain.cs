using SC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyLayerMain : SC.WindowLogic {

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
    }


    private void onClick_BtnStart() {
        sc.window.ShowWindow(EnumTable.window.LayerGame);
        sc.window.HideWindow(EnumTable.window.LayerMain);
    }
}
