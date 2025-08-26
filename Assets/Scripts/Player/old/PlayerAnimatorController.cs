using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [Header("所需组件")]
    public Animator animator;
    public Rigidbody2D rigidbody2d;
    public PhysicsCheck physicsCheck;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rigidbody2d = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SetAnimation();
    }

    public void SetAnimation()
    {
        animator.SetFloat("speed",Mathf.Abs(rigidbody2d.velocity.x));
        //animator.SetFloat("jump", Mathf.Abs(rigidbody2d.velocity.y));
        //animator.SetBool("isGround", physicsCheck.isGround);
    }
}
