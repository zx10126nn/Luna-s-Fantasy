using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherIdleSate : State
{
    public Archer archer;
    public float idleTime;
    public float TimeCount;

    public bool isDetectRabbit;
    public ArcherIdleSate(Archer entity, string animationBoolName) : base(entity, animationBoolName)
    {
    }

    public override void OnEnter()
    {
        archer = entity as Archer;

        base.OnEnter();
        //        entity.animator.SetBool(animationBoolName, true);
        //        startTime = Time.time;
        //#if UNITY_EDITOR
        //        Debug.Log(animationBoolName);
        //#endif
        //        isAnimationFinish = false;

        //        DoCheck();

        archer.rigidbody2d.velocity=Vector2.zero;
        idleTime= archer.archerData.idleTime;
        TimeCount=idleTime;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        TimeCount-=Time.deltaTime;


        if (isDetectRabbit&&archer.canAttack)
        {
            Debug.Log("发现Rabbit");
            archer.StateMachine.ChangeState(archer.ArcheAttackState);
        }
        if (TimeCount <= 0)
        {
            archer.StateMachine.ChangeState(archer.ArcherWalkState);
        }
    }

    public override void DoCheck()
    {
        base.DoCheck();
        //if (archer.rabbitCheck.Check())
        //{
        //    Debug.Log("发现Rabbit");
        //    isDetectRabbit = true;
        //}

        isDetectRabbit = archer.rabbitCheck.Check();
    }

}
