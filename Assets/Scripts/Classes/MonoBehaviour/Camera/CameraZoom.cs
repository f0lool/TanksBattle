using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    [SerializeField] private CameraObject cameraObject;
    [SerializeField] private float minZoom = 50f,maxZoom = 90f;
    [SerializeField] private float maxSpeed = 20f;
    private float zoom,defaultZoom;
    private float targetZoom;

    public bool IsActive => zoom != targetZoom;

    private void Awake()
    {
        targetZoom = zoom = defaultZoom = cameraObject.Virtual.m_Lens.FieldOfView;
    }

    public void ZoomDefault()
    {
        Zoom(defaultZoom);
    }
    public void ZoomMin()
    {
        Zoom(minZoom);
    }
    public void ZoomMax()
    {
        Zoom(maxZoom);
    }
    public void Zoom(float zoom)
    {
        targetZoom = Mathf.Clamp(zoom,minZoom,maxZoom);
    }
    public void ZoomPercent(float zoom) {
        targetZoom = Mathf.Lerp(maxZoom, minZoom, zoom);
    }
    private void Update()
    {
        cameraObject.Virtual.m_Lens.FieldOfView= zoom = Mathf.MoveTowards(zoom, targetZoom, maxSpeed*Time.deltaTime);
    }
}
