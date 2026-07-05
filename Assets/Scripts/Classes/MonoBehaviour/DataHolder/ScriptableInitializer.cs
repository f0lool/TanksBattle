using MoreMountains.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptableInitializer : MonoBehaviour
{
    [SerializeField] private int fps = 60;
    [SerializeField] private List<DataHolder> _dataHolders;


    private void Awake()
    {
        Application.targetFrameRate = fps;
        MMVibrationManager.SetHapticsActive(true);
        foreach (DataHolder data in _dataHolders)
            data.Init();
    }
}
