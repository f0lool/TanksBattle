using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "config/GameConfig")]
public class GameConfig : ScriptableObject {

    [Header("引导出现所需要最小关卡")]
    [SerializeField]
    public int minGuideLevel = 5;

    [Header("进入关卡后相机拉升最大距离")]
    [SerializeField]
    public float fMaxCameraDistance = 10.0f;

    [Header("延迟多长时间结算")]
    [SerializeField]
    public float fDelaySettle = 3.0f;
}
