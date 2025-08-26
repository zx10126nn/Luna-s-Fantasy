using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Physics2DRaycastCheck : MonoBehaviour
{
    public string checkName;

    public Transform checkPoint;

    public Vector2 direction;

    public float maxDistance;

    public LayerMask checkLayer;

    public virtual bool Check()
    {
        return Physics2D.Raycast(checkPoint.position, checkPoint.lossyScale*direction, maxDistance, checkLayer);
    }

    private void OnDrawGizmosSelected()
    {
        //Gizmos.color=new Color()
        //Gizmos.DrawSphere((Vector2)checkPoint.position, maxDistance);
        Gizmos.DrawRay(checkPoint.position, checkPoint.lossyScale *direction * maxDistance);
        //Debug.DrawRay(checkPoint.position, direction * maxDistance);
    }
}
