using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsCheck : MonoBehaviour
{
    [Header("参数")]
    public bool isGround;
    public float checkRadius;
    public LayerMask groundLayer;


    public Vector2 offsetPostion;

    // Update is called once per frame
    void Update()
    {
        Check();
    }

    private void Check()
    {
        // 检测地面
        isGround= Physics2D.OverlapCircle((Vector2)this.transform.position+offsetPostion, checkRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawSphere((Vector2)this.transform.position + offsetPostion, checkRadius);
    }
}
