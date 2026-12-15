
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnemyQuizTrigger : MonoBehaviour
{
    [Header("Enemy Information")]
    [SerializeField] private string enemyName = "Slime";
    [SerializeField] private Sprite enemySprite;

    [TextArea(2, 4)]
    [SerializeField]
    private string enemyDialogue = "Aku akan menguji pengetahuanmu!";

    [Header("Question Bank")]
    [SerializeField] private QuizQuestionBank questionBank;

    [Header("Enemy Settings")]
    [SerializeField] private bool disableColliderOnDefeat = true;

    [Header("Death Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string deathStateName = "enemy_dead";

    [Header("Physics")]
    [SerializeField] private Rigidbody2D enemyRigidbody;

    public UnityEvent onEnemyDefeated;

    public string EnemyName => enemyName;
    public Sprite EnemySprite => enemySprite;
    public string EnemyDialogue => enemyDialogue;

    private bool defeated;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (enemyRigidbody == null)
            enemyRigidbody = GetComponent<Rigidbody2D>();

        if (enemyRigidbody == null)
            enemyRigidbody = GetComponentInChildren<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (defeated || !other.CompareTag("Player"))
            return;

        if (QuizManager.Instance == null)
        {
            Debug.LogWarning("QuizManager tidak ditemukan!");
            return;
        }

        QuizManager.Instance.StartEncounter(this, questionBank);
    }

    public void DefeatEnemy(Action onDeathFinished = null)
    {
        if (defeated)
            return;

        defeated = true;

        // Hentikan gerakan dan gravitasi enemy.
        if (enemyRigidbody != null)
        {
            enemyRigidbody.linearVelocity = Vector2.zero;
            enemyRigidbody.angularVelocity = 0f;
            enemyRigidbody.simulated = false;
        }

        // Nonaktifkan seluruh collider enemy.
        if (disableColliderOnDefeat)
        {
            Collider2D[] colliders =
                GetComponentsInChildren<Collider2D>();

            foreach (Collider2D col in colliders)
                col.enabled = false;
        }

        onEnemyDefeated?.Invoke();
        AudioManager.Instance?.PlayEnemyDefeat();

        if (animator != null && animator.isActiveAndEnabled)
        {
            StartCoroutine(PlayDeathAnimation(onDeathFinished));
        }
        else
        {
            Debug.LogWarning("Animator enemy tidak ditemukan atau tidak aktif!");

            onDeathFinished?.Invoke();
            gameObject.SetActive(false);
        }

        Debug.Log(enemyName + " berhasil dikalahkan!");
    }


    private IEnumerator PlayDeathAnimation(System.Action onDeathFinished)
    {
        if (animator == null || !animator.isActiveAndEnabled)
        {
            FinishDeath(onDeathFinished);
            yield break;
        }

        // Mainkan animasi death.
        animator.Play(deathStateName, 0, 0f);

        yield return null;

        float timeout = 2f;
        float elapsed = 0f;

        // Tunggu sampai state death terdeteksi.
        while (!animator.GetCurrentAnimatorStateInfo(0)
                   .IsName(deathStateName))
        {
            elapsed += Time.deltaTime;

            if (elapsed >= timeout)
            {
                Debug.LogWarning(
                    "State " + deathStateName +
                    " tidak ditemukan. Periksa nama state Animator."
                );

                FinishDeath(onDeathFinished);
                yield break;
            }

            yield return null;
        }

        // Ambil durasi animasi.
        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        float deathDuration =
            state.length / Mathf.Max(state.speed, 0.01f);

        // Tunggu animasi selesai.
        yield return new WaitForSeconds(deathDuration);

        FinishDeath(onDeathFinished);
    }

    private void FinishDeath(System.Action onDeathFinished)
    {
        // Tutup UI dan pulihkan gerakan Milo.
        onDeathFinished?.Invoke();

        // Hilangkan Slime.
        gameObject.SetActive(false);
    }

}
