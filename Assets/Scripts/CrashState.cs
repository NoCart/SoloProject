using UnityEngine;
using UnityEngine.XR;

public class CrashState : State
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //float crashDuration;
    float impactTime;
    public override void Enter()
    {
        //crashDuration = rb.linearVelocity.magnitude;
        //print("Crash Duration: " +  crashDuration);

        Collision lastCollision = player.GetLastCollision();

        impactTime = Time.time;
        rb.freezeRotation = false;
    }
    public override void Exit()
    {

    }
    public override void StateFixedUpdate()
    {
        if (Mathf.Abs(rb.linearVelocity.y) <= 0.01)
        {
            rb.linearDamping = 0.5f;
        }
        else
        {
            rb.linearDamping = 0;
        }
        if (rb.linearVelocity.magnitude < 1f)
        {
                rb.linearDamping = 0;
                if (player.IsOnGround())
                {
                    stateMachine.TransitionTo(GetComponent<WalkState>());
                }
                else
                {
                    stateMachine.TransitionTo(GetComponent<AirState>());
                }
        }
        //rb.linearVelocity += Vector3.down * player.gravity * Time.deltaTime;
    }

    public override void StateUpdate()
    {

    }
    public override void OnCollision(Collision collision)
    {
        //if (collision.gameObject.CompareTag("SuperRamp")) /*https://discussions.unity.com/t/getting-the-normals-of-the-surfaces-at-a-collision-point/701954*/
        //{
         //   print("HIT RAMP");
          //  rb.AddForce(collision.gameObject.transform.forward * 100f, ForceMode.Impulse);
        //}
        //else
        //{
            //rb.AddForce(-rb.linearVelocity / 2, ForceMode.Impulse);
        //}



    }
}
