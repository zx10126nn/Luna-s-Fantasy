using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer : Entity
{
    // 加入状态机
    public ArcherStateMachine StateMachine;
    public ArcherData archerData;

    public ArcherIdleSate ArcherIdleSate;
    public ArcherWalkState ArcherWalkState;
    public ArcheAttackState ArcheAttackState;
    //public 

    // 检测组件
    public Physics2DRaycastCheck rabbitCheck;
    public Physics2DRaycastCheck monsterCheck;

    [Header("游戏动态参数")]
    public int FacingDirection;
    public Vector2 currentVelocity;
    public float attackTimeCount;
    public bool canAttack;

    private void Awake()
    {
        StateMachine=new ArcherStateMachine();

        ArcherIdleSate = new ArcherIdleSate(this, "idle");
        ArcherWalkState = new ArcherWalkState(this, "walk");
        ArcheAttackState = new ArcheAttackState(this, "attack");
    }

    protected override void Start()
    {
        base.Start();

        Physics2DRaycastCheck[] physics2DRaycasts = GetComponents<Physics2DRaycastCheck>();
        rabbitCheck = Array.Find(physics2DRaycasts, c => c.checkName == "Rabbit");
        monsterCheck = Array.Find(physics2DRaycasts, c => c.checkName == "Monster");

        if (rabbitCheck == null) Debug.LogError("RabbitCheck寄了");
        if (monsterCheck == null) Debug.LogError("MonsterCheck寄了");


        FacingDirection = 1;
        StateMachine.InitiaLize(ArcherIdleSate);
        attackTimeCount = archerData.attackInterval;
    }

    private void Update()
    {
        StateMachine.currentState.LogicUpdate();
        if (!canAttack)
        {
            attackTimeCount -= Time.deltaTime;
            if (attackTimeCount <= 0)
            {
                canAttack = true;
                attackTimeCount = archerData.attackInterval;
            }
        }
    }

    private void FixedUpdate()
    {
        currentVelocity=rigidbody2d.velocity;
        StateMachine.currentState.PhysicsUpdate();
    }

    // Set函数
    public void SetVelocityX(float velocity)
    {
        rigidbody2d.velocity = new Vector2(velocity, rigidbody2d.velocity.y);
    }

    // Check函数
    public void CheckShouldFlip(int gpDirection)
    {
        if(gpDirection!=0&& gpDirection != FacingDirection)
        {
            Flip();
        }
    }

    public void CheckRabbit()
    {
        //return Physics2D.Raycast()
    }

    // 其他函数
    private void Flip()
    {
        FacingDirection *= -1;
        transform.localScale=new Vector3(FacingDirection,1,1);
    }

    private void AnimationTigger()
    {
        StateMachine.currentState.AnimationTrigger();
    }

    private void AnimationFinishTrigger()
    {
        StateMachine.currentState.AnimationFinishTrigger();
    }
}
