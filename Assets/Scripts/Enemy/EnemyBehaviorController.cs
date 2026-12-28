using System.Collections;
using UnityEngine;

public class EnemyBehaviorController : MonoBehaviour
{
    [Header("Visual & Color")]
    [SerializeField] private bool applyCustomColor = true;
    [SerializeField] private Color enemyColor = Color.green;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Ambush / Sudden Appear")]
    [SerializeField] private bool appearOnTrigger = true;
    [SerializeField] private float triggerRadius = 4.5f;
    [SerializeField] private float popInDuration = 0.28f;
    [SerializeField] private float quizEnableDelay = 0.15f;
    [SerializeField] private bool spawnAppearParticles = true;

    [Header("Smooth Random Patrol (Left & Right)")]
    [SerializeField] private bool enablePatrol = true;
    [SerializeField] private float patrolLeftDistance = 2.2f;
    [SerializeField] private float patrolRightDistance = 2.2f;
    [SerializeField] private float moveSpeed = 1.6f;
    [SerializeField] private float smoothTime = 0.35f;
    [SerializeField] private Vector2 walkDurationRange = new Vector2(1.1f, 2.6f);
    [SerializeField] private Vector2 pauseDurationRange = new Vector2(0.4f, 1.2f);
    [SerializeField] private bool flipSpriteByDirection = true;
    [SerializeField] private bool spriteFacesRightByDefault = true;

    private Vector3 originPosition;
    private Vector3 baseScale;
    private Transform playerTransform;
    private Collider2D[] enemyColliders;
    private Rigidbody2D enemyRb;
    private Animator enemyAnimator;

    private bool hasAppeared;
    private bool isPoppingIn;
    private float currentVelocityX;
    private float targetVelocityX;
    private float stateTimer;
    private bool isPausedState;
    private int moveDirection = 1;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<Animator>();

        enemyRb = GetComponent<Rigidbody2D>();
        if (enemyRb == null)
            enemyRb = GetComponentInChildren<Rigidbody2D>();

        if (enemyRb != null)
        {
            enemyRb.bodyType = RigidbodyType2D.Kinematic;
            enemyRb.gravityScale = 0f;
            enemyRb.linearVelocity = Vector2.zero;
        }

        enemyColliders = GetComponentsInChildren<Collider2D>(true);
        originPosition = transform.position;
        baseScale = transform.localScale;

        ApplyColor();

        if (appearOnTrigger)
        {
            HideBeforeAmbush();
        }
        else
        {
            hasAppeared = true;
            PickNextPatrolState(false);
        }
    }

    private void OnValidate()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        ApplyColor();

        triggerRadius = Mathf.Max(0.5f, triggerRadius);
        patrolLeftDistance = Mathf.Max(0f, patrolLeftDistance);
        patrolRightDistance = Mathf.Max(0f, patrolRightDistance);
        moveSpeed = Mathf.Max(0f, moveSpeed);
        smoothTime = Mathf.Max(0.05f, smoothTime);
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerTransform = playerObj.transform;

        SnapToPlatform();
    }

    private void SnapToPlatform()
    {
        Vector2 origin = new Vector2(transform.position.x, transform.position.y + 0.5f);
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, 4f);
        float bestY = float.MinValue;
        bool found = false;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i].collider;
            if (col == null || col.isTrigger)
                continue;

            if (col.transform == transform || col.transform.IsChildOf(transform))
                continue;

            if (col.CompareTag("Player"))
                continue;

            if (hits[i].point.y > bestY)
            {
                bestY = hits[i].point.y;
                found = true;
            }
        }

        if (found)
        {
            float bottomOffset = 0.9f;
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Bounds sb = spriteRenderer.sprite.bounds;
                bottomOffset = (sb.extents.y - sb.center.y) * Mathf.Abs(transform.lossyScale.y);
            }

            Vector3 p = transform.position;
            p.y = bestY + bottomOffset;
            transform.position = p;
            originPosition = p;
        }
    }

    private void Update()
    {
        if (!hasAppeared)
        {
            CheckAmbushTrigger();
            return;
        }

        if (isPoppingIn || !enablePatrol)
            return;

        if (QuizManager.Instance != null && QuizManager.Instance.IsQuizActive())
            return;

        UpdateSmoothPatrol();
    }

    public void ApplyColor()
    {
        if (spriteRenderer == null)
            return;

        if (spriteRenderer.sortingOrder < 4)
            spriteRenderer.sortingOrder = 4;

        if (applyCustomColor)
            spriteRenderer.color = enemyColor;
    }

    private void HideBeforeAmbush()
    {
        hasAppeared = false;

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (enemyRb != null)
        {
            enemyRb.linearVelocity = Vector2.zero;
            enemyRb.simulated = false;
        }

        SetQuizCollidersEnabled(false);
    }

    private void CheckAmbushTrigger()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                playerTransform = playerObj.transform;
            else
                return;
        }

        float dx = Mathf.Abs(transform.position.x - playerTransform.position.x);
        float dy = Mathf.Abs(transform.position.y - playerTransform.position.y);
        if (dx <= triggerRadius && dy <= triggerRadius + 2.5f)
        {
            StartCoroutine(AppearRoutine());
        }
    }

    private IEnumerator AppearRoutine()
    {
        hasAppeared = true;
        isPoppingIn = true;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (spawnAppearParticles)
            SpawnBurstEffect();

        float elapsed = 0f;
        transform.localScale = Vector3.zero;

        while (elapsed < popInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, popInDuration));
            float easeOutBack = 1f + 2.2f * Mathf.Pow(t - 1f, 3f) + 1.2f * Mathf.Pow(t - 1f, 2f);
            transform.localScale = baseScale * Mathf.Max(0f, easeOutBack);
            yield return null;
        }

        transform.localScale = baseScale;

        if (quizEnableDelay > 0f)
            yield return new WaitForSeconds(quizEnableDelay);

        SetQuizCollidersEnabled(true);
        if (enemyRb != null)
        {
            enemyRb.linearVelocity = Vector2.zero;
            enemyRb.simulated = true;
        }
        isPoppingIn = false;
        PickNextPatrolState(false);
    }

    private void SetQuizCollidersEnabled(bool enabledState)
    {
        if (enemyColliders == null)
            return;

        for (int i = 0; i < enemyColliders.Length; i++)
        {
            if (enemyColliders[i] != null)
                enemyColliders[i].enabled = enabledState;
        }
    }

    private void UpdateSmoothPatrol()
    {
        float minX = originPosition.x - patrolLeftDistance;
        float maxX = originPosition.x + patrolRightDistance;

        if (maxX - minX < 0.05f)
            return;

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            PickNextPatrolState(!isPausedState);
        }

        float posX = transform.position.x;

        if (!isPausedState)
        {
            if (posX <= minX && moveDirection < 0)
            {
                moveDirection = 1;
                PickNextPatrolState(true);
            }
            else if (posX >= maxX && moveDirection > 0)
            {
                moveDirection = -1;
                PickNextPatrolState(true);
            }
            else if (!HasGroundAhead(moveDirection))
            {
                moveDirection = -moveDirection;
                PickNextPatrolState(true);
            }
        }

        float desiredVel = isPausedState ? 0f : moveDirection * moveSpeed;
        float smoothedVel = Mathf.SmoothDamp(
            currentVelocityX,
            desiredVel,
            ref targetVelocityX,
            smoothTime
        );
        currentVelocityX = smoothedVel;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + smoothedVel * Time.deltaTime, minX, maxX);
        transform.position = pos;

        if (flipSpriteByDirection && spriteRenderer != null && Mathf.Abs(smoothedVel) > 0.08f)
        {
            bool movingRight = smoothedVel > 0f;
            spriteRenderer.flipX = spriteFacesRightByDefault ? !movingRight : movingRight;
        }
    }

    private bool HasGroundAhead(int dir)
    {
        Vector2 origin = new Vector2(transform.position.x + dir * 0.6f, transform.position.y);
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, 1.8f);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i].collider;
            if (col == null || col.isTrigger)
                continue;

            if (col.transform == transform || col.transform.IsChildOf(transform))
                continue;

            if (col.CompareTag("Player"))
                continue;

            return true;
        }
        return false;
    }

    private void PickNextPatrolState(bool pauseNext)
    {
        isPausedState = pauseNext;

        if (isPausedState)
        {
            float minPause = Mathf.Min(pauseDurationRange.x, pauseDurationRange.y);
            float maxPause = Mathf.Max(pauseDurationRange.x, pauseDurationRange.y);
            stateTimer = Random.Range(minPause, maxPause);
        }
        else
        {
            float posX = transform.position.x;
            float minX = originPosition.x - patrolLeftDistance;
            float maxX = originPosition.x + patrolRightDistance;

            if (posX <= minX + 0.15f)
                moveDirection = 1;
            else if (posX >= maxX - 0.15f)
                moveDirection = -1;
            else
                moveDirection = Random.value < 0.5f ? -1 : 1;

            float minWalk = Mathf.Min(walkDurationRange.x, walkDurationRange.y);
            float maxWalk = Mathf.Max(walkDurationRange.x, walkDurationRange.y);
            stateTimer = Random.Range(minWalk, maxWalk);
        }
    }

    private void SpawnBurstEffect()
    {
        GameObject fx = new GameObject("AmbushBurstFX");
        fx.transform.position = transform.position;

        ParticleSystem ps = fx.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.45f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        main.startColor = new ParticleSystem.MinMaxGradient(enemyColor, Color.white);
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.35f;

        ParticleSystemRenderer renderer = fx.GetComponent<ParticleSystemRenderer>();
        if (renderer != null && spriteRenderer != null)
        {
            renderer.sortingLayerID = spriteRenderer.sortingLayerID;
            renderer.sortingOrder = spriteRenderer.sortingOrder + 1;
            Material mat = new Material(Shader.Find("Sprites/Default"));
            renderer.material = mat;
        }

        ps.Play();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? originPosition : transform.position;

        Gizmos.color = Color.cyan;
        Vector3 left = center + Vector3.left * patrolLeftDistance;
        Vector3 right = center + Vector3.right * patrolRightDistance;
        Gizmos.DrawLine(left, right);
        Gizmos.DrawSphere(left, 0.1f);
        Gizmos.DrawSphere(right, 0.1f);

        if (appearOnTrigger)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
        }
    }
}
