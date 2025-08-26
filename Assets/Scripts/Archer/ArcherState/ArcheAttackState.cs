using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcheAttackState : State
{
    public Archer archer;
    public ArcheAttackState(Entity entity, string animationBoolName) : base(entity, animationBoolName)
    {
    }

    public override void OnEnter()
    {
        archer = entity as Archer;
        base.OnEnter();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isAnimationFinish)
        {
            archer.canAttack = false;
            archer.StateMachine.ChangeState(archer.ArcherIdleSate);
        }
    }

}
