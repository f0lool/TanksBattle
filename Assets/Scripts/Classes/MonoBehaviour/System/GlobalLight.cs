using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GlobalLight : Singleton<GlobalLight>
{
    [SerializeField] private Light mainLight;
    
    public void SetGlobalLightColor(Color color)
    {
        mainLight.color = color;
    }
    public Color GetGlobalLightColor()
    {
        return mainLight.color;
    }
    public void SetGlobalLightIntensity(float intensity)
    {
        mainLight.intensity = intensity;
    }
    public float GetGlobalLightIntensity()
    {
        return mainLight.intensity;
    }
    public void SetAmbientIntensity(float intensity)
    {
        RenderSettings.ambientIntensity = intensity;
    }
    public float GetAmbientIntensity()
    {
        return RenderSettings.ambientIntensity;
    }
    public void SetAmbientColor(Color color)
    {
        RenderSettings.ambientLight = color;
    }
    public Color GetAmbientColor()
    {
        return RenderSettings.ambientLight;
    }
    public void SetSkyColor(Color color)
    {
        RenderSettings.ambientSkyColor = color;
    }
    public Color GetSkyColor()
    {
        return RenderSettings.ambientSkyColor;
    }
    public void SetEquatorColor(Color color)
    {
        RenderSettings.ambientEquatorColor = color;
    }
    public Color GetEquatorColor()
    {
        return RenderSettings.ambientEquatorColor;
    }
    public void SetGroundColor(Color color)
    {
        RenderSettings.ambientGroundColor = color;
    }
    public Color GetGroundColor()
    {
        return RenderSettings.ambientGroundColor;
    }
    public void SetSkybox(Material skybox)
    {
        RenderSettings.skybox = skybox;
    }
    public Material GetSkybox()
    {
       return RenderSettings.skybox;
    }
    public void SetAmbientMode(AmbientMode mode)
    {
        RenderSettings.ambientMode = mode;
    }
    public AmbientMode GetAmbientMode()
    {
        return RenderSettings.ambientMode;
    }
    public void SetReflectionMode(DefaultReflectionMode mode)
    {
        RenderSettings.defaultReflectionMode = mode;
    }
    public DefaultReflectionMode GetReflectionMode()
    {
        return RenderSettings.defaultReflectionMode;
    }
}
