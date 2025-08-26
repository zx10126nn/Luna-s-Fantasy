using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newPlayerData",menuName ="Data/Player Date/Base Data")]
public class PlayerData : ScriptableObject
{
    [Header("Move State")]
    public float movementVelocity = 10f;

    [Header("Jump State")]
    public float jumpVelocity = 15f;
    public float fallVelocity = 0.5f;

    public float jumpForce = 13.5f;

    [Header("Check Variable")]
    public float groundCheckRadius=0.3f;
    public LayerMask whatIsGround;
}
