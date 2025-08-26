using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("所需组件:代码配置")]
    public PlayerInputController inputController;

    [Header("所需组件:手动配置")]
    public Rigidbody2D rigidbody2d;
    public PhysicsCheck physicsCheck;

    [Header("参数")]
    public float speed;
    public float jumpForce;

    [Header("游戏动态参数")]
    public Vector2 inputDirection;

    private void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        inputController=new PlayerInputController();    // 实例化InputSystem
        inputController.Player.Jump.started += Jump;
    }
    private void OnEnable()
    {
        inputController.Enable();
    }

    private void OnDisable()
    {
        inputController.Disable();
    }

    private void Update()
    {
        inputDirection = inputController.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        // 速度更改，位置移动
        //rigidbody2d.velocity = new Vector2(inputDirection.x * speed * Time.deltaTime,rigidbody2d.velocity.y);
        rigidbody2d.velocity = new Vector2(inputDirection.x * speed,rigidbody2d.velocity.y);
        // 设置角色翻转
        if (inputDirection.x != 0)
        {
            int faceDir = inputDirection.x > 0 ? 1 : -1;
            this.transform.localScale = new Vector3(faceDir, 1, 1);
        }
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (physicsCheck.isGround)
        {
            rigidbody2d.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    
}
