using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using System;

public class CameraControl : MonoBehaviour
{
    private CinemachineConfiner2D confiner2;
    public CinemachineImpulseSource impulseSource;

    [Header("事件监听")]
    public VoidEvent_SO cameraShakeEvent_SO;
    public VoidEvent_SO afterSceneLoadEvent_SO;
    private void Awake()
    {
        confiner2 = GetComponent<CinemachineConfiner2D>();
    }
    private void OnEnable()
    {
        cameraShakeEvent_SO.OnEventRaise += OnCameraShake;
        afterSceneLoadEvent_SO.OnEventRaise += AfterSceneLoad;
    }
    private void OnDisable()
    {
        cameraShakeEvent_SO.OnEventRaise -= OnCameraShake;
        afterSceneLoadEvent_SO.OnEventRaise -= AfterSceneLoad;
    }
    private void AfterSceneLoad()
    {
        GetBoundary();
    }
    //private void Start()//可生效但是总共会调用两次GetBoundary
    //{
    //    GetBoundary();
    //}
    private void GetBoundary()
    {
        var obj = GameObject.FindGameObjectWithTag("Boundary");
        if(obj == null) return;

        confiner2.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        confiner2.InvalidateCache();
    }
    private void OnCameraShake()
    {
        impulseSource.GenerateImpulse();
    }

}
