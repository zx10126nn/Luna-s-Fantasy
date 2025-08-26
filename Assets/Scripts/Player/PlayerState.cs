using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerController playerController;
    protected PlayerStateMachine playerStateMachine;
    protected PlayerData playerData;

    protected bool isAnimationFinish;

    private string animBoolName;

    protected float startTime;

    public PlayerState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName)
    {
        this.playerController = playerController;
        this.playerStateMachine = playerStateMachine;
        this.playerData = playerData;
        this.animBoolName = animBoolName;
        
    }

    public virtual void OnEnter()
    {
        DoCheck();
        playerController.animator.SetBool(animBoolName,true);
        startTime = Time.time;
        Debug.Log(animBoolName);
        isAnimationFinish = false;
    }

    public virtual void OnExit()
    {
        playerController.animator.SetBool(animBoolName, false);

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
