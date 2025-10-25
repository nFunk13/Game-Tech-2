using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

public class playerMovement : MonoBehaviour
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
    [SerializeField] private bool canDash = true;
    [SerializeField] private bool shouldDash = false;
    [SerializeField] private float dashSpeed = 10f;
    private float dashCooldown = 5f;
    [SerializeField] private float dashTimer = 0f;


    private void Awake()
    {
        playerControls = new PlayerControls();
        playerControls.Player.Move.performed += ctx => movement = ctx.ReadValue<Vector2>();
        playerControls.Player.Jump.performed += emty => OnJump();
        playerControls.Player.Dash.performed += emty => CheckDash();
    }

    void OnJump()
    {
        if (isGrounded)
        {
            shouldJump = true;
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
        shouldJump = false;
        rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
    }

    private void Start()
    {
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        RotatePlayer();
        CheckGround();
        OnDash();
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
        Debug.Log(dashTimer);
        Debug.Log(dashCooldown);
    }

    void Move()
    {
        if (isGrounded)
        {
            rb.linearDamping = drag;
        }
        else
        {
            rb.linearDamping = 0f;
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
            canDash = false;
            rb.AddForce(playerObject.forward * dashSpeed, ForceMode.Force);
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

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }
}