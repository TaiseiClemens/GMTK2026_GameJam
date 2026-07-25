using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlatformerPlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float inputBufferTime = 0.2f;
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float wallJumpLockout = 0.15f;
    [SerializeField] private float gravity; 
    [SerializeField] private int itemsCollected = 0;
    [SerializeField] private float totalTime = 60f;
    [SerializeField] private TextMeshProUGUI itemsCollectedText;
    [SerializeField] private TextMeshProUGUI timerText;
    public InputActionAsset InputActions;

    private Vector2 moveInput;
    private float wallJumpMovementBuffer = 0f;
    private float inputBuffer = 0f;

    private float groundCoyoteCounter = 0f;
    private float wallCoyoteCounter = 0f;
    private int wallCoyoteSide = 0;   // +1 = wall on right, -1 = wall on left
    private float wallJumpLockoutCounter = 0f;
    private float timer = 0f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private InputAction moveAction;
    private InputAction jumpAction;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        moveAction = InputActions.FindActionMap("Player").FindAction("Move");
        jumpAction = InputActions.FindActionMap("Player").FindAction("Jump");
    }

    void Start()
    {
        timer = totalTime;
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        bool grounded = IsGrounded();
        bool rightWall = OnRightWall();
        bool leftWall = OnLeftWall();

        // --- UI ---

        timerText.text = "Time Left: " + Mathf.Max(0, Mathf.RoundToInt(timer)) + "s";
        itemsCollectedText.text = "Items Collected: " + itemsCollected;

        // --- Timers ---

        if (inputBuffer > 0f) inputBuffer -= Time.deltaTime;
        if (wallJumpLockoutCounter > 0f) wallJumpLockoutCounter -= Time.deltaTime;

        if (grounded)
            groundCoyoteCounter = coyoteTime;
        else
            groundCoyoteCounter -= Time.deltaTime;

        if (!grounded && (rightWall || leftWall) && wallJumpLockoutCounter <= 0f)
        {
            wallCoyoteCounter = coyoteTime;
            wallCoyoteSide = rightWall ? 1 : -1;
        }
        else
        {
            wallCoyoteCounter -= Time.deltaTime;
        }

        if (wallJumpMovementBuffer > 0f)
            wallJumpMovementBuffer -= Time.deltaTime * 2f;

        // --- Horizontal movement ---
        if (wallJumpMovementBuffer <= 0f)
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x * wallJumpMovementBuffer
                    + moveInput.x * moveSpeed * (1f - wallJumpMovementBuffer),
                rb.linearVelocity.y);
        }

        // --- Jump input ---
        if (jumpAction.WasPressedThisFrame())
        {
            inputBuffer = inputBufferTime;
        }

        if (inputBuffer > 0f)
        {
            if (groundCoyoteCounter > 0f)
            {
                Jump();
                inputBuffer = 0f;
                groundCoyoteCounter = 0f;
                wallCoyoteCounter = 0f;
            }
            else if (wallCoyoteCounter > 0f)
            {
                WallJump(-wallCoyoteSide);
                inputBuffer = 0f;
                wallCoyoteCounter = 0f;
                groundCoyoteCounter = 0f;
            }
        }

        // --- Wall slide ---
        if (!grounded && (rightWall || leftWall)
            && rb.linearVelocity.y < 0f && wallJumpLockoutCounter <= 0f)
        {
            if (rightWall)
                rb.linearVelocity = new Vector2(Mathf.Min(rb.linearVelocity.x, 0f), -2f);
            else
                rb.linearVelocity = new Vector2(Mathf.Max(rb.linearVelocity.x, 0f), -2f);
        }

        // --- Gravity ---
        if (!grounded)
        {
            rb.linearVelocity += new Vector2(0f, gravity * Time.deltaTime);
        }

        // --- Wall Resolution ---
        if (leftWall && rb.linearVelocity.x < 0)
            rb.linearVelocityX = 0;

        if (rightWall && rb.linearVelocity.x > 0)
            rb.linearVelocityX = 0;
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void WallJump(int direction)
    {
        rb.linearVelocity = new Vector2(direction * jumpForce, jumpForce);
        wallJumpMovementBuffer = 1f;
        wallJumpLockoutCounter = wallJumpLockout;
    }

    private bool IsGrounded()
    {
        return BoxCastCheck(Vector2.down, 0.05f);
    }

    private bool OnRightWall()
    {
        return BoxCastCheck(Vector2.right, 0.05f);
    }

    private bool OnLeftWall()
    {
        return BoxCastCheck(Vector2.left, 0.05f);
    }

    private bool BoxCastCheck(Vector2 direction, float distance)
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            direction,
            distance,
            groundLayer
        );
        return hit.collider != null;
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<CollectableItem>() != null)
        {
            itemsCollected += 1;
            Destroy(collision.gameObject);
        }
    }
}