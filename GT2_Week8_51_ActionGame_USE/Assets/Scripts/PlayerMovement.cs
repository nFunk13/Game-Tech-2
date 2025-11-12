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
    [SerializeField] private int jumpCounter = 0;

    //Dashing
    [SerializeField] private bool canDash = false;
    [SerializeField] private bool shouldDash = false;
    [SerializeField] private float dashSpeed = 10f;
    private float dashCooldown = 5f;
    [SerializeField] private float dashTimer = 0f;

    //Wall Jumping
    [SerializeField] private bool wallJump = false;
    [SerializeField] private bool ableToWallJump = false;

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
        playerControls = new PlayerControls();
        playerControls.Player.Move.performed += ctx => movement = ctx.ReadValue<Vector2>();
        playerControls.Player.Jump.performed += emty => OnJump();
        playerControls.Player.Dash.performed += emty => CheckDash();
        audioSource = GetComponent<AudioSource>();
    }

    void OnJump()
    {
        if (isGrounded || jumpCounter < 2)
        {
            shouldJump = true;
        }
    }

    private void WinCheck()
    {
        if (timer.getRemainingTime() <= 0)
        {
            SceneManager.LoadScene("WinScene");
        }
    }

    void CheckJump()
    {
        if (shouldJump && isGrounded)
        {
            Jump();
        }
    }

    void Jump()
    {
        audioSource.clip = jumpSoundEffect;
        audioSource.Play();
        shouldJump = false;
        rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
        jumpCounter++;
    }

    private void Start()
    {
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        health = maxHealth;
    }

    private void Update()
    {
        RotatePlayer();
        CheckGround();
        OnDash();

        if (isGrounded)
        {
            canDash = true;
            jumpCounter = 0;
        }

        LoseGame();
        WinCheck();
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);
    }

    private void FixedUpdate()
    {
        Move();
        CheckJump();
        ResetDash();
        wallJumping();
    }

    void Move()
    {
        if (isGrounded)
        {
            rb.linearDamping = drag;
        }
        else
        {
            rb.linearDamping = drag/2;
        }
        moveDirection = orientation.forward * movement.y + orientation.right * movement.x;
        rb.AddForce(moveDirection.normalized * moveSpeed, ForceMode.Force);
    }

    void RotatePlayer()
    {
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
        if (isGrounded)
        {
            shouldDash = true;
        }
    }

    private void CheckDash()
    {
        if(shouldDash && canDash)
        {
            Dash();
        }
    }

    private void Dash()
    {
        if (canDash && shouldDash)
        {
            audioSource.clip = dashSoundEffect;
            audioSource.Play();
            canDash = false;
            shouldDash = false;
            rb.AddForce(mainCamera.forward * dashSpeed, ForceMode.Force);
            dashTimer = 0f;
        }
    }

    private void ResetDash()
    {
        while (dashTimer < dashCooldown)
        {
            dashTimer += Time.deltaTime;
        }
        canDash = true;
    }

    public void canWallJump(bool wallJumpStatus)
    {
        wallJump = wallJumpStatus;
    }

    public void wallJumping()
    {
        if (wallJump && ableToWallJump)
        {
            wallJump = false;
            ableToWallJump = false;
            rb.AddForce(playerObject.forward * 500, ForceMode.Impulse);
        }
    }

    public float getMaxHealth()
    {
        return maxHealth;
    }

    public float getHealth()
    {
        return health;
    }

    public void decreaseHealth(float decreaseValue)
    {
        audioSource.clip = damageSoundEffect;
        audioSource.Play();
        health -= decreaseValue;
    }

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