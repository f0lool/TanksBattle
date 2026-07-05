using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRenderer : MonoBehaviour
{

    public struct ViewData {
        public Vector3 viewPosition;
        public Quaternion viewRotation;
        public Vector3 pointPosition;
    }

    [SerializeField] private Camera cameraRender;
    [SerializeField] private Transform point;
    private ViewData view;
    private Transform model;
    private bool hasModel;
    private float angle;
    public Camera Camera => cameraRender;
    public void SetModel(Transform model, ViewData view)
    {
        ClearModel();
        this.view = view;
        this.model = model;
        this.model.SetParent(point);

        point.localPosition = view.pointPosition;

        this.model.localPosition = view.viewPosition;
        this.model.localRotation = view.viewRotation;

        SetLayer(this.model.gameObject,gameObject.layer);
        hasModel = true;
    }
    public void ClearModel()
    {
        if (hasModel)
            Destroy(model.gameObject);
        hasModel = false;
    }
    public void SetLayer(GameObject go, int layerNumber)
    {
        go.layer = layerNumber;
        foreach (Transform child in go.transform)
        {
            child.gameObject.layer = layerNumber;
            if (child.childCount > 0)
            {
                SetLayer(child.gameObject, layerNumber);
            }
        }
    }
    private void LateUpdate()
    {
        if (hasModel)
        {
            point.localRotation = Quaternion.AngleAxis(angle, Vector3.up);
            point.localPosition = view.pointPosition;
            model.localPosition = view.viewPosition;
            model.localRotation = view.viewRotation;
            angle += 90f * Time.deltaTime;
        
        }   
    }
}
