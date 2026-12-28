using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenuController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private KeyCode toggleKey = KeyCode.Escape;

    private GameObject overlayObj;
    private GameObject mainPausePanel;
    private GameObject saveSlotPanel;

    private TMP_Text statusText;
    private TMP_Text mainToastText;
    private TMP_Text slotToastText;

    private TMP_Text slot1TitleText;
    private TMP_Text slot1MetaText;
    private TMP_Text slot2TitleText;
    private TMP_Text slot2MetaText;

    private PlayerHealth playerHealth;
    private PlayerController playerController;
    private TMP_FontAsset uiFont;
    private bool isPaused;

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        playerController = FindFirstObjectByType<PlayerController>();

        TMP_Text anyTmp = FindFirstObjectByType<TMP_Text>();
        if (anyTmp != null) uiFont = anyTmp.font;

        BuildPauseUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (QuizManager.Instance != null && QuizManager.Instance.IsQuizActive())
                return;

            if (isPaused)
                ResumeGame();
            else
                OpenPauseMenu();
        }
    }

    public void OpenPauseMenu()
    {
        if (overlayObj == null) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        isPaused = true;
        Time.timeScale = 0f;
        if (playerController != null) playerController.canMove = false;

        AudioManager.Instance?.PlayPanelOpen();
        RefreshStatusText();
        ShowMainPauseView();
        overlayObj.SetActive(true);
    }

    public void ResumeGame()
    {
        if (overlayObj == null) return;

        isPaused = false;
        Time.timeScale = 1f;
        if (playerController != null && (QuizManager.Instance == null || !QuizManager.Instance.IsQuizActive()))
            playerController.canMove = true;

        AudioManager.Instance?.PlayBack();
        overlayObj.SetActive(false);
    }

    public void OpenSaveSlots()
    {
        AudioManager.Instance?.PlayClick();
        RefreshSlotCards();
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (saveSlotPanel != null) saveSlotPanel.SetActive(true);
        if (slotToastText != null) slotToastText.gameObject.SetActive(false);
    }

    public void ShowMainPauseView()
    {
        if (saveSlotPanel != null) saveSlotPanel.SetActive(false);
        if (mainPausePanel != null) mainPausePanel.SetActive(true);
        if (mainToastText != null) mainToastText.gameObject.SetActive(false);
    }

    public void SaveToSlot(int slotIndex)
    {
        AudioManager.Instance?.PlayConfirm();

        string sceneName = SceneManager.GetActiveScene().name;
        GameProgress.ActiveSlot = slotIndex;
        GameProgress.SaveSlot(slotIndex, sceneName);

        if (playerHealth != null)
            GameProgress.SaveHealth(playerHealth.CurrentHealth);

        RefreshSlotCards();

        if (slotToastText != null)
        {
            slotToastText.gameObject.SetActive(true);
            slotToastText.text = $"Progress tersimpan ke Slot {slotIndex}!";
        }
    }

    public void SaveAndExitToMainMenu()
    {
        AudioManager.Instance?.PlayConfirm();

        string sceneName = SceneManager.GetActiveScene().name;
        int slot = GameProgress.ActiveSlot;
        GameProgress.SaveSlot(slot, sceneName);

        if (playerHealth != null)
            GameProgress.SaveHealth(playerHealth.CurrentHealth);

        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void ExitToMainMenu()
    {
        AudioManager.Instance?.PlayBack();
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void RefreshStatusText()
    {
        if (statusText == null) return;
        string sceneLabel = GameProgress.FormatLevelName(SceneManager.GetActiveScene().name);
        int hp = playerHealth != null ? Mathf.CeilToInt(playerHealth.CurrentHealth) : 100;
        int coffee = GameProgress.GetSavedCoffee(0);
        statusText.text = $"{sceneLabel}   |   HP: {hp}/100   |   Coffee: x{coffee}";
    }

    private void RefreshSlotCards()
    {
        UpdateSlotCard(1, slot1TitleText, slot1MetaText);
        UpdateSlotCard(2, slot2TitleText, slot2MetaText);
    }

    private void UpdateSlotCard(int slotIndex, TMP_Text titleTxt, TMP_Text metaTxt)
    {
        SaveSlotData data = GameProgress.GetSlotData(slotIndex);
        if (titleTxt != null)
        {
            titleTxt.text = data.hasData
                ? $"Slot {slotIndex} - {data.levelDisplayName}"
                : $"Slot {slotIndex} - Kosong";
        }
        if (metaTxt != null)
        {
            metaTxt.text = data.hasData
                ? $"Tersimpan: {data.saveDateTime}"
                : "Klik untuk menyimpan ke slot ini";
        }
    }

    // ==========================================
    // UI BUILDER (Main Menu Bone & Brass Theme)
    // ==========================================

    private void BuildPauseUI()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            GameObject mainCanvasObj = GameObject.Find("MainCanvas");
            if (mainCanvasObj != null) canvas = mainCanvasObj.GetComponent<Canvas>();
        }
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Color woodDark = new Color(0.23f, 0.14f, 0.08f, 1f);
        Color woodMid = new Color(0.36f, 0.22f, 0.13f, 1f);
        Color brass = new Color(0.83f, 0.64f, 0.29f, 1f);
        Color parchment = new Color(0.91f, 0.85f, 0.73f, 1f);
        Color greenBtn = new Color(0.15f, 0.47f, 0.26f, 1f);
        Color redBtn = new Color(0.66f, 0.14f, 0.14f, 1f);

        // 1. Top-Center Pause Trigger Button
        GameObject triggerObj = new GameObject("PauseMenuButton", typeof(RectTransform), typeof(Image), typeof(Button));
        triggerObj.transform.SetParent(canvas.transform, false);
        RectTransform trigRect = triggerObj.GetComponent<RectTransform>();
        trigRect.anchorMin = new Vector2(0.5f, 1f);
        trigRect.anchorMax = new Vector2(0.5f, 1f);
        trigRect.pivot = new Vector2(0.5f, 1f);
        trigRect.anchoredPosition = new Vector2(0f, -14f);
        trigRect.sizeDelta = new Vector2(150f, 56f);

        Image trigImg = triggerObj.GetComponent<Image>();
        Sprite menuSprite = Resources.Load<Sprite>("UI/PauseButtons/btn_menu");
        if (menuSprite != null)
        {
            trigImg.sprite = menuSprite;
            trigImg.preserveAspect = true;
            trigImg.color = Color.white;
        }
        else
        {
            trigImg.color = woodMid;
            Outline trigOut = triggerObj.AddComponent<Outline>();
            trigOut.effectColor = brass;
            trigOut.effectDistance = new Vector2(2f, -2f);
            CreateLabel(triggerObj.transform, "||  Menu", 18, Color.white, FontStyles.Bold, Vector2.zero, new Vector2(140f, 38f));
        }

        Button trigBtn = triggerObj.GetComponent<Button>();
        trigBtn.onClick.AddListener(OpenPauseMenu);

        // 2. Dim Overlay
        overlayObj = new GameObject("PauseOverlay", typeof(RectTransform), typeof(Image));
        overlayObj.transform.SetParent(canvas.transform, false);
        RectTransform ovRect = overlayObj.GetComponent<RectTransform>();
        ovRect.anchorMin = Vector2.zero;
        ovRect.anchorMax = Vector2.one;
        ovRect.offsetMin = Vector2.zero;
        ovRect.offsetMax = Vector2.zero;
        overlayObj.GetComponent<Image>().color = new Color(0.04f, 0.06f, 0.10f, 0.72f);

        // 3. Centered Main Pause Panel
        mainPausePanel = CreateFramedPanel("MainPausePanel", overlayObj.transform, new Vector2(460f, 430f), parchment, woodDark, brass);

        CreateLabel(mainPausePanel.transform, "GAME PAUSED", 26, woodDark, FontStyles.Bold, new Vector2(0f, 168f), new Vector2(360f, 40f));
        CreateCloseButton(mainPausePanel.transform, new Vector2(195f, 170f), redBtn, woodDark, ResumeGame);

        statusText = CreateLabel(mainPausePanel.transform, "Level 1 | HP: 100/100 | Coffee: x0", 16, woodDark, FontStyles.Bold, new Vector2(0f, 118f), new Vector2(400f, 32f));

        CreateStyledButton("ResumeButton", mainPausePanel.transform, "Resume Game", "UI/PauseButtons/btn_resume", new Vector2(0f, 52f), new Vector2(340f, 62f), greenBtn, brass, ResumeGame);
        CreateStyledButton("SaveGameButton", mainPausePanel.transform, "Save Game (Slot 1 / 2)", "UI/PauseButtons/btn_save_game", new Vector2(0f, -16f), new Vector2(340f, 62f), woodMid, brass, OpenSaveSlots);
        CreateStyledButton("SaveExitButton", mainPausePanel.transform, "Save & Main Menu", "UI/PauseButtons/btn_save_menu", new Vector2(0f, -84f), new Vector2(340f, 62f), woodMid, brass, SaveAndExitToMainMenu);
        CreateStyledButton("ExitOnlyButton", mainPausePanel.transform, "Exit to Main Menu", "UI/PauseButtons/btn_exit_menu", new Vector2(0f, -152f), new Vector2(340f, 62f), redBtn, brass, ExitToMainMenu);

        mainToastText = CreateLabel(mainPausePanel.transform, "", 15, greenBtn, FontStyles.Bold, new Vector2(0f, -196f), new Vector2(400f, 28f));
        mainToastText.gameObject.SetActive(false);

        // 4. Centered Save Slot Panel
        saveSlotPanel = CreateFramedPanel("SaveSlotPanel", overlayObj.transform, new Vector2(480f, 390f), parchment, woodDark, brass);
        CreateLabel(saveSlotPanel.transform, "SAVE GAME", 26, woodDark, FontStyles.Bold, new Vector2(0f, 148f), new Vector2(360f, 40f));
        CreateCloseButton(saveSlotPanel.transform, new Vector2(205f, 150f), redBtn, woodDark, ShowMainPauseView);

        CreateSlotButton("SaveSlot1", saveSlotPanel.transform, new Vector2(0f, 58f), woodMid, brass, woodDark, 1, out slot1TitleText, out slot1MetaText);
        CreateSlotButton("SaveSlot2", saveSlotPanel.transform, new Vector2(0f, -34f), woodMid, brass, woodDark, 2, out slot2TitleText, out slot2MetaText);

        CreateStyledButton("BackButton", saveSlotPanel.transform, "Kembali", "UI/PauseButtons/btn_back", new Vector2(0f, -124f), new Vector2(180f, 58f), woodMid, brass, ShowMainPauseView);

        slotToastText = CreateLabel(saveSlotPanel.transform, "", 15, greenBtn, FontStyles.Bold, new Vector2(0f, -166f), new Vector2(420f, 28f));
        slotToastText.gameObject.SetActive(false);

        saveSlotPanel.SetActive(false);
        overlayObj.SetActive(false);
    }

    private GameObject CreateFramedPanel(string name, Transform parent, Vector2 size, Color bg, Color border, Color accent)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;

        Image img = panel.GetComponent<Image>();
        Sprite panelSp = Resources.Load<Sprite>("UI/Common/wooden_parchment_panel");
        if (panelSp != null)
        {
            img.sprite = panelSp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
        else
        {
            img.color = bg;
            Outline out1 = panel.AddComponent<Outline>();
            out1.effectColor = border;
            out1.effectDistance = new Vector2(5f, -5f);

            Outline out2 = panel.AddComponent<Outline>();
            out2.effectColor = accent;
            out2.effectDistance = new Vector2(2f, -2f);
        }

        return panel;
    }

    private void CreateStyledButton(string name, Transform parent, string fallbackText, string resourcePath, Vector2 pos, Vector2 size, Color bg, Color border, UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.GetComponent<Image>();
        Sprite sp = Resources.Load<Sprite>(resourcePath);
        if (sp != null)
        {
            img.sprite = sp;
            img.preserveAspect = true;
            img.color = Color.white;
        }
        else
        {
            img.color = bg;
            Outline o = obj.AddComponent<Outline>();
            o.effectColor = border;
            o.effectDistance = new Vector2(2f, -2f);
            CreateLabel(obj.transform, fallbackText, 19, new Color(1f, 0.96f, 0.85f, 1f), FontStyles.Bold, Vector2.zero, size);
        }

        Button btn = obj.GetComponent<Button>();
        btn.onClick.AddListener(onClick);
    }

    private void CreateCloseButton(Transform parent, Vector2 pos, Color bg, Color border, UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(36f, 36f);

        Image img = obj.GetComponent<Image>();
        Sprite closeSprite = Resources.Load<Sprite>("UI/icon_close_x");
        if (closeSprite != null)
        {
            img.sprite = closeSprite;
            img.color = Color.white;
        }
        else
        {
            img.color = bg;
            CreateLabel(obj.transform, "X", 20, Color.white, FontStyles.Bold, Vector2.zero, new Vector2(36f, 36f));
        }

        Outline o = obj.AddComponent<Outline>();
        o.effectColor = border;
        o.effectDistance = new Vector2(1.5f, -1.5f);

        obj.GetComponent<Button>().onClick.AddListener(onClick);
    }

    private void CreateSlotButton(string name, Transform parent, Vector2 pos, Color border, Color accent, Color textDark, int slotIndex, out TMP_Text titleTxt, out TMP_Text metaTxt)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(400f, 76f);

        obj.GetComponent<Image>().color = new Color(0.96f, 0.92f, 0.84f, 1f);
        Outline o = obj.AddComponent<Outline>();
        o.effectColor = border;
        o.effectDistance = new Vector2(2f, -2f);

        titleTxt = CreateLabel(obj.transform, $"Slot {slotIndex}", 18, textDark, FontStyles.Bold, new Vector2(-10f, 14f), new Vector2(360f, 28f));
        titleTxt.alignment = TextAlignmentOptions.Left;

        metaTxt = CreateLabel(obj.transform, "Kosong", 14, new Color(0.36f, 0.27f, 0.20f, 1f), FontStyles.Normal, new Vector2(-10f, -14f), new Vector2(360f, 24f));
        metaTxt.alignment = TextAlignmentOptions.Left;

        int captured = slotIndex;
        obj.GetComponent<Button>().onClick.AddListener(() => SaveToSlot(captured));
    }

    private TMP_Text CreateLabel(Transform parent, string text, float fontSize, Color color, FontStyles style, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }
}
