using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLandState : PlayerGroundState
{
    public PlayerLandState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName) : base(playerController, playerStateMachine, playerData, animBoolName)
    {
    }
    
    public override void LogicUpdate()
    {
        //base.LogicUpdate();
        xInput=playerController.inputHandler.NormalInputX;


        if (xInput != 0)
        {
            Debug.Log(xInput);
            playerStateMachine.ChangeState(playerController.MoveState);
        }
        else if(isAnimationFinish)
        {
            playerStateMachine.ChangeState(playerController.IdleState);
        }

    }

    public override void OnEnter()
    {
        base.OnEnter();
        playerController.SetVelocityX(0);
        playerController.SetVelocityY(0);
    }

    public override void OnExit()
    {
        base.OnExit();
        //base.AnimationFinishTrigger();
        //base.AnimationTrigger();
    }
}
