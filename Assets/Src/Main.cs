using System;
using System.Collections;
using System.Collections.Generic;
using SC;
using UnityEngine;

public class Main : MonoBehaviour {
    void Awake() {
        // 默认关闭多点触摸，插件若有需要自行开启
        Input.multiTouchEnabled = false;
        sc.Init(initComplete);
        GameObject.DontDestroyOnLoad(gameObject);
    }

    private void initComplete() {
        sc.events.On(sc.events.EventType.Game_Exit, onGameClose);
        sc.window.ShowWindow(EnumTable.window.LayerMain);
        sc.window.OpenUIFormSuccess += onOpenUIFormSuccess;
    }

    private void onOpenUIFormSuccess(ShowWindowSuccessEventArgs e) {
        sc.window.OpenUIFormSuccess -= onOpenUIFormSuccess;
        sc.sdk.OnEnterGameSuccess();
    }

    private void onGameClose(SC.SCEventArgs e) {
        //清理内存相关处理 
        //done
        Debug.Log("插件自行清理内存");
        GameObject.Destroy(gameObject);
    }
}
