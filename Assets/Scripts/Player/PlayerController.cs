using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region 状态机
    public PlayerStateMachine stateMachine {  get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerInAirState InAirState { get; private set; }
    public PlayerLandState LandState { get; private set; }

    [SerializeField]
    private PlayerData playerData;
    #endregion

    #region 组件
    public PlayerInputHandler inputHandler { get; private set; }
    public Animator animator { get; private set; }
    public Rigidbody2D rigidbody2d { get; private set; }
    #endregion

    #region 检查点组件
    [SerializeField]
    private Transform groundCheck;
    #endregion

    #region 动态参数 
    [SerializeField]
    public Vector2 currentVelocity;
    public int FacingDirection { get; private set; }
    [SerializeField]
    private Vector2 workspace;
    #endregion

    #region 周期函数
    private void Awake()
    {
        stateMachine = new PlayerStateMachine();

        IdleState = new PlayerIdleState(this, stateMachine, playerData, "idle");
        MoveState = new PlayerMoveState(this, stateMachine, playerData, "move");
        JumpState = new PlayerJumpState(this, stateMachine, playerData, "inAir");
        InAirState = new PlayerInAirState(this, stateMachine, playerData, "inAir");
        LandState = new PlayerLandState(this, stateMachine, playerData, "land");
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        rigidbody2d = GetComponent<Rigidbody2D>();
        inputHandler = GetComponent<PlayerInputHandler>();

        FacingDirection = 1;
        // TODO: init statemachine
        stateMachine.Initalize(IdleState);
    }

    private void Update()
    {
        stateMachine.currentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        currentVelocity=rigidbody2d.velocity;
        stateMachine.currentState.PhysicsUpdate();
    }
    #endregion

    #region Set功能函数
    // 设置X移动
    public void SetMove()
    {
        //rigidbody2d.velocity=new()
    }

    // 设置X速度
    public void SetVelocityX(float velocity)
    {
        //workspace.Set(veloctity,currentVelocity.y);
        //rigidbody2d.velocity = workspace;
        //currentVelocity = workspace;

        //workspace.Set(veloctity, rigidbody2d.velocity.y);
        //rigidbody2d.velocity = workspace;
        rigidbody2d.velocity = new Vector2(velocity, rigidbody2d.velocity.y);
    }

    // 设置Y速度
    public void SetVelocityY(float velocity)
    {
        //workspace.Set(currentVelocity.x,velocity);
        //rigidbody2d.velocity = workspace;
        //currentVelocity = rigidbody2d.velocity;

        //workspace.Set(rigidbody2d.velocity.x, velocity);
        //rigidbody2d.velocity = workspace;
        rigidbody2d.velocity=new Vector2(rigidbody2d.velocity.x,velocity);
    }

    // 设置2维速度
    public void SetVelocityXY(float  velocityX, float velocityY)
    {
        workspace.Set(velocityX, velocityY);
        rigidbody2d.velocity = workspace;
        currentVelocity = rigidbody2d.velocity;
    }

    // 设置Y方向力
    public void SetForceY(float jumpForce)
    {
        rigidbody2d.AddForce(transform.up*jumpForce, ForceMode2D.Impulse);
    }
    #endregion

    #region Check功能函数
    // 检测地面
    public bool CheckIsTouchGround()
    {
        return Physics2D.OverlapCircle(groundCheck.position, playerData.groundCheckRadius, playerData.whatIsGround);
    }

    // 检测是否翻转
    public void CheckIfShouldFilp(int xInput)
    {
        if (xInput != 0&&xInput!=FacingDirection)
        {
            Flip();
        }
    }
    #endregion

    #region 其他功能函数
    private void AnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    private void AnimationFinishTrigger()
    {
        stateMachine.currentState.AnimationFinishTrigger();
    }

    // 翻转
    private void Flip()
    {
        FacingDirection = FacingDirection * -1;
        transform.localScale=new Vector3(FacingDirection,1,1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawSphere(groundCheck.position, playerData.groundCheckRadius);
    }
    #endregion
}
