using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newArcherData",menuName ="Data/ArcherData/BaseData")]
public class ArcherData : ScriptableObject
{
    [Header("idle")]
    public float idleTime;

    [Header("walk")]
    public float walkSpeed;

    [Header("attack")]
    public float attackInterval;

}
