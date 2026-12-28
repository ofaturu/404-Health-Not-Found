
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // ==========================================
    // MOVEMENT SETTINGS
    // ==========================================

    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpSpeed = 8f;
    public float fallThreshold = -10f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float lavaDamage = 10f;

    private float direction;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float platformExitGraceTimer;

    private Rigidbody2D mc;
    private SpriteRenderer spriteRenderer;
    private Animator playerAnimation;
    private PlayerRespawnSystem respawnSystem;
    private PlayerHealth playerHealth;

    private Vector3 fallbackRespawnPoint;


    // ==========================================
    // GROUND CHECK
    // ==========================================

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isTouchingGround;
    private bool wasTouchingGround;
    private bool groundStateInitialized;
    private float footstepTimer;
    [SerializeField] private float footstepInterval = 0.28f;


    // ==========================================
    // MOVING PLATFORM
    // ==========================================

    [Header("Moving Platform")]
    [SerializeField] private string movingPlatformTag = "MovingPlatform";

    private Transform currentPlatform;
    private Vector3 lastPlatformPosition;

    private bool isStandingOnMovingPlatform;


    // ==========================================
    // COMBAT SETTINGS
    // ==========================================

    [Header("Combat Settings")]
    public GameObject laptopPrefab;
    public Transform throwPoint;

    public bool canMove = true;


    // ==========================================
    // INITIALIZATION
    // ==========================================

    private void Awake()
    {
        mc = GetComponent<Rigidbody2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();

        playerAnimation = GetComponent<Animator>();

        respawnSystem = GetComponent<PlayerRespawnSystem>();

        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        fallbackRespawnPoint = transform.position;
    }


    // ==========================================
    // UPDATE
    // ==========================================

    private void Update()
    {
        if (mc == null)
            return;

        // Horizontal Input
        direction = canMove
            ? Input.GetAxisRaw("Horizontal")
            : 0f;


        // Ground Detection
        bool groundDetected = false;

        if (groundCheck != null)
        {
            groundDetected = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        isTouchingGround =
            groundDetected || isStandingOnMovingPlatform;

        if (isTouchingGround)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (platformExitGraceTimer > 0f)
        {
            platformExitGraceTimer -= Time.deltaTime;
            if (platformExitGraceTimer <= 0f)
            {
                currentPlatform = null;
                isStandingOnMovingPlatform = false;
            }
        }

        if (canMove && Input.GetButtonDown("Jump"))
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (!groundStateInitialized)
        {
            wasTouchingGround = isTouchingGround;
            groundStateInitialized = true;
        }
        else
        {
            if (!wasTouchingGround && isTouchingGround && mc.linearVelocity.y <= 0.5f)
            {
                AudioManager.Instance?.PlayLand();
            }
            wasTouchingGround = isTouchingGround;
        }

        if (canMove && isTouchingGround && Mathf.Abs(direction) > 0.1f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                AudioManager.Instance?.PlayFootstep();
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f;
        }


        // Jump (with Coyote Time & Jump Buffer)
        if (canMove &&
            jumpBufferTimer > 0f &&
            coyoteTimer > 0f)
        {
            mc.linearVelocity = new Vector2(
                mc.linearVelocity.x,
                jumpSpeed
            );

            coyoteTimer = 0f;
            jumpBufferTimer = 0f;

            // Release Moving Platform
            currentPlatform = null;
            platformExitGraceTimer = 0f;
            isStandingOnMovingPlatform = false;
            isTouchingGround = false;

            AudioManager.Instance?.PlayJump();
        }

        // Variable Jump Height
        if (canMove &&
            Input.GetButtonUp("Jump") &&
            mc.linearVelocity.y > 0f)
        {
            mc.linearVelocity = new Vector2(
                mc.linearVelocity.x,
                mc.linearVelocity.y * jumpCutMultiplier
            );
        }


        // Character Flip
        if (spriteRenderer != null)
        {
            if (direction < 0f)
            {
                spriteRenderer.flipX = true;
            }
            else if (direction > 0f)
            {
                spriteRenderer.flipX = false;
            }
        }


        // Fall Detection
        if (transform.position.y < fallThreshold)
        {
            Respawn();
            return;
        }


        // Update Animation
        UpdateAnimation();
    }


    // ==========================================
    // FIXED UPDATE
    // ==========================================

    private void FixedUpdate()
    {
        if (mc == null)
            return;

        float horizontalVelocity = canMove
            ? direction * speed
            : 0f;


        // ======================================
        // FOLLOW MOVING PLATFORM
        // ======================================

        if (currentPlatform != null &&
            isStandingOnMovingPlatform)
        {
            Vector3 currentPosition = currentPlatform.position;

            Vector3 platformDelta =
                currentPosition - lastPlatformPosition;

            // Move player according to platform movement.
            if (platformDelta.sqrMagnitude > 0f)
            {
                mc.position += new Vector2(
                    platformDelta.x,
                    platformDelta.y
                );
            }

            lastPlatformPosition = currentPosition;
        }


        // ======================================
        // PLAYER MOVEMENT
        // ======================================

        mc.linearVelocity = new Vector2(
            horizontalVelocity,
            mc.linearVelocity.y
        );
    }


    // ==========================================
    // ANIMATION
    // ==========================================

    private void UpdateAnimation()
    {
        if (playerAnimation == null || mc == null)
            return;

        playerAnimation.SetFloat(
            "Speed",
            Mathf.Abs(mc.linearVelocity.x)
        );

        playerAnimation.SetBool(
            "OnGround",
            isTouchingGround
        );
    }


    // ==========================================
    // FIND MOVING PLATFORM
    // ==========================================

    private Transform FindMovingPlatform(Transform target)
    {
        Transform current = target;

        while (current != null)
        {
            if (current.CompareTag(movingPlatformTag))
            {
                return current;
            }

            current = current.parent;
        }

        return null;
    }


    // ==========================================
    // COLLISION ENTER
    // ==========================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckMovingPlatform(collision);
    }


    // ==========================================
    // COLLISION STAY
    // ==========================================

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckMovingPlatform(collision);
    }


    // ==========================================
    // COLLISION EXIT
    // ==========================================

    private void OnCollisionExit2D(Collision2D collision)
    {
        Transform platform =
            FindMovingPlatform(collision.collider.transform);

        if (platform != null && currentPlatform == platform)
        {
            platformExitGraceTimer = 0.08f;
        }
    }


    // ==========================================
    // CHECK MOVING PLATFORM
    // ==========================================

    private void CheckMovingPlatform(Collision2D collision)
    {
        Transform platform =
            FindMovingPlatform(collision.collider.transform);

        if (platform == null)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // Detect contact from upper surface.
            if (contact.normal.y > 0.5f)
            {
                if (currentPlatform != platform)
                {
                    currentPlatform = platform;

                    lastPlatformPosition = platform.position;
                }

                platformExitGraceTimer = 0f;
                isStandingOnMovingPlatform = true;

                return;
            }
        }
    }


    // ==========================================
    // TRIGGER DETECTION
    // ==========================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lava"))
        {
            if (playerHealth != null && lavaDamage > 0f)
            {
                playerHealth.TakeDamage(lavaDamage);
                if (playerHealth.IsDead)
                    return;
            }

            Respawn();
        }
    }


    // ==========================================
    // RESPAWN
    // ==========================================

    public void Respawn()
    {
        currentPlatform = null;
        platformExitGraceTimer = 0f;
        isStandingOnMovingPlatform = false;
        isTouchingGround = false;
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;
        direction = 0f;

        if (respawnSystem != null)
        {
            respawnSystem.RespawnPlayer();
            return;
        }

        if (mc != null)
        {
            mc.linearVelocity = Vector2.zero;
            mc.angularVelocity = 0f;
            mc.position = fallbackRespawnPoint;
        }
        else
        {
            transform.position = fallbackRespawnPoint;
        }

        Debug.Log("Player Respawned!");
        AudioManager.Instance?.PlayRespawn();
    }


    // ==========================================
    // THROW LAPTOP
    // ==========================================

    public void ThrowLaptop()
    {
        if (laptopPrefab != null && throwPoint != null)
        {
            Instantiate(
                laptopPrefab,
                throwPoint.position,
                Quaternion.identity
            );
        }
        else
        {
            Debug.LogWarning(
                "Laptop Prefab atau Throw Point belum diatur!"
            );
        }
    }


    // ==========================================
    // GROUND CHECK GIZMOS
    // ==========================================

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
