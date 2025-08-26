using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInAirState : PlayerState
{
    private int xInput;

    private bool isGround;
    public PlayerInAirState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName) : base(playerController, playerStateMachine, playerData, animBoolName)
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
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput=playerController.inputHandler.NormalInputX;

        if (isGround && playerController.rigidbody2d.velocity.y < 0.01f)
        {
            playerStateMachine.ChangeState(playerController.LandState);
        }
        else
        {
            //if (xInput != 0)
            //{
            //    playerController.CheckIfShouldFilp(xInput);
            //    //playerController.SetVelocityX(playerData.movementVelocity * xInput);
            //}
            playerController.CheckIfShouldFilp(xInput);
            ////playerController.SetVelocityXY(playerData.movementVelocity * xInput, playerController.currentVelocity.y - playerData.fallVelocity);
            playerController.SetVelocityX(playerData.movementVelocity * xInput);
            //playerController.SetVelocityY(playerController.currentVelocity.y - playerData.fallVelocity);

            playerController.animator.SetFloat("yVelocity", playerController.rigidbody2d.velocity.y);
        } 
    }


    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        //playerController.CheckIfShouldFilp(xInput);
        //playerController.SetVelocityX(playerData.movementVelocity * xInput);
        //playerController.SetVelocityY(playerController.currentVelocity.y - playerData.fallVelocity);

        //playerController.animator.SetFloat("yVelocity", playerController.currentVelocity.y);
    }
}
