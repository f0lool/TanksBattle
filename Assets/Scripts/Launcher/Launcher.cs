using DG.Tweening;
using SC;
using System;
using System.Collections;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Launcher : MonoBehaviour {
    private bool inited;

    void Awake() {
        
        // 默认关闭多点触摸，插件若有需要自行开启
        Input.multiTouchEnabled = false;
        sc.Init(initComplete);
        GameObject.DontDestroyOnLoad(gameObject);

    }
    private void Start() {
        StartCoroutine(AsyncLoad());
    }
    private IEnumerator AsyncLoad() {
        var op = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
        op.allowSceneActivation = false;
        while (!inited) {
            yield return null;
        }
        op.allowSceneActivation = true;
    }

    private void initComplete() {
        sc.events.On(sc.events.EventType.Game_Exit, onGameClose);
        GameModel.Instance.Config = Resources.Load<GameConfig>("config/GameConfig");
        //SceneManager.LoadScene(1);
         //游戏场景只有一个 这里进入场景默认进入插件首页成功
         SC.sc.sdk.OnEnterGameSuccess();
        sc.audio.Play(EnumTable.audio.BGM, true);
        inited = true;
    }


    private void onGameClose(SC.SCEventArgs e) {
        //清理内存相关处理 
        //done
        sc.events.Off(sc.events.EventType.Game_Exit, onGameClose);

        //DoTween和其它库的清理逻辑
        DOTween.Clear(true);

        Debug.Log("插件自行清理内存");
        GameObject.Destroy(gameObject);
    }
}
