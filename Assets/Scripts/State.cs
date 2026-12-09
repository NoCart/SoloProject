using System;
using UnityEngine;

public class State : MonoBehaviour
{

    [NonSerialized] public StateMachine stateMachine;

    public void Start()
    {
        // We don't need to worry about state machine being null because the state code should not be run without a state machine
        stateMachine = GetComponent<StateMachine>();
    }

    public void Enter()
    {

    }
    public void Exit()
    {

    }
    public void StateFixedUpdate()
    {
        
    }

    public void StateUpdate()
    {

    }

}
