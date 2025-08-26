using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventHandler
{
    public static event Action<TimeSpan> WorldTimeChangeEvent;

    public static void CallWorldTimeChangeEvent(TimeSpan newTime)
    {
        WorldTimeChangeEvent?.Invoke(newTime);
    }

    public static event Action MorningTimeEvent;

    public static void CallMorningTimeEvent()
    {
        MorningTimeEvent?.Invoke();
    }

    public static event Action NightTimeEvent;

    public static void CallNightTimeEvent()
    {
        NightTimeEvent?.Invoke();
    }
}
