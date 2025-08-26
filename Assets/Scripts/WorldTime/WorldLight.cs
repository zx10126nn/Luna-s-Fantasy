using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WorldLight : MonoBehaviour
{
    [Header("所需组件")]
    public WorldTime WorldTime;

    public Light2D Light;

    [Header("参数")]
    public Gradient Gradient;

    private void OnEnable()
    {
        EventHandler.WorldTimeChangeEvent += OnWorldTimeChangeEvent;
    }

    private void OnDisable()
    {
        EventHandler.WorldTimeChangeEvent -= OnWorldTimeChangeEvent;
    }

    private void OnWorldTimeChangeEvent(System.TimeSpan newTime)
    {
        Light.color=Gradient.Evaluate(PercentOfDay(newTime));
    }

    private float PercentOfDay(TimeSpan timeSpan)
    {
        return (float)timeSpan.TotalMinutes % WorldTime.worldTimeData.MinutesInDay / WorldTime.worldTimeData.MinutesInDay;
    }
}

