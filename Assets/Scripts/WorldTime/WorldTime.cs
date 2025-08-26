using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldTime : MonoBehaviour
{
    [Header("所需组件")]
    public WorldTimeData_SO worldTimeData;
    [Header("参数")]
    public float dayLength;     // 一天的长度  秒单位

    [Header("游戏动态参数")]
    public TimeSpan currentTime;    // 当前时间
    public float minuteLength=>dayLength/worldTimeData.MinutesInDay;

    private void Start()
    {
        StartCoroutine(AddMinute());
    }

    private IEnumerator AddMinute()
    {
        currentTime += TimeSpan.FromMinutes(1);
        EventHandler.CallWorldTimeChangeEvent(currentTime);
        yield return new WaitForSeconds(minuteLength);
        StartCoroutine(AddMinute());
    }
}
