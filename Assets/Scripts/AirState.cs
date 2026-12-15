using UnityEngine;

public class AirState : State
{
    public override void Enter()
    {
        rb.freezeRotation = false;
        rb.AddForce(new Vector3(0, 50, 0), ForceMode.Impulse);
    }
    public override void Exit()
    {

    }
    public override void StateFixedUpdate()
    {
        rb.linearVelocity += Vector3.down * player.gravity * Time.deltaTime;
    }

    public override void StateUpdate()
    {

    }
    public override void OnCollision(Collision collision)
    {
        stateMachine.TransitionTo(GetComponent<CrashState>());
    }
}
