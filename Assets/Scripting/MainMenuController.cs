using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    // ==========================================
    // SCENE SETTINGS
    // ==========================================

    [Header("Scene Settings")]
    [SerializeField] private string firstLevelScene = "level1";


    // ==========================================
    // PANELS
    // ==========================================

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject continuePanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject aboutPanel;

    [Header("Main Menu Buttons")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button aboutButton;


    // ==========================================
    // SAVE SLOTS UI
    // ==========================================

    [Header("Save Slot 1")]
    [SerializeField] private Image slot1Thumbnail;
    [SerializeField] private TMP_Text slot1TitleText;
    [SerializeField] private TMP_Text slot1DateText;
    [SerializeField] private TMP_Text slot1LevelText;
    [SerializeField] private Button slot1PlayButton;
    [SerializeField] private Button slot1DeleteButton;

    [Header("Save Slot 2")]
    [SerializeField] private Image slot2Thumbnail;
    [SerializeField] private TMP_Text slot2TitleText;
    [SerializeField] private TMP_Text slot2DateText;
    [SerializeField] private TMP_Text slot2LevelText;
    [SerializeField] private Button slot2PlayButton;
    [SerializeField] private Button slot2DeleteButton;

    [Header("Thumbnails")]
    [SerializeField] private Sprite thumbnailLevel1;
    [SerializeField] private Sprite thumbnailLevel2;
    [SerializeField] private Sprite thumbnailLevel3;
    [SerializeField] private Sprite thumbnailHidden;
    [SerializeField] private Sprite thumbnailEmpty;


    // ==========================================
    // SETTINGS UI
    // ==========================================

    [Header("Audio Settings")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text musicPercentText;
    [SerializeField] private TMP_Text sfxPercentText;
    [SerializeField] private AudioSource musicSource;

    [Header("Display Settings")]
    [SerializeField] private TMP_Text resolutionText;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    private readonly ResolutionItem[] resolutions = new ResolutionItem[]
    {
        new ResolutionItem(1920, 1080),
        new ResolutionItem(1600, 900),
        new ResolutionItem(1366, 768),
        new ResolutionItem(1280, 720)
    };

    private int currentResolutionIndex = 0;

    [System.Serializable]
    private struct ResolutionItem
    {
        public int width;
        public int height;

        public ResolutionItem(int w, int h)
        {
            width = w;
            height = h;
        }

        public override string ToString() => $"{width} x {height}";
    }


    // ==========================================
    // INITIALIZATION & AUTO-WIRING
    // ==========================================

    private void Awake()
    {
        if (!enabled) return;
        AutoWireHierarchy();
    }

    private void Start()
    {
        ShowMainMenu();
        LoadSettings();
        UpdateContinueButton();
    }

    /// <summary>
    /// Hubungkan seluruh Button OnClick secara otomatis jika belum diatur di Inspector.
    /// </summary>
    public void AutoWireHierarchy()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // Ensure CanvasScaler is pixel-crisp and 1920x1080
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        // 1. Thumbnails Fallback
        if (thumbnailLevel1 == null) thumbnailLevel1 = Resources.Load<Sprite>("UI/Thumbnails/thumbnail_level1");
        if (thumbnailLevel2 == null) thumbnailLevel2 = Resources.Load<Sprite>("UI/Thumbnails/thumbnail_level2");
        if (thumbnailLevel3 == null) thumbnailLevel3 = Resources.Load<Sprite>("UI/Thumbnails/thumbnail_level3");
        if (thumbnailHidden == null) thumbnailHidden = Resources.Load<Sprite>("UI/Thumbnails/thumbnail_hidden");
        if (thumbnailEmpty == null) thumbnailEmpty = Resources.Load<Sprite>("UI/Thumbnails/thumbnail_empty");

        // 2. Main Menu Panel & Buttons
        if (mainMenuPanel == null)
        {
            Transform t = canvas.transform.Find("MainMenuPanel");
            if (t != null) mainMenuPanel = t.gameObject;
        }

        if (mainMenuPanel != null)
        {
            WireButton(mainMenuPanel.transform, "Start", NewGame, UIButtonAudio.ClickAudioType.Confirm);
            var contBtn = WireButton(mainMenuPanel.transform, "Continue", ContinueGame, UIButtonAudio.ClickAudioType.Click);
            if (continueButton == null) continueButton = contBtn;

            WireButton(mainMenuPanel.transform, "How To Play", OpenHowToPlay, UIButtonAudio.ClickAudioType.Click);
            WireButton(mainMenuPanel.transform, "Settings", OpenSettings, UIButtonAudio.ClickAudioType.Click);
            WireButton(mainMenuPanel.transform, "Exit Game", ExitGame, UIButtonAudio.ClickAudioType.Click);
        }

        // 3. How To Play Panel
        if (howToPlayPanel == null)
        {
            Transform t = canvas.transform.Find("HowToPlayPanel");
            if (t != null) howToPlayPanel = t.gameObject;
        }
        if (howToPlayPanel != null)
        {
            SetupPanelImage(howToPlayPanel, "UI/Panels/HowToPlayPanel", new Vector2(745, 465), Vector2.zero);
            for (int i = 0; i < howToPlayPanel.transform.childCount; i++)
            {
                Transform child = howToPlayPanel.transform.GetChild(i);
                if (child.name != "BackButton" && child.name != "Back")
                {
                    child.gameObject.SetActive(false);
                }
            }
            WireButton(howToPlayPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -180), new Vector2(240, 60));
            WireButton(howToPlayPanel.transform, "Back", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -180), new Vector2(240, 60));
        }

        // 4. Settings Panel
        if (settingsPanel == null)
        {
            Transform t = canvas.transform.Find("SettingsPanel");
            if (t == null) t = canvas.transform.Find("SettingPanel");
            if (t != null) settingsPanel = t.gameObject;
        }
        if (settingsPanel != null)
        {
            SetupPanelImage(settingsPanel, "UI/Panels/SettingsPanel", new Vector2(769, 448), Vector2.zero);
            for (int i = 0; i < settingsPanel.transform.childCount; i++)
            {
                Transform child = settingsPanel.transform.GetChild(i);
                if (child.name.StartsWith("Text", StringComparison.OrdinalIgnoreCase))
                {
                    child.gameObject.SetActive(false);
                }
            }

            WireButton(settingsPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -175), new Vector2(240, 60));
            WireButton(settingsPanel.transform, "Back", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -175), new Vector2(240, 60));

            // Sliders
            if (musicSlider == null)
            {
                var s = settingsPanel.transform.Find("MusicSlider");
                if (s != null) musicSlider = s.GetComponent<Slider>();
            }
            if (musicSlider != null)
            {
                musicSlider.onValueChanged.RemoveAllListeners();
                musicSlider.onValueChanged.AddListener(SetMusicVolume);
            }

            if (sfxSlider == null)
            {
                var s = settingsPanel.transform.Find("SFXSlider");
                if (s != null) sfxSlider = s.GetComponent<Slider>();
            }
            if (sfxSlider != null)
            {
                sfxSlider.onValueChanged.RemoveAllListeners();
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            }

            // Resolution Buttons
            WireButton(settingsPanel.transform, "BtnPrevRes", PrevResolution, UIButtonAudio.ClickAudioType.Click, new Vector2(-12, -92), new Vector2(40, 40));
            WireButton(settingsPanel.transform, "BtnNextRes", NextResolution, UIButtonAudio.ClickAudioType.Click, new Vector2(245, -92), new Vector2(40, 40));

            // Fullscreen Toggle
            if (fullscreenToggle == null)
            {
                var tog = settingsPanel.transform.Find("FullscreenToggle");
                if (tog != null) fullscreenToggle = tog.GetComponent<Toggle>();
            }
            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.RemoveAllListeners();
                fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
            }
        }

        // 5. Continue Panel
        if (continuePanel == null)
        {
            Transform t = canvas.transform.Find("ContinuePanel");
            if (t != null) continuePanel = t.gameObject;
            else continuePanel = CreateContinuePanelRuntime(canvas.transform);
        }
        if (continuePanel != null)
        {
            SetupPanelImage(continuePanel, "UI/Panels/ContinuePanel", new Vector2(875, 825), Vector2.zero);
            WireButton(continuePanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -345), new Vector2(260, 65));
            WireSlotButtons(continuePanel.transform, 1);
            WireSlotButtons(continuePanel.transform, 2);
        }

        // 6. About Button (Top-Right "!" Button)
        if (aboutButton == null)
        {
            Transform t = canvas.transform.Find("AboutButton");
            if (t != null) aboutButton = t.GetComponent<Button>();
            else
            {
                GameObject btnObj = new GameObject("AboutButton");
                btnObj.transform.SetParent(canvas.transform, false);

                RectTransform rt = btnObj.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-40, -40);
                rt.sizeDelta = new Vector2(64, 64);

                Image img = btnObj.AddComponent<Image>();
                img.sprite = Resources.Load<Sprite>("UI/icon_about_exclamation");
                img.color = Color.white;
                img.preserveAspect = true;

                aboutButton = btnObj.AddComponent<Button>();
            }
        }
        if (aboutButton != null)
        {
            aboutButton.onClick.RemoveAllListeners();
            aboutButton.onClick.AddListener(OpenAboutPanel);
            var btnAudio = aboutButton.GetComponent<UIButtonAudio>();
            if (btnAudio == null) btnAudio = aboutButton.gameObject.AddComponent<UIButtonAudio>();
            btnAudio.SetClickType(UIButtonAudio.ClickAudioType.Click);
        }

        // 7. About Panel (Positioned lower at y = -100 so it NEVER overlaps 404 logo!)
        if (aboutPanel == null)
        {
            Transform t = canvas.transform.Find("AboutPanel");
            if (t != null) aboutPanel = t.gameObject;
            else aboutPanel = CreateAboutPanelRuntime(canvas.transform);
        }
        if (aboutPanel != null)
        {
            SetupPanelImage(aboutPanel, "UI/Panels/AboutPanel", new Vector2(769, 500), new Vector2(0, -100));
            WireButton(aboutPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -195), new Vector2(180, 52));
            WireButton(aboutPanel.transform, "CloseButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(320, 215), new Vector2(44, 44));

            var aboutCtrl = aboutPanel.GetComponent<AboutMenuController>();
            if (aboutCtrl == null) aboutCtrl = aboutPanel.AddComponent<AboutMenuController>();
            aboutCtrl.SetupLayout();
            aboutCtrl.ApplyContentToUI();
        }
    }

    private void SetupPanelImage(GameObject panel, string resourcePath, Vector2 size, Vector2 pos)
    {
        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
        }

        Image img = panel.GetComponent<Image>();
        if (img == null) img = panel.AddComponent<Image>();
        if (img.sprite == null) img.sprite = Resources.Load<Sprite>(resourcePath);
        img.color = Color.white;
        img.raycastTarget = true;
    }

    private Button WireButton(Transform parent, string childName, UnityEngine.Events.UnityAction action, UIButtonAudio.ClickAudioType audioType, Vector2? fallbackPos = null, Vector2? fallbackSize = null)
    {
        Transform child = parent.Find(childName);
        GameObject btnObj = child != null ? child.gameObject : null;

        if (btnObj == null && fallbackPos.HasValue && fallbackSize.HasValue)
        {
            btnObj = new GameObject(childName);
            btnObj.transform.SetParent(parent, false);
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = fallbackPos.Value;
            rt.sizeDelta = fallbackSize.Value;

            Image img = btnObj.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0.005f); // nearly invisible, raycastable
            img.raycastTarget = true;
        }

        if (btnObj == null) return null;

        Button btn = btnObj.GetComponent<Button>();
        if (btn == null) btn = btnObj.AddComponent<Button>();

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);

        UIButtonAudio btnAudio = btnObj.GetComponent<UIButtonAudio>();
        if (btnAudio == null) btnAudio = btnObj.AddComponent<UIButtonAudio>();
        btnAudio.SetClickType(audioType);

        return btn;
    }

    private void WireSlotButtons(Transform continueRoot, int slotIndex)
    {
        string slotName = $"Slot{slotIndex}";
        Transform slotTransform = continueRoot.Find(slotName);
        if (slotTransform == null) return;

        Button playBtn = WireButton(slotTransform, "PlayButton", () => LoadSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Confirm, new Vector2(365, 0), new Vector2(75, 75));
        Button delBtn = WireButton(slotTransform, "DeleteButton", () => DeleteSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Back, new Vector2(240, 46), new Vector2(76, 28));

        if (slotIndex == 1)
        {
            if (slot1PlayButton == null) slot1PlayButton = playBtn;
            if (slot1DeleteButton == null) slot1DeleteButton = delBtn;

            Transform tThumb = slotTransform.Find("Thumbnail");
            if (tThumb != null && slot1Thumbnail == null) slot1Thumbnail = tThumb.GetComponent<Image>();

            Transform tTitle = slotTransform.Find("Title");
            if (tTitle != null && slot1TitleText == null) slot1TitleText = tTitle.GetComponent<TMP_Text>();

            Transform tDate = slotTransform.Find("Date");
            if (tDate != null && slot1DateText == null) slot1DateText = tDate.GetComponent<TMP_Text>();

            Transform tLevel = slotTransform.Find("Level");
            if (tLevel != null && slot1LevelText == null) slot1LevelText = tLevel.GetComponent<TMP_Text>();
        }
        else if (slotIndex == 2)
        {
            if (slot2PlayButton == null) slot2PlayButton = playBtn;
            if (slot2DeleteButton == null) slot2DeleteButton = delBtn;

            Transform tThumb = slotTransform.Find("Thumbnail");
            if (tThumb != null && slot2Thumbnail == null) slot2Thumbnail = tThumb.GetComponent<Image>();

            Transform tTitle = slotTransform.Find("Title");
            if (tTitle != null && slot2TitleText == null) slot2TitleText = tTitle.GetComponent<TMP_Text>();

            Transform tDate = slotTransform.Find("Date");
            if (tDate != null && slot2DateText == null) slot2DateText = tDate.GetComponent<TMP_Text>();

            Transform tLevel = slotTransform.Find("Level");
            if (tLevel != null && slot2LevelText == null) slot2LevelText = tLevel.GetComponent<TMP_Text>();
        }
    }

    private GameObject CreateContinuePanelRuntime(Transform parent)
    {
        GameObject panelObj = new GameObject("ContinuePanel");
        panelObj.transform.SetParent(parent, false);

        RectTransform rt = panelObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(875, 825);
        rt.anchoredPosition = Vector2.zero;

        Image img = panelObj.AddComponent<Image>();
        img.sprite = Resources.Load<Sprite>("UI/Panels/ContinuePanel");
        img.color = Color.white;
        img.raycastTarget = true;

        // Slot 1 and Slot 2 with identical spacing and layout
        BuildSlotRuntime(panelObj.transform, 1, new Vector2(0, 68));
        BuildSlotRuntime(panelObj.transform, 2, new Vector2(0, -168));

        panelObj.SetActive(false);
        return panelObj;
    }

    private void BuildSlotRuntime(Transform parent, int slotIndex, Vector2 pos)
    {
        GameObject slotObj = new GameObject($"Slot{slotIndex}");
        slotObj.transform.SetParent(parent, false);

        RectTransform rt = slotObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(700, 180);

        // 1. Thumbnail on left (226 x 144)
        GameObject thumbObj = new GameObject("Thumbnail");
        thumbObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtThumb = thumbObj.AddComponent<RectTransform>();
        rtThumb.anchorMin = new Vector2(0.5f, 0.5f);
        rtThumb.anchorMax = new Vector2(0.5f, 0.5f);
        rtThumb.pivot = new Vector2(0.5f, 0.5f);
        rtThumb.anchoredPosition = new Vector2(-200, 0);
        rtThumb.sizeDelta = new Vector2(226, 144);
        Image imgThumb = thumbObj.AddComponent<Image>();
        imgThumb.sprite = thumbnailLevel1;
        imgThumb.preserveAspect = false;

        // 2. Title (Save Name) on Top-Right of thumbnail
        CreateRuntimeText("Title", slotObj.transform, new Vector2(10, 46), new Vector2(200, 32), $"Save {slotIndex}", 24, true);

        // 3. Delete Button on Top-Right of slot (prominent and easily clickable)
        GameObject delBtnObj = new GameObject("DeleteButton");
        delBtnObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtDel = delBtnObj.AddComponent<RectTransform>();
        rtDel.anchorMin = new Vector2(0.5f, 0.5f);
        rtDel.anchorMax = new Vector2(0.5f, 0.5f);
        rtDel.pivot = new Vector2(0.5f, 0.5f);
        rtDel.anchoredPosition = new Vector2(240, 46);
        rtDel.sizeDelta = new Vector2(76, 28);
        Image imgDel = delBtnObj.AddComponent<Image>();
        imgDel.color = new Color(0.76f, 0.25f, 0.21f, 0.95f); // Reddish-brown pixel button
        delBtnObj.AddComponent<Button>();

        CreateRuntimeText("DelText", delBtnObj.transform, Vector2.zero, new Vector2(76, 28), "HAPUS", 14, true, TextAlignmentOptions.Center, Color.white);
        WireButton(slotObj.transform, "DeleteButton", () => DeleteSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Back);

        // 4. Date and Time below title
        CreateRuntimeText("Date", slotObj.transform, new Vector2(35, 10), new Vector2(250, 26), "03/11/2026 14:32", 18, false);

        // 5. Last Level below date
        CreateRuntimeText("Level", slotObj.transform, new Vector2(35, -26), new Vector2(250, 26), $"Level {slotIndex}", 18, false);

        // 6. Play Button (Over arrow on the right)
        WireButton(slotObj.transform, "PlayButton", () => LoadSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Confirm, new Vector2(365, 0), new Vector2(75, 75));
    }

    private GameObject CreateAboutPanelRuntime(Transform parent)
    {
        GameObject panelObj = new GameObject("AboutPanel");
        panelObj.transform.SetParent(parent, false);

        RectTransform rt = panelObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(769, 500);
        rt.anchoredPosition = new Vector2(0, -100); // Positioned so it NEVER overlaps 404 logo!

        Image img = panelObj.AddComponent<Image>();
        img.sprite = Resources.Load<Sprite>("UI/Panels/AboutPanel");
        img.color = Color.white;
        img.raycastTarget = true;

        // Close 'X' button
        GameObject closeBtn = new GameObject("CloseButton");
        closeBtn.transform.SetParent(panelObj.transform, false);
        RectTransform rtClose = closeBtn.AddComponent<RectTransform>();
        rtClose.anchorMin = new Vector2(0.5f, 0.5f);
        rtClose.anchorMax = new Vector2(0.5f, 0.5f);
        rtClose.pivot = new Vector2(0.5f, 0.5f);
        rtClose.anchoredPosition = new Vector2(320, 215);
        rtClose.sizeDelta = new Vector2(44, 44);
        Image imgClose = closeBtn.AddComponent<Image>();
        imgClose.sprite = Resources.Load<Sprite>("UI/icon_close_x");
        imgClose.preserveAspect = true;
        closeBtn.AddComponent<Button>();

        // Back button (Nicely proportioned, not too big)
        WireButton(panelObj.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -195), new Vector2(180, 52));

        // ScrollView
        GameObject scrollObj = new GameObject("ScrollView");
        scrollObj.transform.SetParent(panelObj.transform, false);
        RectTransform rtScroll = scrollObj.AddComponent<RectTransform>();
        rtScroll.anchorMin = new Vector2(0.5f, 0.5f);
        rtScroll.anchorMax = new Vector2(0.5f, 0.5f);
        rtScroll.pivot = new Vector2(0.5f, 0.5f);
        rtScroll.anchoredPosition = new Vector2(0, 10);
        rtScroll.sizeDelta = new Vector2(580, 310);

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;

        // Viewport
        GameObject viewportObj = new GameObject("Viewport");
        viewportObj.transform.SetParent(scrollObj.transform, false);
        RectTransform rtView = viewportObj.AddComponent<RectTransform>();
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.pivot = new Vector2(0, 1);
        rtView.sizeDelta = Vector2.zero;
        viewportObj.AddComponent<RectMask2D>();
        sr.viewport = rtView;

        // Content
        GameObject contentObj = new GameObject("Content");
        contentObj.transform.SetParent(viewportObj.transform, false);
        RectTransform rtContent = contentObj.AddComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0, 1);
        rtContent.anchorMax = new Vector2(1, 1);
        rtContent.pivot = new Vector2(0.5f, 1);
        rtContent.sizeDelta = Vector2.zero;
        sr.content = rtContent;

        // Content items in required order:
        // 1. Header ABOUT
        // 2. About The Game
        // 3. Story
        // 4. Developer / Creator
        // 5. Made With
        // 6. Version dan Credits
        CreateRuntimeText("HeaderText", contentObj.transform, Vector2.zero, Vector2.zero, "<b>ABOUT</b>\n<size=85%>404 – HEALTH NOT FOUND</size>", 24, true, TextAlignmentOptions.Center);
        CreateRuntimeText("AboutText", contentObj.transform, Vector2.zero, Vector2.zero, "<size=115%><b>ABOUT THE GAME</b></size>\n...", 18, false);
        CreateRuntimeText("StoryText", contentObj.transform, Vector2.zero, Vector2.zero, "<size=115%><b>STORY</b></size>\n...", 18, false);
        CreateRuntimeText("DeveloperText", contentObj.transform, Vector2.zero, Vector2.zero, "<size=115%><b>DEVELOPER / CREATOR</b></size>\n...", 18, false);
        CreateRuntimeText("MadeWithText", contentObj.transform, Vector2.zero, Vector2.zero, "<size=115%><b>MADE WITH</b></size>\n...", 18, false);
        CreateRuntimeText("VersionAndCreditsText", contentObj.transform, Vector2.zero, Vector2.zero, "<size=115%><b>VERSION & CREDITS</b></size>\n...", 18, false);

        AboutMenuController aboutCtrl = panelObj.AddComponent<AboutMenuController>();
        aboutCtrl.SetupLayout();
        aboutCtrl.ApplyContentToUI();

        panelObj.SetActive(false);
        return panelObj;
    }

    private TMP_Text CreateRuntimeText(string name, Transform parent, Vector2 pos, Vector2 size, string text, float fontSize, bool bold, TextAlignmentOptions align = TextAlignmentOptions.Left, Color? color = null)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rt = textObj.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TMP_Text tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        tmp.color = color.HasValue ? color.Value : new Color(0.22f, 0.14f, 0.06f, 1f);
        tmp.alignment = align;
        tmp.enableWordWrapping = true;
        tmp.raycastTarget = false;
        return tmp;
    }


    // ==========================================
    // NEW GAME
    // ==========================================

    public void NewGame()
    {
        Debug.Log("Starting New Game...");
        AudioManager.Instance?.PlayConfirm();

        // New Game initializes Slot 1 and resets progress
        GameProgress.ActiveSlot = 1;
        GameProgress.SaveSlot(1, GetTargetLevelScene(), "Level 1");

        Time.timeScale = 1f;
        LoadSceneSafe(GetTargetLevelScene());
    }

    private string GetTargetLevelScene()
    {
        if (Application.CanStreamedLevelBeLoaded("level1")) return "level1";
        if (Application.CanStreamedLevelBeLoaded("Level1")) return "Level1";
        return firstLevelScene;
    }

    private void LoadSceneSafe(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            string fallback = sceneName.ToLower();
            if (Application.CanStreamedLevelBeLoaded(fallback))
            {
                SceneManager.LoadScene(fallback);
            }
            else
            {
                Debug.LogError($"Scene '{sceneName}' cannot be loaded! Check Build Settings.");
            }
        }
    }


    // ==========================================
    // CONTINUE & SAVE SLOTS
    // ==========================================

    public void ContinueGame()
    {
        OpenContinuePanel();
    }

    public void OpenContinuePanel()
    {
        Debug.Log("Opening Continue Save Slots Panel...");
        AudioManager.Instance?.PlayClick();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (continuePanel != null) continuePanel.SetActive(true);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(false);

        RefreshSaveSlots();
    }

    public void RefreshSaveSlots()
    {
        UpdateSlotUI(1, slot1Thumbnail, slot1TitleText, slot1DateText, slot1LevelText, slot1PlayButton, slot1DeleteButton);
        UpdateSlotUI(2, slot2Thumbnail, slot2TitleText, slot2DateText, slot2LevelText, slot2PlayButton, slot2DeleteButton);
    }

    private void UpdateSlotUI(
        int slotIndex,
        Image thumbnail,
        TMP_Text titleText,
        TMP_Text dateText,
        TMP_Text levelText,
        Button playButton,
        Button deleteButton)
    {
        SaveSlotData data = GameProgress.GetSlotData(slotIndex);

        if (data.hasData)
        {
            if (titleText != null) titleText.text = $"Save {slotIndex}";
            if (dateText != null) dateText.text = data.saveDateTime;
            if (levelText != null) levelText.text = data.levelDisplayName;

            if (thumbnail != null)
            {
                thumbnail.sprite = GetThumbnailSprite(data.thumbnailKey, data.sceneName);
                thumbnail.color = Color.white;
            }

            if (playButton != null) playButton.interactable = true;
            if (deleteButton != null) deleteButton.gameObject.SetActive(true);
        }
        else
        {
            if (titleText != null) titleText.text = $"Save {slotIndex} (Empty)";
            if (dateText != null) dateText.text = "-";
            if (levelText != null) levelText.text = "No Save Data";

            if (thumbnail != null)
            {
                thumbnail.sprite = thumbnailEmpty != null ? thumbnailEmpty : null;
                thumbnail.color = new Color(0.7f, 0.7f, 0.7f, 0.8f);
            }

            if (playButton != null) playButton.interactable = false;
            if (deleteButton != null) deleteButton.gameObject.SetActive(false);
        }
    }

    private Sprite GetThumbnailSprite(string key, string sceneName)
    {
        string lookup = (key ?? sceneName ?? string.Empty).ToLower();

        if (lookup.Contains("level1")) return thumbnailLevel1;
        if (lookup.Contains("level2")) return thumbnailLevel2;
        if (lookup.Contains("level3")) return thumbnailLevel3;
        if (lookup.Contains("hidden")) return thumbnailHidden;

        return thumbnailLevel1;
    }

    public void LoadSaveSlot(int slotIndex)
    {
        if (!GameProgress.HasSlotData(slotIndex))
        {
            Debug.LogWarning($"Save Slot {slotIndex} has no saved progress!");
            return;
        }

        SaveSlotData data = GameProgress.GetSlotData(slotIndex);
        GameProgress.ActiveSlot = slotIndex;

        AudioManager.Instance?.PlayConfirm();
        Debug.Log($"Loading Slot {slotIndex}: {data.sceneName}");

        Time.timeScale = 1f;
        LoadSceneSafe(data.sceneName);
    }

    public void DeleteSaveSlot(int slotIndex)
    {
        AudioManager.Instance?.PlayBack();
        GameProgress.DeleteSlot(slotIndex);
        RefreshSaveSlots();
    }


    // ==========================================
    // HOW TO PLAY
    // ==========================================

    public void OpenHowToPlay()
    {
        Debug.Log("Opening How To Play...");
        AudioManager.Instance?.PlayClick();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (continuePanel != null) continuePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(false);
    }


    // ==========================================
    // SETTINGS
    // ==========================================

    public void OpenSettings()
    {
        Debug.Log("Opening Settings...");
        AudioManager.Instance?.PlayClick();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (continuePanel != null) continuePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (aboutPanel != null) aboutPanel.SetActive(false);

        LoadSettings();
    }


    // ==========================================
    // ABOUT
    // ==========================================

    public void OpenAboutPanel()
    {
        Debug.Log("Opening About Panel...");
        AudioManager.Instance?.PlayClick();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (continuePanel != null) continuePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(true);
    }


    // ==========================================
    // BACK TO MAIN MENU
    // ==========================================

    public void BackToMainMenu()
    {
        AudioManager.Instance?.PlayBack();
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (continuePanel != null) continuePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(false);

        UpdateContinueButton();
        Debug.Log("Main Menu Opened!");
    }


    // ==========================================
    // EXIT GAME
    // ==========================================

    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        AudioManager.Instance?.PlayClick();

        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }


    // ==========================================
    // CONTINUE BUTTON STATE
    // ==========================================

    public void UpdateContinueButton()
    {
        if (continueButton == null)
            return;

        // Keep button interactable so the pixel art wood plank stays visually perfect!
        continueButton.interactable = true;
    }


    // ==========================================
    // AUDIO SETTINGS
    // ==========================================

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();

        if (musicSource != null) musicSource.volume = volume;
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(volume);
        if (musicPercentText != null) musicPercentText.text = $"{Mathf.RoundToInt(volume * 100)}%";
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();

        if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(volume);
        if (sfxPercentText != null) sfxPercentText.text = $"{Mathf.RoundToInt(volume * 100)}%";
    }


    // ==========================================
    // DISPLAY SETTINGS
    // ==========================================

    public void SetResolution(int index)
    {
        if (index < 0 || index >= resolutions.Length) return;

        currentResolutionIndex = index;
        ResolutionItem res = resolutions[index];
        bool isFullscreen = Screen.fullScreen;

        Screen.SetResolution(res.width, res.height, isFullscreen);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();

        UpdateResolutionDisplay();
    }

    public void NextResolution()
    {
        int next = (currentResolutionIndex + 1) % resolutions.Length;
        SetResolution(next);
    }

    public void PrevResolution()
    {
        int prev = (currentResolutionIndex - 1 + resolutions.Length) % resolutions.Length;
        SetResolution(prev);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void UpdateResolutionDisplay()
    {
        if (resolutionText != null && currentResolutionIndex >= 0 && currentResolutionIndex < resolutions.Length)
        {
            resolutionText.text = resolutions[currentResolutionIndex].ToString();
        }

        if (resolutionDropdown != null)
        {
            resolutionDropdown.SetValueWithoutNotify(currentResolutionIndex);
        }
    }

    public void LoadSettings()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(musicVol);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfxVol);

        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);

        currentResolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        if (currentResolutionIndex < 0 || currentResolutionIndex >= resolutions.Length)
        {
            currentResolutionIndex = 0;
        }
        UpdateResolutionDisplay();

        bool isFs = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(isFs);
        Screen.fullScreen = isFs;
    }
}
