using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherWalkState : State
{
    public Archer archer;
    public float walkSpeed;

    public int goDirection;
    public List<int> Direction=new List<int>() {-1,1};
    public ArcherWalkState(Entity entity, string animationBoolName) : base(entity, animationBoolName)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();

        archer =entity as Archer;
        walkSpeed =archer.archerData.walkSpeed;

        goDirection = Direction[Random.Range(0, Direction.Count)];  
        
        archer.CheckShouldFlip(goDirection);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        archer.SetVelocityX(goDirection*archer.archerData.walkSpeed);
        if (isAnimationFinish)
        {
            archer.StateMachine.ChangeState(archer.ArcherIdleSate);
        }
    }
}
