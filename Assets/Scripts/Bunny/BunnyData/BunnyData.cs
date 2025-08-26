using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="newBunnyData",menuName ="Data/Bunny Data/Base Data")]
public class BunnyData : ScriptableObject
{
    [Header("idle")]
    public float idleTime = 3;

    [Header("walk")]
    public float walkSpeed = 5;
}
