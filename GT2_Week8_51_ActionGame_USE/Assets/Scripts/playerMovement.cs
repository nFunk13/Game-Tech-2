using UnityEngine;

public class playerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    [SerializeField] private float moveSpeed = 5f;


    [SerializeField] float playerHeight;

    private Vector3 moveDirection;
    private float rotationY;

    Rigidbody rb;
    [SerializeField] Vector3 jumpForce = new Vector3(0f, 500f, 0f);

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        handleMovement();
    }

    private void handleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveDirection = new Vector3(horizontal * moveSpeed, rb.linearVelocity.y, vertical * moveSpeed);

        rb.linearVelocity = moveDirection;

        if (Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(jumpForce, ForceMode.Impulse);
        }
    }
}