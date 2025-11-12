using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Splines.Interpolators;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    PlayerControls playerControls;
    [SerializeField] Vector2 movement;

    [SerializeField] private Transform orientation;
    [SerializeField] private Transform playerObject;
    [SerializeField] private Transform mainCamera;

    [SerializeField] private Rigidbody rb;
    float rotationSpeed = 7f;

    // Moving
    public float moveSpeed = 3f;
    Vector3 moveDirection;
    public float drag = 5f;

    //Jumping
    [SerializeField] private bool isGrounded = false;
    [SerializeField] private Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] public float jumpSpeed = 10f;
    [SerializeField] bool shouldJump = false;

    //Dashing
    [SerializeField] private bool canDash = false;
    [SerializeField] private bool shouldDash = false;
    [SerializeField] private float dashSpeed = 10f;
    private float dashCooldown = 5f;
    [SerializeField] private float dashTimer = 0f;

    // Health
    private float maxHealth = 2;
    private float health = 2;

    // Timer
    [SerializeField] Timer timer;

    // SFX
    private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSoundEffect;
    [SerializeField] private AudioClip damageSoundEffect;
    [SerializeField] private AudioClip dashSoundEffect;

    private void Awake()
    {
        // Initalizing the palyer controls and audio source
        playerControls = new PlayerControls();
        playerControls.Player.Move.performed += ctx => movement = ctx.ReadValue<Vector2>();
        playerControls.Player.Jump.performed += emty => OnJump();
        playerControls.Player.Dash.performed += emty => CheckDash();
        audioSource = GetComponent<AudioSource>();
    }

    // Checks if on the ground
    void OnJump()
    {
        if (isGrounded)
        {
            shouldJump = true;
        }
    }

    // Checks if the win condition has been met
    private void WinCheck()
    {
        if (timer.getRemainingTime() <= 0)
        {
            // Loads the Win scene by name
            SceneManager.LoadScene("WinScene");
        }
    }

    // Checks wheather or not the player should jump
    void CheckJump()
    {
        if (shouldJump && isGrounded)
        {
            // Calls jump
            Jump();
        }
    }

    // Performs the jump
    void Jump()
    {
        // Players the jump sound effect
        audioSource.clip = jumpSoundEffect;
        audioSource.Play();
        shouldJump = false;
        rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
    }

    private void Start()
    {
        // Freezes the rotation
        rb.freezeRotation = true;
        // Hides and locks the cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Sets the players health to the maximum health value
        health = maxHealth;
    }

    private void Update()
    {
        // Calls Rotate Player
        RotatePlayer();
        // Calls CheckGround
        CheckGround();
        // Calls OnDash
        OnDash();

        // sets can dash to true when grounded
        if (isGrounded)
        {
            canDash = true;
        }

        // Calls Lose Game
        LoseGame();
        // Calls WinCheck
        WinCheck();
    }

    // Checks if the player character is grounded
    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);
    }

    private void FixedUpdate()
    {
        // Calls Move
        Move();
        // Calls CheckJump
        CheckJump();
        // Calls ResetDash
        ResetDash();
    }

    void Move()
    {
        // Checks if the player is grounded and sets the drag accordingly
        if (isGrounded)
        {
            rb.linearDamping = drag;
        }
        else
        {
            rb.linearDamping = drag/2;
        }
        // gets the move direction based on the forward direction of orientation
        moveDirection = orientation.forward * movement.y + orientation.right * movement.x;
        // Adds force in the direction the player is looking
        rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.Force);
    }

    void RotatePlayer()
    {
        // Sets the direction the player object is looking
        Vector3 viewDirection = transform.position - new Vector3(mainCamera.position.x, transform.position.y, mainCamera.position.z);
        orientation.forward = viewDirection.normalized;
        Vector3 inputDirection = (orientation.forward * movement.y) + (orientation.right * movement.x);

        if (inputDirection != Vector3.zero)
        {
            playerObject.forward = Vector3.Slerp(playerObject.forward, inputDirection.normalized, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnDash()
    {
        // Checks if the has the ability to dash
        if (isGrounded)
        {
            shouldDash = true;
        }
    }

    private void CheckDash()
    {
        // Checks if the player can and should dash
        if(shouldDash && canDash)
        {
            Dash();
        }
    }

    private void Dash()
    {
        if (canDash && shouldDash)
        {
            // Plays the audio for dashing
            audioSource.clip = dashSoundEffect;
            audioSource.Play();

            // Sets can and should dash to false
            canDash = false;
            shouldDash = false;
            
            // Adds force in the direction the player is looking
            rb.AddForce(playerObject.forward * dashSpeed, ForceMode.Impulse);
        }
    }

    private void ResetDash()
    {
        // Sets when the player can dash
        while (dashTimer < dashCooldown)
        {
            dashTimer += Time.deltaTime;
        }
        canDash = true;
    }

    // Gets the maximum health of the player
    public float getMaxHealth()
    {
        return maxHealth;
    }

    // Gets the current health of the player
    public float getHealth()
    {
        return health;
    }

    // Decreases player health
    public void decreaseHealth(float decreaseValue)
    {
        // Plays audio clip when the player is damaged
        audioSource.clip = damageSoundEffect;
        audioSource.Play();
        health -= decreaseValue;
    }

    // Loads the lose scene when the lose condition is met
    private void LoseGame()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene("LoseScene");
        }
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }
}