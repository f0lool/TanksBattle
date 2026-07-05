using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public abstract class ControllerOnAction : MonoBehaviour
{
    protected enum OnActionEnum { OnAppear, OnAppearHandleEnd, OnFinish, OnHide, OnHideHandleEnd }

    [SerializeField] private ControllerBase controller;
    [SerializeField] private OnActionEnum action;


    private void Awake()
    {
        if (action == OnActionEnum.OnAppear)
            controller.OnAppear += OnAppear;
        if (action == OnActionEnum.OnAppearHandleEnd)
            controller.OnAppearHandleEnd += OnAppearHandleEnd;
        if (action == OnActionEnum.OnHide)
            controller.OnHide += OnHide;
        if (action == OnActionEnum.OnHideHandleEnd)
            controller.OnHideHandleEnd += OnHideHandleEnd;
        if (action == OnActionEnum.OnFinish)
            controller.OnFinish += OnFinish;

    }
    protected abstract void Execute();
    private void OnFinish() => Execute();

    private void OnHideHandleEnd() => Execute();

    private void OnHide() => Execute();

    private void OnAppearHandleEnd() => Execute();

    private void OnAppear() => Execute();
}
