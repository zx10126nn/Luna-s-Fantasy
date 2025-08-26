using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundState : PlayerState
{
    protected int xInput;

    private bool JumpInput;
    public PlayerGroundState(PlayerController playerController, PlayerStateMachine playerStateMachine, PlayerData playerData, string animBoolName) : base(playerController, playerStateMachine, playerData, animBoolName)
    {
    }

    public override void DoCheck()
    {
        base.DoCheck();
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

        xInput = playerController.inputHandler.NormalInputX; 
        JumpInput = playerController.inputHandler.JumpInput;

        if (JumpInput)
        {
            playerController.inputHandler.UseJumpInput();
            playerStateMachine.ChangeState(playerController.JumpState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
