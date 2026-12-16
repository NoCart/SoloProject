using System;
using UnityEngine;

public class State : MonoBehaviour
{

    [NonSerialized] public StateMachine stateMachine;
    [NonSerialized] public Rigidbody rb;
    [NonSerialized] public Player player;

    public virtual void Start()
    {
        player = GetComponent<Player>();
        rb = GetComponent<Rigidbody>();
        stateMachine = GetComponent<StateMachine>();
    }

    public virtual void Enter()
    {

    }
    public virtual void Exit()
    {

    }
    public virtual void StateFixedUpdate()
    {
        
    }

    public virtual void StateUpdate()
    {

    }

    public virtual void OnCollision(Collision collision)
    {

    }

}
