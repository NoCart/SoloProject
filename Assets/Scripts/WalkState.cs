using UnityEngine;

public class WalkState : State
{
   
    public override void Enter()
    {
        transform.rotation = new Quaternion(0, 0, 0, 1);
        GetComponent<Rigidbody>().freezeRotation = true;
    }
    
    public override void Exit()
    {

    }
    public override void StateFixedUpdate()
    {
        // Get direction

        Vector3 direction = player.playerCamera.getRotation().eulerAngles;

        // GroundMovement

        Vector2 normalizedInputVector = Vector2.Normalize(player.rawInputVector);
        rb.linearVelocity = Quaternion.AngleAxis(direction.y, Vector3.up) * new Vector3(normalizedInputVector.x * player.speed, rb.linearVelocity.y, normalizedInputVector.y * player.speed);

        if (player.jumpPressed)
        {
            stateMachine.TransitionTo(GetComponent<AirState>());
        }

        if (Mathf.Abs(rb.linearVelocity.y) > 0.1f)
        {
            stateMachine.TransitionTo(GetComponent<AirState>());
        }

        // Gravity

        //rb.linearVelocity += Vector3.down * player.gravity * Time.deltaTime;

    }
}
