using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunnyIdleState : BunnyState
{
    public float idleTime;
    public float TimeCount;

    public BunnyIdleState(Bunny bunny, BunnyStateMachine bunnyStateMachine, BunnyData bunnyData, string animBoolName) : base(bunny, bunnyStateMachine, bunnyData, animBoolName)
    {
    }

    public override void DoCheck()
    {
        base.DoCheck();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        bunny.rigidbody2d.velocity = Vector2.zero;
        this.idleTime=bunnyData.idleTime;
        TimeCount = idleTime;
    }

    public override void OnExit()
    {
        base.OnExit();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        TimeCount-=Time.deltaTime;
        if (TimeCount <= 0)
        {
            bunnyStateMachine.ChangeState(bunny.WalkState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
