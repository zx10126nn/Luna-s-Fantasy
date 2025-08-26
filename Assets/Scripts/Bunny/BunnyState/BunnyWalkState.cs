using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunnyWalkState : BunnyState
{
    public int goDirection;

    public List<int> Direction=new List<int>() {-1,1 };
    public BunnyWalkState(Bunny bunny, BunnyStateMachine bunnyStateMachine, BunnyData bunnyData, string animBoolName) : base(bunny, bunnyStateMachine, bunnyData, animBoolName)
    {
    }

    public override void DoCheck()
    {
        base.DoCheck();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        goDirection = Direction[Random.Range(0, Direction.Count)];
        //bunny.CheckShoudFilp(goDirection);
        bunny.animator.SetFloat("facingDirection", goDirection);
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        bunny.SetVelocityX(goDirection * bunnyData.walkSpeed);

        if (isAnimationFinish)
        {
            bunnyStateMachine.ChangeState(bunny.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
