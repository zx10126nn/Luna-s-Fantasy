using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunnyStateMachine
{
    public BunnyState currentState {  get; private set; }

    public void Initalize(BunnyState startState)
    {
        currentState = startState;
        currentState.OnEnter();
    }

    public void ChangeState(BunnyState newState)
    {
        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter();
    }
}
