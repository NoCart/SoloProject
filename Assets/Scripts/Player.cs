using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// --- OVERVIEW ---
/*

The player class contains the player's stats, and handles the effects of collisions (such as impact sounds) and calls game manager functions.
The player class also is responsible for handling all non ui button input, since there can only be one player input component.
Most of the player movement is handled by the state machine states.
The player requires ambience data, player camera, state machine, spawn point, sound manager, player input, and rigid body to work properly.

*/

public class Player : MonoBehaviour
{
    // --- Sounds ---

    public AudioClip lightImpactSound;
    public AudioClip heavyImpactSound;
    public AudioClip massiveImpactSound;

    // --- Scriptable Objects ---

    public AmbienceData ambienceData;

    // --- Stats ---

    public float speed = 5.0f;
    public float jumpForce = 50f;

    public PlayerCamera playerCamera;

    public RunStats runStats;

    public float acceleration;

    // Prevent player from leaving map
    public float killDistance = 600f;

    // --- Hidden stuff ---

    private Collision lastCollision;

    private bool dead = false;

    private Vector3 spawnPoint = Vector3.zero;

    // --- Gameobjects ---

    private StateMachine stateMachine;
    private Rigidbody rb;

    // --- UI ---

    [NonSerialized] public Vector2 rawInputVector;
    [NonSerialized] public Vector2 mouseDelta;
    [NonSerialized] public bool jumpPressed;


    // --- UI System Functions ---

    // Tells the game manager to open and close shop
    public void OnShopButton() {
        print("SHOP PRESSED");
        GameManager.ToggleShopMenu();
    }

    // Tells the game manager to end game
    public void OnResetButton()
    {
        GameManager.EndGame(false);
    }

    // Movement with WASD
    public void OnMove(InputValue value)
    {
        rawInputVector = value.Get<Vector2>();
    }

    // Sends mouse data to player camera (since it cant have its own input component)
    public void OnLook(InputValue value)
    {
        mouseDelta = value.Get<Vector2>();
        playerCamera.setDelta(mouseDelta);

    }

    // Jump with space

    public void OnJump(InputValue value)
    {
        jumpPressed = value.Get<float>() != 0f;
    }

    // Built in Functions

    // Connect unityActions to functions and get component variables
    private void Awake()
    {
        GameManager.gameEnd += OnGameOver;
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        stateMachine = GetComponent<StateMachine>();
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        GameManager.respawnPlayer += Respawn;
        spawnPoint = transform.position;
    }

    // Check if out of bounds and update ambience data for accurate wind sounds
    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, spawnPoint) >= killDistance)
        {
            runStats.distanceTraveled = killDistance;
            GameManager.EndGame(false);
        }
        ambienceData.playerSpeed = rb.linearVelocity.magnitude;
    }

    // Handle collisions
    public void OnCollisionEnter(Collision collision)
    {
        // if player is dead don't update score or call events
        if (dead) { return; }

        // Handle damage and forces from super ramps
        float damage = collision.impulse.magnitude;
        
        if (collision.gameObject.CompareTag("SuperRamp"))
        {
            print("HIT RAMP");
            damage += 100;
            if (stateMachine.GetState() is WalkState)
            {
                stateMachine.TransitionTo(GetComponent<CrashState>());
            }
            GameManager.PlaySoundAt(transform.position, massiveImpactSound, (int)SoundManager.SoundTypes.Impact);
            rb.AddForce(collision.gameObject.transform.forward * 100f, ForceMode.Impulse);
        }

        print(damage);
        runStats.damage += damage;

        // Play collision sounds based on damage
        if (damage > 100)
        {
            GameManager.PlaySoundAt(transform.position, heavyImpactSound, (int)SoundManager.SoundTypes.Impact);
        }
        else if (damage > 30) {
            GameManager.PlaySoundAt(transform.position, lightImpactSound, (int)SoundManager.SoundTypes.Impact);
        }
           
        // Update distance traveled
        runStats.distanceTraveled = Vector3.Distance(transform.position, spawnPoint);

        // Check if game should end
        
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

    // Disconnect signals
    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameOver;
        GameManager.respawnPlayer -= Respawn;
        GameManager.openMainMenu -= OnMainMenuOpen;
        GameManager.closeMainMenu -= OnMainMenuClose;
    }

    // --- Game Manager Events ---

    public void OnGameOver()
    {
        // Prevents more game over events
        stateMachine.frozen = true;
        dead = true;
    }

    // --- Helper functions ---
    public Collision GetLastCollision()
    {
        return lastCollision;
    }

    public bool IsOnGround()
    {
        return Physics.SphereCast(new Ray(transform.position, Vector3.down), 0.5f, 0.7f);
    }

    public void Respawn()
    {
        // Respawns the player and unlocks cursor
        rb.position = spawnPoint;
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
        // Resets the player but prevents movement
        rb.position = spawnPoint;
        rb.linearVelocity = Vector3.zero;
        stateMachine.TransitionTo(GetComponent<WalkState>());
        stateMachine.frozen = true;
        dead = true;
    }

    public void OnMainMenuClose()
    {
        // unlocks player movement and cursor
        stateMachine.frozen = false;
        dead = false;
        runStats.distanceTraveled = 0f;
        runStats.damage = 0f;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
