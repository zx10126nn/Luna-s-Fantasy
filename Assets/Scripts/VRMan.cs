using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRMan : MonoBehaviour
{
    [Header("所需组件")]
    public Animator animator;

    private void OnEnable()
    {
        EventHandler.MorningTimeEvent += OnMorningTimeEvent;
        EventHandler.NightTimeEvent += OnNightTimeEvent;
    }

    private void OnDisable()
    {
        EventHandler.MorningTimeEvent -= OnMorningTimeEvent;
        EventHandler.NightTimeEvent -= OnNightTimeEvent;
    }
    private void OnMorningTimeEvent()
    {
        animator.Play("Run", 0);
    }

    private void OnNightTimeEvent()
    {
        animator.Play("Idle", 0);
    }

}
