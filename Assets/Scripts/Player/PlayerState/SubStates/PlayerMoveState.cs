using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : PlayerGroundState
{
    public PlayerMoveState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName) : base(playerController, playerStateMachine, playerData, animBoolName)
    {
    }

    public override void DoCheck()
    {
        base.DoCheck();
    }
    public override void OnEnter()
    {
        base.OnEnter();
        //playerController.SetVelocityX(0f);
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        playerController.CheckIfShouldFilp(xInput);

        playerController.SetVelocityX(playerData.movementVelocity * xInput);

        if (xInput == 0)
        {
            playerStateMachine.ChangeState(playerController.IdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        //playerController.CheckIfShouldFilp(xInput);

        //playerController.SetVelocityX(playerData.movementVelocity * xInput);
    }
}
