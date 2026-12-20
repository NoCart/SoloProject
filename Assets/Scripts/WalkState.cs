using Unity.VisualScripting;
using UnityEngine;

public class WalkState : State
{

    Vector3 preRotVelocity = Vector3.zero;
    Quaternion uprightAngle = new Quaternion(0, 0, 0, 1);
    Vector3 initialPoint = Vector3.zero;
    Vector2 GroundVelocity = Vector2.zero;


    public override void Enter()
    {
        //rb.rotation = uprightAngle;
        //GetComponent<Rigidbody>().freezeRotation = true;
    }
    
    public override void Exit()
    {

    }
    public override void StateFixedUpdate()
    {
        rb.linearVelocity = preRotVelocity;
        //rb.position = Vector3.Lerp(rb.position, rb.position + new Vector3(0, 1f * Mathf.Sin(rb.rotation.z), 0), 20f * Time.deltaTime);
        rb.rotation = Quaternion.Lerp(rb.rotation, uprightAngle, 20f * Time.deltaTime);
        //transform.position = Vector3.Lerp(transform.position, transform.position + new Vector3(0, initialPoint.y + 1f, 0), 0.1f * Time.deltaTime);
        // Get direction

        Vector3 direction = player.playerCamera.getRotation().eulerAngles;

        // GroundMovement

        Vector2 normalizedInputVector = Vector2.Normalize(player.rawInputVector);

         
        GroundVelocity = Vector2.Lerp(GroundVelocity, new Vector2(normalizedInputVector.x * player.speed, normalizedInputVector.y * player.speed), Time.deltaTime * player.acceleration);
        if (normalizedInputVector == Vector2.zero)
        {
            GroundVelocity = Vector2.zero;
        }
        
        rb.linearVelocity = Quaternion.AngleAxis(direction.y, Vector3.up) * new Vector3(GroundVelocity.x, rb.linearVelocity.y, GroundVelocity.y);

        if (player.jumpPressed)
        {
            stateMachine.TransitionTo(GetComponent<AirState>());
        }

        if (player.IsOnGround() == false)
        {
            stateMachine.TransitionTo(GetComponent<AirState>());
        }
        preRotVelocity = rb.linearVelocity;

        // Gravity

        //rb.linearVelocity += Vector3.down * player.gravity * Time.deltaTime;

    }
}
