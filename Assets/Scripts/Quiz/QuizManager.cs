
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance { get; private set; }

    [Header("Enemy Encounter Panel")]
    [SerializeField] private GameObject encounterPanel;
    [SerializeField] private Image enemyImage;
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text questionText;

    [Header("Answer Buttons")]
    [SerializeField] private Button answerButtonA;
    [SerializeField] private Button answerButtonB;
    [SerializeField] private TMP_Text answerTextA;
    [SerializeField] private TMP_Text answerTextB;

    [Header("Feedback UI")]
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text explanationText;

    [Header("Player")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Damage Settings")]
    [SerializeField] private float wrongAnswerDamage = 20f;

    [Header("Coffee Streak Reward")]
    [SerializeField] private CoffeeInventory coffeeInventory;
    [SerializeField] private int streakRequiredForCoffee = 3;

    private Dictionary<QuizQuestionBank, Queue<int>>
        shuffledQuestions = new Dictionary<QuizQuestionBank, Queue<int>>();

    private QuizQuestion currentQuestion;
    private EnemyQuizTrigger currentEnemy;

    private bool quizActive;
    private bool damageAlreadyApplied;
    private bool isCompleting;
    private int consecutiveCorrectAnswers;

    // ==========================================
    // INITIALIZATION
    // ==========================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (encounterPanel != null)
            encounterPanel.SetActive(false);

        HideFeedback();
    }

    // ==========================================
    // START ENCOUNTER
    // ==========================================

    public void StartEncounter(
        EnemyQuizTrigger enemy,
        QuizQuestionBank bank)
    {
        if (quizActive || enemy == null || bank == null)
            return;

        if (bank.questions == null || bank.questions.Length == 0)
        {
            Debug.LogWarning("Question Bank kosong!");
            return;
        }

        if (encounterPanel == null ||
            answerButtonA == null ||
            answerButtonB == null ||
            questionText == null)
        {
            Debug.LogError("Quiz UI belum terhubung!");
            return;
        }

        if (player == null)
        {
            Debug.LogError(
                "PlayerController belum dihubungkan di QuizManager!"
            );
            return;
        }

        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth belum dihubungkan!");
            return;
        }

        currentEnemy = enemy;
        quizActive = true;
        damageAlreadyApplied = false;
        isCompleting = false;

        // Kunci gerakan Milo selama encounter.
        player.canMove = false;

        if (enemyImage != null)
            enemyImage.sprite = enemy.EnemySprite;

        if (enemyNameText != null)
            enemyNameText.text = enemy.EnemyName;

        if (dialogueText != null)
            dialogueText.text = enemy.EnemyDialogue;

        encounterPanel.SetActive(true);

        AudioManager.Instance?.PlayQuizStart();
        AudioManager.Instance?.PlayQuizMusic();

        currentQuestion = GetRandomQuestion(bank);

        if (currentQuestion == null)
        {
            EndEncounter();
            return;
        }

        ShowQuestion();

        Debug.Log("Encounter dimulai: " + enemy.EnemyName);
    }

    // ==========================================
    // SHUFFLE QUESTIONS
    // ==========================================

    private QuizQuestion GetRandomQuestion(QuizQuestionBank bank)
    {
        if (!shuffledQuestions.ContainsKey(bank) ||
            shuffledQuestions[bank].Count == 0)
        {
            RefillQuestionQueue(bank);
        }

        if (shuffledQuestions[bank].Count == 0)
            return null;

        int index = shuffledQuestions[bank].Dequeue();

        if (index < 0 || index >= bank.questions.Length)
            return null;

        return bank.questions[index];
    }

    private void RefillQuestionQueue(QuizQuestionBank bank)
    {
        List<int> indices = new List<int>();

        for (int i = 0; i < bank.questions.Length; i++)
        {
            if (bank.questions[i] != null)
                indices.Add(i);
        }

        // Fisher-Yates Shuffle.
        for (int i = indices.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temp = indices[i];
            indices[i] = indices[randomIndex];
            indices[randomIndex] = temp;
        }

        shuffledQuestions[bank] = new Queue<int>(indices);

        Debug.Log("Question Bank diacak: " + bank.levelName);
    }

    // ==========================================
    // SHOW QUESTION
    // ==========================================

    private void ShowQuestion()
    {
        if (currentQuestion == null)
            return;

        HideFeedback();

        questionText.text = currentQuestion.question;

        if (answerTextA != null)
            answerTextA.text = currentQuestion.answerA;

        if (answerTextB != null)
            answerTextB.text = currentQuestion.answerB;

        FitButtonToText(answerButtonA, answerTextA);
        FitButtonToText(answerButtonB, answerTextB);

        answerButtonA.interactable = true;
        answerButtonB.interactable = true;

        answerButtonA.onClick.RemoveAllListeners();
        answerButtonB.onClick.RemoveAllListeners();

        answerButtonA.onClick.AddListener(() => SubmitAnswer(0));
        answerButtonB.onClick.AddListener(() => SubmitAnswer(1));
    }

    private void FitButtonToText(Button btn, TMP_Text txt)
    {
        if (btn == null || txt == null)
            return;

        txt.ForceMeshUpdate();
        RectTransform btnRect = btn.GetComponent<RectTransform>();
        if (btnRect == null)
            return;

        float targetHeight = Mathf.Clamp(txt.preferredHeight + 24f, 56f, 110f);
        Vector2 size = btnRect.sizeDelta;
        size.y = targetHeight;
        btnRect.sizeDelta = size;
    }

    // ==========================================
    // SUBMIT ANSWER
    // ==========================================

    private void SubmitAnswer(int selectedIndex)
    {
        if (!quizActive || currentQuestion == null || isCompleting)
            return;

        if (selectedIndex == currentQuestion.correctAnswerIndex)
            CorrectAnswer();
        else
            WrongAnswer();
    }

    // ==========================================
    // CORRECT ANSWER
    // ==========================================

    private void CorrectAnswer()
    {
        isCompleting = true;

        AudioManager.Instance?.PlayQuizCorrect();

        consecutiveCorrectAnswers++;
        bool earnedCoffee = false;

        if (consecutiveCorrectAnswers >= Mathf.Max(1, streakRequiredForCoffee))
        {
            if (coffeeInventory == null)
                coffeeInventory = FindFirstObjectByType<CoffeeInventory>();

            if (coffeeInventory != null)
            {
                coffeeInventory.AddCoffee(1);
                earnedCoffee = true;
            }

            consecutiveCorrectAnswers = 0;
        }

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);
            feedbackText.text = earnedCoffee
                ? "BENAR! +1 Coffee didapat (" + streakRequiredForCoffee + "x Benar Berurutan)!"
                : "BENAR! Enemy berhasil dikalahkan! (Streak: " + consecutiveCorrectAnswers + "/" + streakRequiredForCoffee + ")";
        }

        if (explanationText != null)
        {
            explanationText.gameObject.SetActive(true);
            explanationText.text = currentQuestion.explanation;
        }

        answerButtonA.interactable = false;
        answerButtonB.interactable = false;

        Debug.Log("Jawaban benar!");

        Invoke(nameof(CompleteEncounter), 1.5f);
    }

    // ==========================================
    // WRONG ANSWER
    // ==========================================

    private void WrongAnswer()
    {
        AudioManager.Instance?.PlayQuizWrong();
        consecutiveCorrectAnswers = 0;

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);
            feedbackText.text =
                "SALAH! HP Milo berkurang " +
                wrongAnswerDamage + "!";
        }

        // Damage hanya sekali untuk setiap pertanyaan.
        if (!damageAlreadyApplied)
        {
            playerHealth.TakeDamage(wrongAnswerDamage);
            damageAlreadyApplied = true;

            Debug.Log("Milo menerima damage: " + wrongAnswerDamage);
        }

        if (explanationText != null)
        {
            explanationText.gameObject.SetActive(true);
            explanationText.text = currentQuestion.explanation;
        }

        Debug.Log("Jawaban salah! Silakan coba lagi.");
    }

    // ==========================================
    // HIDE FEEDBACK
    // ==========================================

    private void HideFeedback()
    {
        if (feedbackText != null)
        {
            feedbackText.text = "";
            feedbackText.gameObject.SetActive(false);
        }

        if (explanationText != null)
        {
            explanationText.text = "";
            explanationText.gameObject.SetActive(false);
        }
    }

    // ==========================================
    // COMPLETE ENCOUNTER
    // ==========================================

    private void CompleteEncounter()
    {
        if (!quizActive)
            return;

        if (currentEnemy != null)
        {
            // Tunggu animasi death selesai sebelum menutup UI.
            currentEnemy.DefeatEnemy(EndEncounter);
        }
        else
        {
            EndEncounter();
        }
    }

    // ==========================================
    // END ENCOUNTER
    // ==========================================

    private void EndEncounter()
    {
        if (!quizActive)
            return;

        CancelInvoke(nameof(CompleteEncounter));

        // Tutup panel kuis.
        if (encounterPanel != null)
            encounterPanel.SetActive(false);

        HideFeedback();

        // PASTIKAN GERAKAN MILO AKTIF KEMBALI.
        if (player != null)
        {
            player.canMove = true;

            Debug.Log(
                "MILO MOVEMENT RESTORED: " + player.canMove
            );
        }
        else
        {
            Debug.LogError("PlayerController tidak ditemukan!");
        }

        currentEnemy = null;
        currentQuestion = null;

        quizActive = false;
        isCompleting = false;
        damageAlreadyApplied = false;

        if (playerHealth == null || !playerHealth.IsDead)
        {
            AudioManager.Instance?.RestoreLevelMusic();
        }

        Debug.Log("Encounter selesai! Milo bisa bergerak kembali.");
    }

    // ==========================================
    // PUBLIC STATUS
    // ==========================================

    public bool IsQuizActive()
    {
        return quizActive;
    }

    public void ForceCloseOnDeath()
    {
        CancelInvoke();
        quizActive = false;
        isCompleting = false;

        if (encounterPanel != null)
            encounterPanel.SetActive(false);

        HideFeedback();
    }

    // ==========================================
    // CLEANUP
    // ==========================================

    private void OnDestroy()
    {
        CancelInvoke();

        if (Instance == this)
            Instance = null;
    }
}
