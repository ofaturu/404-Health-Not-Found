
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement Settings")]
    [SerializeField] private Vector2 moveOffset = new Vector2(3f, 0f);
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitAtPoint = 0.5f;

    public Vector3 PlatformDelta { get; private set; }

    private Rigidbody2D rb;

    private Vector2 positionA;
    private Vector2 positionB;
    private Vector2 targetPosition;

    private float waitTimer;
    private bool movingToB = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        positionA = pointA != null
            ? (Vector2)pointA.position
            : (Vector2)transform.position;

        positionB = pointB != null
            ? (Vector2)pointB.position
            : positionA + moveOffset;

        transform.position = new Vector3(positionA.x, positionA.y, transform.position.z);
        rb.position = positionA;

        targetPosition = positionB;
        PlatformDelta = Vector3.zero;
    }

    private void FixedUpdate()
    {
        Vector2 previousPosition = rb.position;
        Vector2 nextPosition = previousPosition;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
        }
        else
        {
            nextPosition = Vector2.MoveTowards(
                previousPosition,
                targetPosition,
                moveSpeed * Time.fixedDeltaTime
            );

            if (Vector2.Distance(nextPosition, targetPosition) <= 0.001f)
            {
                nextPosition = targetPosition;

                waitTimer = waitAtPoint;

                movingToB = !movingToB;

                targetPosition = movingToB
                    ? positionB
                    : positionA;
            }
        }

        // Hitung perpindahan platform pada physics timestep.
        PlatformDelta = nextPosition - previousPosition;

        // Gerakkan Rigidbody2D platform.
        rb.MovePosition(nextPosition);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 a = pointA != null
            ? pointA.position
            : transform.position;

        Vector3 b = pointB != null
            ? pointB.position
            : a + (Vector3)moveOffset;

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireSphere(a, 0.12f);
        Gizmos.DrawWireSphere(b, 0.12f);
    }
}
