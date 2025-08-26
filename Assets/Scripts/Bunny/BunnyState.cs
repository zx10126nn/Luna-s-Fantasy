using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BunnyState
{
    protected Bunny bunny;
    protected BunnyStateMachine bunnyStateMachine;
    protected BunnyData bunnyData;

    protected bool isAnimationFinish;

    private string animBoolName;

    protected float startTime;

    public BunnyState(Bunny bunny, BunnyStateMachine bunnyStateMachine, BunnyData bunnyData, string animBoolName)
    {
        this.bunny = bunny;
        this.bunnyStateMachine = bunnyStateMachine;
        this.bunnyData = bunnyData;
        this.animBoolName = animBoolName;
    }

    public virtual void OnEnter()
    {
        DoCheck();
        bunny.animator.SetBool(animBoolName, true);
        startTime = Time.time;
        Debug.Log("Bunny:"+animBoolName);
        isAnimationFinish = false;
    }

    public virtual void OnExit()
    {
        bunny.animator.SetBool(animBoolName,false);
    }

    public virtual void LogicUpdate()
    {

    }

    public virtual void PhysicsUpdate()
    {
        DoCheck();
    }

    public virtual void DoCheck()
    {

    }

    public virtual void AnimationTrigger()
    {
        //isAnimationFinish=false;
    }

    public virtual void AnimationFinishTrigger()
    {
        isAnimationFinish = true;
    }
}
