using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelNVD : MonoBehaviour
{
    [SerializeField] private ControllerShooter controller;
    [Space]
    [SerializeField] private Material nightSkybox;
    [SerializeField] private Color nightColor = Color.black;
    [SerializeField] private Color nightSkyColor = Color.black;
    [SerializeField] private Color nightEquatorColor = Color.black;
    [SerializeField] private Color nightGroundColor = Color.black;
    [Space]
    [SerializeField] private Color nvdColor = Color.green;

    private Material defSkybox;
    private Color defAColor;
    private Color defGColor;
    private UnityEngine.Rendering.AmbientMode defMode;
    private UnityEngine.Rendering.DefaultReflectionMode defRef;
    private Color defSKColor;
    private Color defEQColor;
    private Color defGRColor;


    private void Awake()
    {
        controller.OnScopeChange += OnScopeChange;
    }

    private void Start()
    {
        //defAColor = GlobalLight.Default.GetAmbientColor();
        defGColor = GlobalLight.Default.GetGlobalLightColor();
        defMode = GlobalLight.Default.GetAmbientMode();
        defRef = GlobalLight.Default.GetReflectionMode();
        defSKColor = GlobalLight.Default.GetSkyColor();
        defEQColor = GlobalLight.Default.GetEquatorColor();
        defGRColor = GlobalLight.Default.GetGroundColor();
        defSkybox = GlobalLight.Default.GetSkybox();
        GlobalLight.Default.SetGlobalLightColor(nightColor);
        GlobalLight.Default.SetAmbientColor(nightColor);
        GlobalLight.Default.SetAmbientMode(UnityEngine.Rendering.AmbientMode.Trilight);
        GlobalLight.Default.SetReflectionMode(UnityEngine.Rendering.DefaultReflectionMode.Custom);
        GlobalLight.Default.SetSkyColor(nightSkyColor);
        GlobalLight.Default.SetEquatorColor(nightEquatorColor);
        GlobalLight.Default.SetGroundColor(nightGroundColor);
        GlobalLight.Default.SetSkybox(nightSkybox);

    }
    private void OnScopeChange(bool change)
    {
        if (change)
            SetNVD();
        else
            SetNight();

    }
    public void SetNVD()
    {
        GlobalLight.Default.SetAmbientColor(nvdColor);
        GlobalLight.Default.SetAmbientMode(UnityEngine.Rendering.AmbientMode.Flat);
    }
    public void SetNight()
    {
        GlobalLight.Default.SetSkyColor(nightSkyColor);
        GlobalLight.Default.SetEquatorColor(nightEquatorColor);
        GlobalLight.Default.SetGroundColor(nightGroundColor);
        GlobalLight.Default.SetGlobalLightColor(nightColor);
        GlobalLight.Default.SetAmbientMode(UnityEngine.Rendering.AmbientMode.Trilight);

    }

    private void OnDestroy()
    {
        if (GlobalLight.Default != null)
        {
            GlobalLight.Default.SetAmbientColor(defAColor);
            GlobalLight.Default.SetGlobalLightColor(defGColor);
            GlobalLight.Default.SetSkyColor(defSKColor);
            GlobalLight.Default.SetEquatorColor(defEQColor);
            GlobalLight.Default.SetGroundColor(defGRColor);
            GlobalLight.Default.SetAmbientMode(defMode);
            GlobalLight.Default.SetSkybox(defSkybox);
            GlobalLight.Default.SetReflectionMode(defRef);
        }
        controller.OnScopeChange -= OnScopeChange;
    }
}
