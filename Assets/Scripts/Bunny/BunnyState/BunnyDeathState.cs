using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunnyDeathState : BunnyState
{
    public BunnyDeathState(Bunny bunny, BunnyStateMachine bunnyStateMachine, BunnyData bunnyData, string animBoolName) : base(bunny, bunnyStateMachine, bunnyData, animBoolName)
    {
    }
}
