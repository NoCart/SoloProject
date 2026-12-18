using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Stats

    public float speed = 5.0f;

    public float gravity = 5f;

    public PlayerCamera playerCamera;

    // Hidden stuff

    private Collision lastCollision;

    //public float onGroundSpherecastRadius;

    // Gameobjects

    //public Transform feetPosition;

    // UI

    [NonSerialized] public Vector2 rawInputVector;
    [NonSerialized] public Vector2 mouseDelta;
    [NonSerialized] public bool jumpPressed;


    // UI System Functions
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


    // Built in Functions
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EndingWall") == true)
        {
            GameManager.EndGame(true);
        }
        else if (collision.gameObject.CompareTag("KillArea") == true)
        {
            GameManager.EndGame(false);
        }
        lastCollision = collision;
    }

    //public void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.blue;
    //    Gizmos.DrawSphere(feetPosition.position, onGroundSpherecastRadius);
    //}

    // Helper Functions

    public Collision GetLastCollision()
    {
        return lastCollision;
    }

    //public bool isOnGround()
    //{
    //    return Physics.SphereCast(new Ray(feetPosition.position, -transform.up), onGroundSpherecastRadius, 0.1f);
    //}

}
