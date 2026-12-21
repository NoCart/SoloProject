using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Sounds

    public AudioClip lightImpactSound;
    public AudioClip heavyImpactSound;
    public AudioClip massiveImpactSound;

    // Scriptable Objects

    public AmbienceData ambienceData;

    // Stats

    public float speed = 5.0f;

    public float gravity = 5f;

    public PlayerCamera playerCamera;

    public RunStats runStats;

    public float acceleration;

    // Prevent player from leaving map
    public float killDistance = 600f;

    // Hidden stuff

    private Collision lastCollision;

    private bool dead = false;

    private Vector3 spawnPoint = Vector3.zero;

    private StateMachine stateMachine;
    private Rigidbody rb;

    //public float onGroundSpherecastRadius;

    // Gameobjects

    // UI

    [NonSerialized] public Vector2 rawInputVector;
    [NonSerialized] public Vector2 mouseDelta;
    [NonSerialized] public bool jumpPressed;


    // UI System Functions

    public void OnShopButton() {
        print("SHOP PRESSED");
        GameManager.ToggleShopMenu();
    }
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
        stateMachine = GetComponent<StateMachine>();
        rb = GetComponent<Rigidbody>();
    }

    // Built in Functions
    void Start()
    {
        GameManager.respawnPlayer += Respawn;
        spawnPoint = transform.position;
    }

    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, spawnPoint) >= killDistance)
        {
            runStats.distanceTraveled = killDistance;
            GameManager.EndGame(false);
        }
        ambienceData.playerSpeed = rb.linearVelocity.magnitude;
    }

    // Update is called once per frame

    public void OnCollisionEnter(Collision collision)
    {

        if (dead) { return; }

        float damage = collision.impulse.magnitude;
        
        if (collision.gameObject.CompareTag("SuperRamp")) /*https://discussions.unity.com/t/getting-the-normals-of-the-surfaces-at-a-collision-point/701954*/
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

    public bool IsOnGround()
    {
        return Physics.SphereCast(new Ray(transform.position, Vector3.down), 0.5f, 0.7f);
    }

    public void Respawn()
    {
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
        rb.position = spawnPoint;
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
