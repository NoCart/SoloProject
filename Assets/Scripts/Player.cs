using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Stats

    public float speed = 5.0f;

    public float gravity = 5f;

    public PlayerCamera playerCamera;

    [NonSerialized] public Vector2 rawInputVector;
    [NonSerialized] public Vector2 mouseDelta;
    [NonSerialized] public bool jumpPressed;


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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
