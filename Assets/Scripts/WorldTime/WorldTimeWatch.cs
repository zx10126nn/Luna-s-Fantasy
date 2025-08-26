using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WorldTimeWatch : MonoBehaviour
{
    [Header("所需组件")]
    public WorldTime WorldTime;
    public List<Shedule> sheduleList;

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
        var shedule = sheduleList.FirstOrDefault(s =>
        s.Hour == newTime.Hours &&
        s.Minute == newTime.Minutes);
        switch(shedule?.ScheduleName)
        {
            case EScheduleName.Morning:
                EventHandler.CallMorningTimeEvent();
                break;

            case EScheduleName.Night:
                EventHandler.CallNightTimeEvent();
                break;
        }
    }
}

[System.Serializable]
public class Shedule
{
   public int Hour;
   public int Minute;
   public EScheduleName ScheduleName;
}