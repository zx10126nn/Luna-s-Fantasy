using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class State
{
    protected Entity entity;

    protected bool isAnimationFinish;

    protected float startTime;

    private string animationBoolName;


    public State(Entity entity,string animationBoolName)
    {
        this.entity = entity;
        this.animationBoolName = animationBoolName;
    }

    public virtual void OnEnter()
    {
        entity.animator.SetBool(animationBoolName,true);
        startTime = Time.time;
#if UNITY_EDITOR
        Debug.Log(animationBoolName);
#endif
        isAnimationFinish=false;

        DoCheck();

    }

    public virtual void OnExit()
    {
        entity.animator.SetBool(animationBoolName ,false);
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

    }

    public virtual void AnimationFinishTrigger()
    {
        isAnimationFinish = true;
    }
}
