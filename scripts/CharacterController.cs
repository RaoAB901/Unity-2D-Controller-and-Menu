using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;             // assign in Inspector (child under Player)
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;             // set to the Ground layer in Inspector

    Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read input in Update
        moveInput = Input.GetAxisRaw("Horizontal"); // -1,0,1 for snappy response
        if (Input.GetButtonDown("Jump") && isGrounded)
            jumpRequested = true;
    }

    void FixedUpdate()
    {
        // Ground check using OverlapCircle
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        else
            isGrounded = false;

        // Apply horizontal movement and jump in physics step.
#if UNITY_6000_0_OR_NEWER
        // Unity 6 uses linearVelocity naming
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpRequested = false;
        }
#else
        // Older Unity versions use velocity
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (jumpRequested)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpRequested = false;
        }
#endif
    }

    // Visualize the groundCheck circle in the Editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
