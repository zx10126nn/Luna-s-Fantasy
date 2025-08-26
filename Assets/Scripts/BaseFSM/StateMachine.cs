using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public State currentState;

    public void InitiaLize(State startingState)
    {
        currentState = startingState;
        currentState.OnEnter();
    }

    public void ChangeState(State newState)
    {
        currentState.OnExit();
        currentState = newState;
        currentState.OnEnter();
    }
}
