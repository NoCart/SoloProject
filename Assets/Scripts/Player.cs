using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Sounds

    public AudioClip lightImpactSound;
    public AudioClip heavyImpactSound;

    // Stats

    public float speed = 5.0f;

    public float gravity = 5f;

    public PlayerCamera playerCamera;

    public RunStats runStats;

    // Hidden stuff

    private Collision lastCollision;

    private bool dead = false;

    private Vector3 spawnPoint = Vector3.zero;

    private StateMachine stateMachine;
    private Rigidbody rb;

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
        jumpPressed = value.Get<float>() != 0f;
    }

    private void Awake()
    {
        GameManager.gameEnd += OnGameOver;
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        GameManager.respawnPlayer += Respawn;
        stateMachine = GetComponent<StateMachine>();
        rb = GetComponent<Rigidbody>();
        spawnPoint = transform.position;
    }

    // Built in Functions
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (dead) { return; }
        float damage = collision.impulse.magnitude;
        print(damage);
        runStats.damage += damage;
        if (damage > 100)
        {
            GameManager.PlaySoundAt(transform.position, heavyImpactSound, (int)SoundManager.SoundTypes.Impact);
        }
        else if (damage > 30) {
            GameManager.PlaySoundAt(transform.position, lightImpactSound, (int)SoundManager.SoundTypes.Impact);
        }
            runStats.distanceTraveled = Vector3.Distance(transform.position, spawnPoint);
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

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameOver;
        GameManager.respawnPlayer -= Respawn;
        GameManager.openMainMenu -= OnMainMenuOpen;
    }

    // Game Manager Events

    public void OnGameOver()
    {
        stateMachine.frozen = true;
        dead = true;
    }
    
    // Helper functions
    public Collision GetLastCollision()
    {
        return lastCollision;
    }

    //public bool isOnGround()
    //{
    //    return Physics.SphereCast(new Ray(feetPosition.position, -transform.up), onGroundSpherecastRadius, 0.1f);
    //}

    public void Respawn()
    {
        transform.position = spawnPoint;
        rb.linearVelocity = Vector3.zero;
        stateMachine.TransitionTo(GetComponent<WalkState>());
        stateMachine.frozen = false;
        dead = false;
        runStats.distanceTraveled = 0f;
        runStats.damage = 0f;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnMainMenuOpen()
    {
        transform.position = spawnPoint;
        rb.linearVelocity = Vector3.zero;
        stateMachine.TransitionTo(GetComponent<WalkState>());
        stateMachine.frozen = true;
        dead = true;
    }

    public void OnMainMenuClose()
    {
        stateMachine.frozen = false;
        dead = false;
        runStats.distanceTraveled = 0f;
        runStats.damage = 0f;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
