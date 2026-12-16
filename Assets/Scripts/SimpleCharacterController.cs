using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class SimpleCharacterController : MonoBehaviour
{

    // Stats

    public float speed = 5.0f;

    
    // Reworked to use unity physics engine
    public float gravity = 5f;

    // Components

    private Rigidbody rb;
    // Refrences

    public PlayerCamera playerCamera;

    // Input variables
    Vector2 rawInputVector;
    Vector2 mouseDelta;
    bool jumpPressed;
    public void OnMove(InputValue value)
    {
        rawInputVector = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        mouseDelta = value.Get<Vector2>();
        playerCamera.setDelta(mouseDelta);
        
    }

    public void OnJump(InputValue value)
    {
        print(value.Get<float>());
        jumpPressed = value.Get<float>() != 0f;
    }



    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    void FixedUpdate()
    {
        // Get direction

        Vector3 direction = playerCamera.getRotation().eulerAngles;

        // GroundMovement

        Vector2 normalizedInputVector = Vector2.Normalize(rawInputVector);
        rb.linearVelocity = Quaternion.AngleAxis(direction.y, Vector3.up) * new Vector3(normalizedInputVector.x * speed, rb.linearVelocity.y, normalizedInputVector.y * speed);

        if (jumpPressed) {
            rb.AddForce(transform.up * 100);
        }

        // Gravity

        rb.linearVelocity +=  Vector3.down * gravity * Time.deltaTime;

    }
}
