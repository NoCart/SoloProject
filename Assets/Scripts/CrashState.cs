using UnityEngine;

public class CrashState : State
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float crashDuration;
    float impactTime;
    public override void Enter()
    {
        crashDuration = rb.linearVelocity.magnitude;
        impactTime = Time.time;
        rb.freezeRotation = false;
    }
    public override void Exit()
    {

    }
    public override void StateFixedUpdate()
    {
        if (crashDuration < Time.time - impactTime) { 
            
        }
        rb.linearVelocity += Vector3.down * player.gravity * Time.deltaTime;
    }

    public override void StateUpdate()
    {

    }
    public override void OnCollision(Collision collision)
    {
        if (collision.contacts[0].normal == Vector3.up) /*https://discussions.unity.com/t/getting-the-normals-of-the-surfaces-at-a-collision-point/701954*/
        { 
            stateMachine.TransitionTo(GetComponent<WalkState>());
        }
        else
        {
            rb.AddForce(new Vector3(0, 50, 0), ForceMode.Impulse);
        }



    }
}
