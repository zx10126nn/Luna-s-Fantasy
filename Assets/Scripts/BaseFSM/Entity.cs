using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    // 所需组件
    [Header("所需组件")]
    public Rigidbody2D rigidbody2d;
    public Animator animator;

    protected virtual void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
}
