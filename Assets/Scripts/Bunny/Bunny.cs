using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
public class Bunny : MonoBehaviour
{
    #region 状态机
    public BunnyStateMachine stateMachine {  get; private set; }
    // TODO:加入其他状态 
    public BunnyIdleState IdleState { get; private set; }
    public BunnyWalkState WalkState { get; private set; }
    public BunnyDeathState DeathState { get; private set; }
    [SerializeField]
    private BunnyData bunnyData;
    #endregion

    #region 组件
    public Animator animator { get; private set; }
    public Rigidbody2D rigidbody2d { get; private set; }
    
    //public ObjectPool<GameObject> pool;
    #endregion

    #region 动态参数
    [SerializeField]
    public Vector2 currentVelocity;
    public int FacingDirection { get; private set; }
    #endregion

    private void OnEnable()
    {
        EventHandler.NightTimeEvent += OnNightTimeEvent;
    }

    private void OnDisable()
    {
        EventHandler.NightTimeEvent -= OnNightTimeEvent;
    }

    private void OnNightTimeEvent()
    {
        //pool.Release(gameObject);
        Debug.Log("消失");
        rigidbody2d.velocity=Vector2.zero;
        gameObject.SetActive(false);
        //Destroy(this.gameObject);
    }

    #region  周期函数

    private void Awake()
    {
        stateMachine=new BunnyStateMachine();

        IdleState = new BunnyIdleState(this, stateMachine, bunnyData, "idle");
        WalkState = new BunnyWalkState(this, stateMachine, bunnyData,"walk");
        DeathState = new BunnyDeathState(this, stateMachine, bunnyData, "death");
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        rigidbody2d = GetComponent<Rigidbody2D>();

        FacingDirection = -1;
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
    public void SetVelocityX(float velocity)
    {
        rigidbody2d.velocity = new Vector2(velocity, rigidbody2d.velocity.y);
    }
    #endregion

    #region  Check功能函数
    public void CheckShoudFilp(int goDirection)
    {
        if (goDirection != 0 && goDirection != FacingDirection)
        {
            Flip();
        }
    }

    #endregion

    #region 其他函数
    private void AnimationTigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    private void AnimationFinishTrigger()
    {
        stateMachine.currentState.AnimationFinishTrigger();
    }

    private void Flip()
    {
        FacingDirection = FacingDirection * -1;
        transform.localScale = new Vector3(-FacingDirection, 1, 1);
    }

    #endregion
}
