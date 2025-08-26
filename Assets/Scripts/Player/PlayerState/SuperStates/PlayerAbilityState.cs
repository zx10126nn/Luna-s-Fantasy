using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAbilityState : PlayerState
{
    protected bool isAbilityDone;

    private bool isGround;
    public PlayerAbilityState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName) : base(playerController, playerStateMachine, playerData, animBoolName)
    {
    }

    public override void DoCheck()
    {
        base.DoCheck();
        isGround=playerController.CheckIsTouchGround();
    }

    public override void OnEnter()
    {
        base.OnEnter();
        isAbilityDone=false;
    }

    public override void OnExit()
    {
        base.OnExit();
        isAbilityDone = false;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isAbilityDone)
        {
            if (isGround && playerController.rigidbody2d.velocity.y < 0.01f)
            {
                playerStateMachine.ChangeState(playerController.IdleState);
            }
            else
            {
                playerStateMachine.ChangeState(playerController.InAirState);
            }
            //playerStateMachine.ChangeState(playerController.InAirState);
        }
        //isAbilityDone = false;
    }


    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
