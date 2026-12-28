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
    [SerializeField] private string firstLevelScene = "IntroStory";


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
        if (canvas == null)
            canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;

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
            SetupPanelImage(howToPlayPanel, "UI/Panels/HowToPlayPanel", new Vector2(745, 465), new Vector2(0, -95));
            for (int i = 0; i < howToPlayPanel.transform.childCount; i++)
            {
                Transform child = howToPlayPanel.transform.GetChild(i);
                if (child.name != "BackButton")
                {
                    child.gameObject.SetActive(false);
                }
            }
            WireButton(howToPlayPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -184), new Vector2(240, 56));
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
            SetupPanelImage(settingsPanel, "UI/Panels/SettingsPanel", new Vector2(769, 448), new Vector2(0, -95));
            for (int i = 0; i < settingsPanel.transform.childCount; i++)
            {
                Transform child = settingsPanel.transform.GetChild(i);
                if (child.name.StartsWith("Text", StringComparison.OrdinalIgnoreCase) || child.name == "Back")
                {
                    child.gameObject.SetActive(false);
                }
            }

            WireButton(settingsPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -184), new Vector2(240, 56));

            EnsureSettingsControlsRuntime(settingsPanel.transform);

            if (musicSlider != null)
            {
                musicSlider.onValueChanged.RemoveAllListeners();
                musicSlider.onValueChanged.AddListener(SetMusicVolume);
            }

            if (sfxSlider != null)
            {
                sfxSlider.onValueChanged.RemoveAllListeners();
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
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
            SetupPanelImage(continuePanel, "UI/Panels/ContinuePanel", new Vector2(875, 825), new Vector2(0, -110));
            continuePanel.transform.localScale = new Vector3(0.76f, 0.76f, 1f);
            WireButton(continuePanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -342), new Vector2(260, 65));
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
                rt.anchoredPosition = new Vector2(-36, -36);
                rt.sizeDelta = new Vector2(76, 76);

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

        // 7. About Panel (Positioned lower at y = -90 so it NEVER overlaps 404 logo!)
        if (aboutPanel == null)
        {
            Transform t = canvas.transform.Find("AboutPanel");
            if (t != null) aboutPanel = t.gameObject;
            else aboutPanel = CreateAboutPanelRuntime(canvas.transform);
        }
        if (aboutPanel != null)
        {
            SetupPanelImage(aboutPanel, "UI/Panels/AboutPanel", new Vector2(769, 448), new Vector2(0, -95));
            WireButton(aboutPanel.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -184), new Vector2(240, 56));
            Transform oldClose = aboutPanel.transform.Find("CloseButton");
            if (oldClose != null) oldClose.gameObject.SetActive(false);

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
        if (img.sprite == null || img.sprite.name == "Background" || img.sprite.name == "UISprite")
        {
            img.sprite = Resources.Load<Sprite>(resourcePath);
        }
        img.type = Image.Type.Simple;
        img.preserveAspect = true;
        img.color = Color.white;
        img.raycastTarget = true;
    }

    private void EnsureSettingsControlsRuntime(Transform parent)
    {
        Color trackCol = new Color(0.71f, 0.55f, 0.35f, 1f);
        Color woodHandle = new Color(0.62f, 0.32f, 0.11f, 1f);

        if (musicSlider == null)
        {
            var s = parent.Find("MusicSlider");
            musicSlider = s != null ? s.GetComponent<Slider>() : CreateRuntimeSlider("MusicSlider", parent, new Vector2(108, 62), new Vector2(220, 22), trackCol, new Color(0.20f, 0.72f, 0.13f, 1f), woodHandle);
        }
        if (musicPercentText == null)
        {
            var t = parent.Find("MusicPercentText");
            musicPercentText = t != null ? t.GetComponent<TMP_Text>() : CreateRuntimeText("MusicPercentText", parent, new Vector2(282, 62), new Vector2(70, 30), "70%", 20, true, TextAlignmentOptions.Center);
        }

        if (sfxSlider == null)
        {
            var s = parent.Find("SFXSlider");
            sfxSlider = s != null ? s.GetComponent<Slider>() : CreateRuntimeSlider("SFXSlider", parent, new Vector2(108, 14), new Vector2(220, 22), trackCol, new Color(0.11f, 0.53f, 0.95f, 1f), woodHandle);
        }
        if (sfxPercentText == null)
        {
            var t = parent.Find("SFXPercentText");
            sfxPercentText = t != null ? t.GetComponent<TMP_Text>() : CreateRuntimeText("SFXPercentText", parent, new Vector2(282, 14), new Vector2(70, 30), "70%", 20, true, TextAlignmentOptions.Center);
        }

        if (parent.Find("BtnPrevRes") == null)
        {
            CreateRuntimeArrowButton("BtnPrevRes", parent, new Vector2(12, -34), "<");
        }
        WireButton(parent, "BtnPrevRes", PrevResolution, UIButtonAudio.ClickAudioType.Click, new Vector2(12, -34), new Vector2(34, 34));

        if (resolutionText == null)
        {
            var t = parent.Find("ResolutionText");
            resolutionText = t != null ? t.GetComponent<TMP_Text>() : CreateRuntimeText("ResolutionText", parent, new Vector2(145, -34), new Vector2(210, 30), "1920 x 1080", 20, true, TextAlignmentOptions.Center);
        }

        if (parent.Find("BtnNextRes") == null)
        {
            CreateRuntimeArrowButton("BtnNextRes", parent, new Vector2(278, -34), ">");
        }
        WireButton(parent, "BtnNextRes", NextResolution, UIButtonAudio.ClickAudioType.Click, new Vector2(278, -34), new Vector2(34, 34));

        if (fullscreenToggle == null)
        {
            var tog = parent.Find("FullscreenToggle");
            fullscreenToggle = tog != null ? tog.GetComponent<Toggle>() : CreateRuntimeToggle("FullscreenToggle", parent, new Vector2(108, -80), new Vector2(190, 28), "Fullscreen");
        }
    }

    private Slider CreateRuntimeSlider(string name, Transform parent, Vector2 pos, Vector2 size, Color bgCol, Color fillCol, Color handleCol)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        RectTransform rt = root.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Slider slider = root.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.7f;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(root.transform, false);
        RectTransform rtBg = bgObj.AddComponent<RectTransform>();
        rtBg.anchorMin = new Vector2(0f, 0.25f);
        rtBg.anchorMax = new Vector2(1f, 0.75f);
        rtBg.sizeDelta = Vector2.zero;
        bgObj.AddComponent<Image>().color = bgCol;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(root.transform, false);
        RectTransform rtFillArea = fillArea.AddComponent<RectTransform>();
        rtFillArea.anchorMin = new Vector2(0f, 0.25f);
        rtFillArea.anchorMax = new Vector2(1f, 0.75f);
        rtFillArea.sizeDelta = new Vector2(-10f, 0f);

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform, false);
        RectTransform rtFill = fillObj.AddComponent<RectTransform>();
        rtFill.sizeDelta = Vector2.zero;
        fillObj.AddComponent<Image>().color = fillCol;
        slider.fillRect = rtFill;

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(root.transform, false);
        RectTransform rtHA = handleArea.AddComponent<RectTransform>();
        rtHA.anchorMin = Vector2.zero;
        rtHA.anchorMax = Vector2.one;
        rtHA.sizeDelta = new Vector2(-12f, 0f);

        GameObject handleObj = new GameObject("Handle");
        handleObj.transform.SetParent(handleArea.transform, false);
        RectTransform rtH = handleObj.AddComponent<RectTransform>();
        rtH.sizeDelta = new Vector2(20f, 24f);
        Image imgH = handleObj.AddComponent<Image>();
        imgH.color = handleCol;
        slider.targetGraphic = imgH;
        slider.handleRect = rtH;

        return slider;
    }

    private void CreateRuntimeArrowButton(string name, Transform parent, Vector2 pos, string symbol)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(36, 36);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.95f, 0.52f, 0.08f, 1f);
        btnObj.AddComponent<Button>();

        CreateRuntimeText("ArrowText", btnObj.transform, Vector2.zero, new Vector2(36, 36), symbol, 20, true, TextAlignmentOptions.Center, Color.white);
    }

    private Toggle CreateRuntimeToggle(string name, Transform parent, Vector2 pos, Vector2 size, string label)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        RectTransform rt = root.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Toggle tog = root.AddComponent<Toggle>();

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(root.transform, false);
        RectTransform rtBg = bgObj.AddComponent<RectTransform>();
        rtBg.anchorMin = rtBg.anchorMax = new Vector2(0f, 0.5f);
        rtBg.pivot = new Vector2(0f, 0.5f);
        rtBg.anchoredPosition = Vector2.zero;
        rtBg.sizeDelta = new Vector2(22, 22);
        Image imgBg = bgObj.AddComponent<Image>();
        imgBg.color = new Color(0.56f, 0.32f, 0.12f, 1f);

        GameObject ckObj = new GameObject("Checkmark");
        ckObj.transform.SetParent(bgObj.transform, false);
        RectTransform rtCk = ckObj.AddComponent<RectTransform>();
        rtCk.anchorMin = new Vector2(0.2f, 0.2f);
        rtCk.anchorMax = new Vector2(0.8f, 0.8f);
        rtCk.sizeDelta = Vector2.zero;
        Image imgCk = ckObj.AddComponent<Image>();
        imgCk.color = new Color(1f, 0.85f, 0.35f, 1f);

        tog.targetGraphic = imgBg;
        tog.graphic = imgCk;

        CreateRuntimeText("Label", root.transform, new Vector2(18, 0), new Vector2(size.x - 32, size.y), label, 18, true, TextAlignmentOptions.MidlineLeft);
        return tog;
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

        Button playBtn = WireButton(slotTransform, "PlayButton", () => LoadSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Confirm, new Vector2(362, 0), new Vector2(70, 75));
        Button delBtn = WireButton(slotTransform, "DeleteButton", () => DeleteSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Back, new Vector2(228, 44), new Vector2(78, 28));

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
        BuildSlotRuntime(panelObj.transform, 1, new Vector2(0, 66));
        BuildSlotRuntime(panelObj.transform, 2, new Vector2(0, -150));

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

        // 1. Thumbnail on left (210 x 134)
        GameObject thumbObj = new GameObject("Thumbnail");
        thumbObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtThumb = thumbObj.AddComponent<RectTransform>();
        rtThumb.anchorMin = new Vector2(0.5f, 0.5f);
        rtThumb.anchorMax = new Vector2(0.5f, 0.5f);
        rtThumb.pivot = new Vector2(0.5f, 0.5f);
        rtThumb.anchoredPosition = new Vector2(-205, 0);
        rtThumb.sizeDelta = new Vector2(210, 134);
        Image imgThumb = thumbObj.AddComponent<Image>();
        imgThumb.sprite = thumbnailLevel1;
        imgThumb.preserveAspect = false;

        // 2. Title (Save Name) safely right of thumbnail
        CreateRuntimeText("Title", slotObj.transform, new Vector2(42, 44), new Vector2(220, 32), $"Save {slotIndex}", 24, true);

        // 3. Delete Button on Top-Right of slot (prominent and easily clickable)
        GameObject delBtnObj = new GameObject("DeleteButton");
        delBtnObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtDel = delBtnObj.AddComponent<RectTransform>();
        rtDel.anchorMin = new Vector2(0.5f, 0.5f);
        rtDel.anchorMax = new Vector2(0.5f, 0.5f);
        rtDel.pivot = new Vector2(0.5f, 0.5f);
        rtDel.anchoredPosition = new Vector2(228, 44);
        rtDel.sizeDelta = new Vector2(78, 28);
        Image imgDel = delBtnObj.AddComponent<Image>();
        imgDel.color = new Color(0.76f, 0.25f, 0.21f, 0.95f); // Reddish-brown pixel button
        delBtnObj.AddComponent<Button>();

        CreateRuntimeText("DelText", delBtnObj.transform, Vector2.zero, new Vector2(78, 28), "HAPUS", 14, true, TextAlignmentOptions.Center, Color.white);
        WireButton(slotObj.transform, "DeleteButton", () => DeleteSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Back);

        // 4. Date and Time below title
        CreateRuntimeText("Date", slotObj.transform, new Vector2(58, 6), new Vector2(250, 26), "03/11/2026 14:32", 18, false);

        // 5. Last Level below date
        CreateRuntimeText("Level", slotObj.transform, new Vector2(58, -30), new Vector2(250, 26), $"Level {slotIndex}", 18, false);

        // 6. Play Button (Over arrow on the right)
        WireButton(slotObj.transform, "PlayButton", () => LoadSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Confirm, new Vector2(362, 0), new Vector2(70, 75));
    }

    private GameObject CreateAboutPanelRuntime(Transform parent)
    {
        GameObject panelObj = new GameObject("AboutPanel");
        panelObj.transform.SetParent(parent, false);

        RectTransform rt = panelObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(769, 448);
        rt.anchoredPosition = new Vector2(0, -95); // Positioned so it NEVER overlaps 404 logo!

        Image img = panelObj.AddComponent<Image>();
        img.sprite = Resources.Load<Sprite>("UI/Panels/AboutPanel");
        img.color = Color.white;
        img.raycastTarget = true;

        // Back button aligned to bottom wood plank (single consistent close button)
        WireButton(panelObj.transform, "BackButton", BackToMainMenu, UIButtonAudio.ClickAudioType.Back, new Vector2(0, -184), new Vector2(240, 56));

        // ScrollView safely inside parchment (never overlaps top ABOUT bar or bottom BACK button)
        GameObject scrollObj = new GameObject("ScrollView");
        scrollObj.transform.SetParent(panelObj.transform, false);
        RectTransform rtScroll = scrollObj.AddComponent<RectTransform>();
        rtScroll.anchorMin = new Vector2(0.5f, 0.5f);
        rtScroll.anchorMax = new Vector2(0.5f, 0.5f);
        rtScroll.pivot = new Vector2(0.5f, 0.5f);
        rtScroll.anchoredPosition = new Vector2(-8, -4);
        rtScroll.sizeDelta = new Vector2(544, 174);

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;

        // Visual vertical Scrollbar on right of parchment
        GameObject sbObj = new GameObject("Scrollbar Vertical");
        sbObj.transform.SetParent(panelObj.transform, false);
        RectTransform rtSb = sbObj.AddComponent<RectTransform>();
        rtSb.anchorMin = rtSb.anchorMax = rtSb.pivot = new Vector2(0.5f, 0.5f);
        rtSb.anchoredPosition = new Vector2(276, -4);
        rtSb.sizeDelta = new Vector2(10, 174);
        sbObj.AddComponent<Image>().color = new Color(0.88f, 0.76f, 0.52f, 0.9f);

        GameObject sbArea = new GameObject("Sliding Area");
        sbArea.transform.SetParent(sbObj.transform, false);
        RectTransform rtArea = sbArea.AddComponent<RectTransform>();
        rtArea.anchorMin = Vector2.zero;
        rtArea.anchorMax = Vector2.one;
        rtArea.sizeDelta = Vector2.zero;

        GameObject sbHandle = new GameObject("Handle");
        sbHandle.transform.SetParent(sbArea.transform, false);
        RectTransform rtHandle = sbHandle.AddComponent<RectTransform>();
        rtHandle.sizeDelta = Vector2.zero;
        Image imgHandle = sbHandle.AddComponent<Image>();
        imgHandle.color = new Color(0.62f, 0.32f, 0.11f, 1f);

        Scrollbar sb = sbObj.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        sb.targetGraphic = imgHandle;
        sb.handleRect = rtHandle;
        sr.verticalScrollbar = sb;
        sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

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

        CreateRuntimeText("HeaderText", contentObj.transform, Vector2.zero, Vector2.zero, "<b>404 – HEALTH NOT FOUND</b>\n<size=78%>2D Pixel Art Platformer</size>", 20, true, TextAlignmentOptions.Center);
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
        tmp.textWrappingMode = TextWrappingModes.Normal;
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
        GameProgress.ResetPlayerState();
        GameProgress.SaveSlot(1, GetTargetLevelScene(), "Level 1");

        Time.timeScale = 1f;
        LoadSceneSafe(GetTargetLevelScene());
    }

    private string GetTargetLevelScene()
    {
        if (!string.IsNullOrEmpty(firstLevelScene) &&
            Application.CanStreamedLevelBeLoaded(firstLevelScene))
            return firstLevelScene;

        if (Application.CanStreamedLevelBeLoaded("IntroStory")) return "IntroStory";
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

            if (playButton != null)
            {
                playButton.interactable = true;
                if (playButton.targetGraphic != null) playButton.targetGraphic.color = new Color(0, 0, 0, 0.005f);
            }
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

            if (playButton != null)
            {
                playButton.interactable = false;
                if (playButton.targetGraphic != null) playButton.targetGraphic.color = new Color(0.95f, 0.85f, 0.65f, 0.55f);
            }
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
