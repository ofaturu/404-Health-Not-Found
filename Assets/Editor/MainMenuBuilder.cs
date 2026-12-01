using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class MainMenuBuilder
{
    [MenuItem("Tools/Build Main Menu")]
    public static void BuildMainMenu()
    {
        Debug.Log("[MainMenuBuilder] Starting Main Menu automated setup...");

        string scenePath = "Assets/MainMenu.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // 1. Load Audio Clips
        AudioClip bgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/bgm_menu_ambient_forest.wav");
        AudioClip sfxHover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/UI/sfx_ui_hover.wav");
        AudioClip sfxClick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/UI/sfx_ui_click.wav");
        AudioClip sfxConfirm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/UI/sfx_ui_confirm.wav");
        AudioClip sfxBack = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/UI/sfx_ui_back.wav");

        AudioClip sfxJump = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Gameplay/sfx_jump.wav");
        AudioClip sfxLaptop = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Gameplay/sfx_laptop_throw.wav");
        AudioClip sfxPickup = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Gameplay/sfx_pickup.wav");
        AudioClip sfxDamage = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Gameplay/sfx_damage.wav");
        AudioClip sfxDeath = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Gameplay/sfx_death.wav");

        // 2. Load Panel Sprites
        Sprite spContinue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Panels/ContinuePanel.png");
        Sprite spHowToPlay = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Panels/HowToPlayPanel.png");
        Sprite spSettings = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Panels/SettingsPanel.png");
        Sprite spAbout = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Panels/AboutPanel.png");
        Sprite spIconAbout = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/icon_about_exclamation.png");
        Sprite spIconClose = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/icon_close_x.png");

        // 3. Load Thumbnail Sprites
        Sprite thumbL1 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Thumbnails/thumbnail_level1.png");
        Sprite thumbL2 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Thumbnails/thumbnail_level2.png");
        Sprite thumbL3 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Thumbnails/thumbnail_level3.png");
        Sprite thumbHidden = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Thumbnails/thumbnail_hidden.png");
        Sprite thumbEmpty = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Thumbnails/thumbnail_empty.png");

        // TMP Font
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

        // 4. Setup AudioManager GameObject
        GameObject audioMgrObj = GameObject.Find("AudioManager");
        if (audioMgrObj == null)
        {
            audioMgrObj = new GameObject("AudioManager");
        }
        AudioManager audioMgr = audioMgrObj.GetComponent<AudioManager>();
        if (audioMgr == null) audioMgr = audioMgrObj.AddComponent<AudioManager>();
        audioMgr.AssignClips(bgm, sfxHover, sfxClick, sfxConfirm, sfxBack, sfxJump, sfxLaptop, sfxPickup, sfxDamage, sfxDeath);

        // 5. Setup GameManager & MainMenuController
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null)
        {
            gmObj = new GameObject("GameManager");
        }
        MainMenuController controller = gmObj.GetComponent<MainMenuController>();
        if (controller == null) controller = gmObj.AddComponent<MainMenuController>();

        // Remove disabled duplicate controller on Main Camera if present
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var camCtrl = mainCam.GetComponent<MainMenuController>();
            if (camCtrl != null)
            {
                UnityEngine.Object.DestroyImmediate(camCtrl);
            }
        }

        // 6. Find Canvas
        Canvas canvas = UnityEngine.Object.FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("No Canvas found in MainMenu.unity!");
            return;
        }

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        // Setup MainMenuPanel & Buttons
        Transform mainMenuPanel = canvas.transform.Find("MainMenuPanel");
        Button btnStart = null;
        Button btnContinue = null;
        Button btnHowToPlay = null;
        Button btnSettings = null;
        Button btnExit = null;

        if (mainMenuPanel != null)
        {
            btnStart = FindButton(mainMenuPanel, "Start");
            btnContinue = FindButton(mainMenuPanel, "Continue");
            btnHowToPlay = FindButton(mainMenuPanel, "How To Play");
            btnSettings = FindButton(mainMenuPanel, "Settings");
            btnExit = FindButton(mainMenuPanel, "Exit Game");

            HookButton(btnStart, () => controller.NewGame(), UIButtonAudio.ClickAudioType.Confirm);
            HookButton(btnContinue, () => controller.ContinueGame(), UIButtonAudio.ClickAudioType.Click);
            HookButton(btnHowToPlay, () => controller.OpenHowToPlay(), UIButtonAudio.ClickAudioType.Click);
            HookButton(btnSettings, () => controller.OpenSettings(), UIButtonAudio.ClickAudioType.Click);
            HookButton(btnExit, () => controller.ExitGame(), UIButtonAudio.ClickAudioType.Click);
        }

        // 7. Setup HowToPlayPanel
        Transform oldHowToPlay = canvas.transform.Find("HowToPlayPanel");
        GameObject howToPlayObj = oldHowToPlay != null ? oldHowToPlay.gameObject : new GameObject("HowToPlayPanel");
        howToPlayObj.transform.SetParent(canvas.transform, false);

        for (int i = howToPlayObj.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(howToPlayObj.transform.GetChild(i).gameObject);
        }

        RectTransform rtHTP = howToPlayObj.GetComponent<RectTransform>();
        if (rtHTP == null) rtHTP = howToPlayObj.AddComponent<RectTransform>();
        rtHTP.anchorMin = new Vector2(0.5f, 0.5f);
        rtHTP.anchorMax = new Vector2(0.5f, 0.5f);
        rtHTP.pivot = new Vector2(0.5f, 0.5f);
        rtHTP.anchoredPosition = Vector2.zero;
        rtHTP.sizeDelta = new Vector2(745, 465);

        Image imgHTP = howToPlayObj.GetComponent<Image>();
        if (imgHTP == null) imgHTP = howToPlayObj.AddComponent<Image>();
        imgHTP.sprite = spHowToPlay;
        imgHTP.color = Color.white;
        imgHTP.raycastTarget = true;

        GameObject htpBackObj = CreateInvisibleButton("BackButton", howToPlayObj.transform, new Vector2(0, -180), new Vector2(240, 60));
        Button htpBackBtn = htpBackObj.GetComponent<Button>();
        HookButton(htpBackBtn, () => controller.BackToMainMenu(), UIButtonAudio.ClickAudioType.Back);
        howToPlayObj.SetActive(false);

        // 8. Setup SettingsPanel
        Transform oldSettings = canvas.transform.Find("SettingPanel");
        if (oldSettings == null) oldSettings = canvas.transform.Find("SettingsPanel");
        GameObject settingsObj = oldSettings != null ? oldSettings.gameObject : new GameObject("SettingsPanel");
        settingsObj.name = "SettingsPanel";
        settingsObj.transform.SetParent(canvas.transform, false);

        for (int i = settingsObj.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(settingsObj.transform.GetChild(i).gameObject);
        }

        RectTransform rtSet = settingsObj.GetComponent<RectTransform>();
        if (rtSet == null) rtSet = settingsObj.AddComponent<RectTransform>();
        rtSet.anchorMin = new Vector2(0.5f, 0.5f);
        rtSet.anchorMax = new Vector2(0.5f, 0.5f);
        rtSet.pivot = new Vector2(0.5f, 0.5f);
        rtSet.anchoredPosition = Vector2.zero;
        rtSet.sizeDelta = new Vector2(769, 448);

        Image imgSet = settingsObj.GetComponent<Image>();
        if (imgSet == null) imgSet = settingsObj.AddComponent<Image>();
        imgSet.sprite = spSettings;
        imgSet.color = Color.white;
        imgSet.raycastTarget = true;

        // Music Slider
        Slider musicSlider = CreateSimpleSlider("MusicSlider", settingsObj.transform, new Vector2(105, 74), new Vector2(230, 26));
        TMP_Text musicText = CreateTMPLabel("MusicPercentText", settingsObj.transform, new Vector2(290, 74), new Vector2(70, 30), "70%", 20, fontAsset);
        musicSlider.onValueChanged.AddListener((val) => controller.SetMusicVolume(val));

        // SFX Slider
        Slider sfxSlider = CreateSimpleSlider("SFXSlider", settingsObj.transform, new Vector2(105, -9), new Vector2(230, 26));
        TMP_Text sfxText = CreateTMPLabel("SFXPercentText", settingsObj.transform, new Vector2(290, -9), new Vector2(70, 30), "70%", 20, fontAsset);
        sfxSlider.onValueChanged.AddListener((val) => controller.SetSFXVolume(val));

        // Resolution controls
        GameObject btnPrevRes = CreateInvisibleButton("BtnPrevRes", settingsObj.transform, new Vector2(-12, -92), new Vector2(40, 40));
        Button prevBtn = btnPrevRes.GetComponent<Button>();
        HookButton(prevBtn, () => controller.PrevResolution(), UIButtonAudio.ClickAudioType.Click);

        TMP_Text resText = CreateTMPLabel("ResolutionText", settingsObj.transform, new Vector2(115, -92), new Vector2(180, 30), "1920 x 1080", 22, fontAsset);
        resText.alignment = TextAlignmentOptions.Center;

        GameObject btnNextRes = CreateInvisibleButton("BtnNextRes", settingsObj.transform, new Vector2(245, -92), new Vector2(40, 40));
        Button nextBtn = btnNextRes.GetComponent<Button>();
        HookButton(nextBtn, () => controller.NextResolution(), UIButtonAudio.ClickAudioType.Click);

        // Fullscreen Toggle
        Toggle fsToggle = CreateSimpleToggle("FullscreenToggle", settingsObj.transform, new Vector2(115, -132), new Vector2(180, 24), "Fullscreen", fontAsset);
        fsToggle.onValueChanged.AddListener((val) => controller.SetFullscreen(val));

        // Back button on Settings
        GameObject setBackObj = CreateInvisibleButton("BackButton", settingsObj.transform, new Vector2(0, -175), new Vector2(240, 60));
        Button setBackBtn = setBackObj.GetComponent<Button>();
        HookButton(setBackBtn, () => controller.BackToMainMenu(), UIButtonAudio.ClickAudioType.Back);
        settingsObj.SetActive(false);

        // 9. Setup ContinuePanel
        Transform oldContinue = canvas.transform.Find("ContinuePanel");
        GameObject continueObj = oldContinue != null ? oldContinue.gameObject : new GameObject("ContinuePanel");
        continueObj.transform.SetParent(canvas.transform, false);

        for (int i = continueObj.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(continueObj.transform.GetChild(i).gameObject);
        }

        RectTransform rtCont = continueObj.GetComponent<RectTransform>();
        if (rtCont == null) rtCont = continueObj.AddComponent<RectTransform>();
        rtCont.anchorMin = new Vector2(0.5f, 0.5f);
        rtCont.anchorMax = new Vector2(0.5f, 0.5f);
        rtCont.pivot = new Vector2(0.5f, 0.5f);
        rtCont.anchoredPosition = Vector2.zero;
        rtCont.sizeDelta = new Vector2(875, 825);

        Image imgCont = continueObj.GetComponent<Image>();
        if (imgCont == null) imgCont = continueObj.AddComponent<Image>();
        imgCont.sprite = spContinue;
        imgCont.color = Color.white;
        imgCont.raycastTarget = true;

        // Slot 1 and Slot 2 with consistent spacing
        var slot1 = BuildSlotUI("Slot1", continueObj.transform, new Vector2(0, 68), 1, controller, fontAsset, thumbL2);
        var slot2 = BuildSlotUI("Slot2", continueObj.transform, new Vector2(0, -168), 2, controller, fontAsset, thumbL1);

        GameObject contBackObj = CreateInvisibleButton("BackButton", continueObj.transform, new Vector2(0, -345), new Vector2(260, 65));
        Button contBackBtn = contBackObj.GetComponent<Button>();
        HookButton(contBackBtn, () => controller.BackToMainMenu(), UIButtonAudio.ClickAudioType.Back);
        continueObj.SetActive(false);

        // 10. Setup AboutButton
        Transform oldAboutBtn = canvas.transform.Find("AboutButton");
        GameObject aboutBtnObj = oldAboutBtn != null ? oldAboutBtn.gameObject : new GameObject("AboutButton");
        aboutBtnObj.transform.SetParent(canvas.transform, false);
        RectTransform rtAB = aboutBtnObj.GetComponent<RectTransform>();
        if (rtAB == null) rtAB = aboutBtnObj.AddComponent<RectTransform>();
        rtAB.anchorMin = new Vector2(1f, 1f);
        rtAB.anchorMax = new Vector2(1f, 1f);
        rtAB.pivot = new Vector2(1f, 1f);
        rtAB.anchoredPosition = new Vector2(-40, -40);
        rtAB.sizeDelta = new Vector2(64, 64);
        Image imgAB = aboutBtnObj.GetComponent<Image>();
        if (imgAB == null) imgAB = aboutBtnObj.AddComponent<Image>();
        imgAB.sprite = spIconAbout;
        imgAB.preserveAspect = true;
        Button btnAB = aboutBtnObj.GetComponent<Button>();
        if (btnAB == null) btnAB = aboutBtnObj.AddComponent<Button>();
        HookButton(btnAB, () => controller.OpenAboutPanel(), UIButtonAudio.ClickAudioType.Click);

        // 11. Setup AboutPanel (Positioned lower at y = -100 so it NEVER overlaps 404 logo!)
        Transform oldAboutPanel = canvas.transform.Find("AboutPanel");
        GameObject aboutPanelObj = oldAboutPanel != null ? oldAboutPanel.gameObject : new GameObject("AboutPanel");
        aboutPanelObj.transform.SetParent(canvas.transform, false);

        for (int i = aboutPanelObj.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(aboutPanelObj.transform.GetChild(i).gameObject);
        }

        RectTransform rtAP = aboutPanelObj.GetComponent<RectTransform>();
        if (rtAP == null) rtAP = aboutPanelObj.AddComponent<RectTransform>();
        rtAP.anchorMin = new Vector2(0.5f, 0.5f);
        rtAP.anchorMax = new Vector2(0.5f, 0.5f);
        rtAP.pivot = new Vector2(0.5f, 0.5f);
        rtAP.anchoredPosition = new Vector2(0, -100);
        rtAP.sizeDelta = new Vector2(769, 500);

        Image imgAP = aboutPanelObj.GetComponent<Image>();
        if (imgAP == null) imgAP = aboutPanelObj.AddComponent<Image>();
        imgAP.sprite = spAbout;
        imgAP.color = Color.white;
        imgAP.raycastTarget = true;

        // Close X button
        GameObject closeBtnObj = new GameObject("CloseButton");
        closeBtnObj.transform.SetParent(aboutPanelObj.transform, false);
        RectTransform rtClose = closeBtnObj.AddComponent<RectTransform>();
        rtClose.anchorMin = new Vector2(0.5f, 0.5f);
        rtClose.anchorMax = new Vector2(0.5f, 0.5f);
        rtClose.pivot = new Vector2(0.5f, 0.5f);
        rtClose.anchoredPosition = new Vector2(320, 215);
        rtClose.sizeDelta = new Vector2(44, 44);
        Image imgClose = closeBtnObj.AddComponent<Image>();
        imgClose.sprite = spIconClose;
        imgClose.preserveAspect = true;
        Button closeBtn = closeBtnObj.AddComponent<Button>();
        HookButton(closeBtn, () => controller.BackToMainMenu(), UIButtonAudio.ClickAudioType.Back);

        // Back button (Well proportioned)
        GameObject apBackObj = CreateInvisibleButton("BackButton", aboutPanelObj.transform, new Vector2(0, -195), new Vector2(180, 52));
        Button apBackBtn = apBackObj.GetComponent<Button>();
        HookButton(apBackBtn, () => controller.BackToMainMenu(), UIButtonAudio.ClickAudioType.Back);

        // ScrollView
        GameObject apScroll = new GameObject("ScrollView");
        apScroll.transform.SetParent(aboutPanelObj.transform, false);
        RectTransform rtScroll = apScroll.AddComponent<RectTransform>();
        rtScroll.anchorMin = new Vector2(0.5f, 0.5f);
        rtScroll.anchorMax = new Vector2(0.5f, 0.5f);
        rtScroll.pivot = new Vector2(0.5f, 0.5f);
        rtScroll.anchoredPosition = new Vector2(0, 10);
        rtScroll.sizeDelta = new Vector2(580, 310);

        ScrollRect apSr = apScroll.AddComponent<ScrollRect>();
        apSr.horizontal = false;
        apSr.vertical = true;
        apSr.movementType = ScrollRect.MovementType.Clamped;

        GameObject apView = new GameObject("Viewport");
        apView.transform.SetParent(apScroll.transform, false);
        RectTransform rtView = apView.AddComponent<RectTransform>();
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.pivot = new Vector2(0, 1);
        rtView.sizeDelta = Vector2.zero;
        apView.AddComponent<RectMask2D>();
        apSr.viewport = rtView;

        GameObject apContent = new GameObject("Content");
        apContent.transform.SetParent(apView.transform, false);
        RectTransform rtContent = apContent.AddComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0, 1);
        rtContent.anchorMax = new Vector2(1, 1);
        rtContent.pivot = new Vector2(0.5f, 1);
        rtContent.sizeDelta = Vector2.zero;
        apSr.content = rtContent;

        // Structured content
        TMP_Text tHeader = CreateTMPLabel("HeaderText", apContent.transform, Vector2.zero, Vector2.zero, "<b>ABOUT</b>\n<size=85%>404 – HEALTH NOT FOUND</size>", 24, fontAsset);
        tHeader.alignment = TextAlignmentOptions.Center;
        TMP_Text tAbout = CreateTMPLabel("AboutText", apContent.transform, Vector2.zero, Vector2.zero, "<size=115%><b>ABOUT THE GAME</b></size>\n...", 18, fontAsset);
        TMP_Text tStory = CreateTMPLabel("StoryText", apContent.transform, Vector2.zero, Vector2.zero, "<size=115%><b>STORY</b></size>\n...", 18, fontAsset);
        TMP_Text tDev = CreateTMPLabel("DeveloperText", apContent.transform, Vector2.zero, Vector2.zero, "<size=115%><b>DEVELOPER / CREATOR</b></size>\n...", 18, fontAsset);
        TMP_Text tMade = CreateTMPLabel("MadeWithText", apContent.transform, Vector2.zero, Vector2.zero, "<size=115%><b>MADE WITH</b></size>\n...", 18, fontAsset);
        TMP_Text tVerCred = CreateTMPLabel("VersionAndCreditsText", apContent.transform, Vector2.zero, Vector2.zero, "<size=115%><b>VERSION & CREDITS</b></size>\n...", 18, fontAsset);

        AboutMenuController aboutCtrl = aboutPanelObj.GetComponent<AboutMenuController>();
        if (aboutCtrl == null) aboutCtrl = aboutPanelObj.AddComponent<AboutMenuController>();
        aboutCtrl.SetupLayout();
        aboutCtrl.ApplyContentToUI();

        SerializedObject soAbout = new SerializedObject(aboutCtrl);
        soAbout.FindProperty("headerText").objectReferenceValue = tHeader;
        soAbout.FindProperty("aboutText").objectReferenceValue = tAbout;
        soAbout.FindProperty("storyText").objectReferenceValue = tStory;
        soAbout.FindProperty("developerText").objectReferenceValue = tDev;
        soAbout.FindProperty("madeWithText").objectReferenceValue = tMade;
        soAbout.FindProperty("versionAndCreditsText").objectReferenceValue = tVerCred;
        soAbout.FindProperty("closeButton").objectReferenceValue = closeBtn;
        soAbout.FindProperty("backButton").objectReferenceValue = apBackBtn;
        soAbout.FindProperty("scrollRect").objectReferenceValue = apSr;
        soAbout.ApplyModifiedProperties();

        aboutPanelObj.SetActive(false);

        // 12. Serialized Properties Binding to MainMenuController
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("firstLevelScene").stringValue = "level1";
        so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanel != null ? mainMenuPanel.gameObject : null;
        so.FindProperty("continuePanel").objectReferenceValue = continueObj;
        so.FindProperty("howToPlayPanel").objectReferenceValue = howToPlayObj;
        so.FindProperty("settingsPanel").objectReferenceValue = settingsObj;
        so.FindProperty("aboutPanel").objectReferenceValue = aboutPanelObj;
        so.FindProperty("continueButton").objectReferenceValue = btnContinue;
        so.FindProperty("aboutButton").objectReferenceValue = btnAB;

        // Slot 1 bindings
        so.FindProperty("slot1Thumbnail").objectReferenceValue = slot1.thumbnail;
        so.FindProperty("slot1TitleText").objectReferenceValue = slot1.titleText;
        so.FindProperty("slot1DateText").objectReferenceValue = slot1.dateText;
        so.FindProperty("slot1LevelText").objectReferenceValue = slot1.levelText;
        so.FindProperty("slot1PlayButton").objectReferenceValue = slot1.playButton;
        so.FindProperty("slot1DeleteButton").objectReferenceValue = slot1.deleteButton;

        // Slot 2 bindings
        so.FindProperty("slot2Thumbnail").objectReferenceValue = slot2.thumbnail;
        so.FindProperty("slot2TitleText").objectReferenceValue = slot2.titleText;
        so.FindProperty("slot2DateText").objectReferenceValue = slot2.dateText;
        so.FindProperty("slot2LevelText").objectReferenceValue = slot2.levelText;
        so.FindProperty("slot2PlayButton").objectReferenceValue = slot2.playButton;
        so.FindProperty("slot2DeleteButton").objectReferenceValue = slot2.deleteButton;

        // Thumbnails
        so.FindProperty("thumbnailLevel1").objectReferenceValue = thumbL1;
        so.FindProperty("thumbnailLevel2").objectReferenceValue = thumbL2;
        so.FindProperty("thumbnailLevel3").objectReferenceValue = thumbL3;
        so.FindProperty("thumbnailHidden").objectReferenceValue = thumbHidden;
        so.FindProperty("thumbnailEmpty").objectReferenceValue = thumbEmpty;

        // Settings bindings
        so.FindProperty("musicSlider").objectReferenceValue = musicSlider;
        so.FindProperty("sfxSlider").objectReferenceValue = sfxSlider;
        so.FindProperty("musicPercentText").objectReferenceValue = musicText;
        so.FindProperty("sfxPercentText").objectReferenceValue = sfxText;
        so.FindProperty("resolutionText").objectReferenceValue = resText;
        so.FindProperty("fullscreenToggle").objectReferenceValue = fsToggle;

        so.ApplyModifiedProperties();

        // 13. Save Scene
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[MainMenuBuilder] Main Menu successfully configured and saved!");
    }

    private static Button FindButton(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private static void HookButton(Button btn, UnityEngine.Events.UnityAction action, UIButtonAudio.ClickAudioType audioType)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);

        UIButtonAudio btnAudio = btn.GetComponent<UIButtonAudio>();
        if (btnAudio == null) btnAudio = btn.gameObject.AddComponent<UIButtonAudio>();
        btnAudio.SetClickType(audioType);
    }

    private static GameObject CreateInvisibleButton(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.005f);
        img.raycastTarget = true;

        obj.AddComponent<Button>();
        return obj;
    }

    private static TMP_Text CreateTMPLabel(string name, Transform parent, Vector2 pos, Vector2 size, string text, float fontSize, TMP_FontAsset font)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TMP_Text tmp = obj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = new Color(0.22f, 0.14f, 0.06f, 1f);
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.enableWordWrapping = true;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Slider CreateSimpleSlider(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform rt = sliderObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.7f;

        Image bgImg = sliderObj.AddComponent<Image>();
        bgImg.color = new Color(0, 0, 0, 0.005f);
        slider.targetGraphic = bgImg;

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform rtHA = handleArea.AddComponent<RectTransform>();
        rtHA.anchorMin = Vector2.zero;
        rtHA.anchorMax = Vector2.one;
        rtHA.sizeDelta = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform rtH = handle.AddComponent<RectTransform>();
        rtH.sizeDelta = new Vector2(24, 24);
        Image hImg = handle.AddComponent<Image>();
        hImg.color = new Color(0.85f, 0.55f, 0.25f, 0.9f);
        slider.handleRect = rtH;

        return slider;
    }

    private static Toggle CreateSimpleToggle(string name, Transform parent, Vector2 pos, Vector2 size, string label, TMP_FontAsset font)
    {
        GameObject toggleObj = new GameObject(name);
        toggleObj.transform.SetParent(parent, false);

        RectTransform rt = toggleObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Toggle toggle = toggleObj.AddComponent<Toggle>();
        toggle.isOn = Screen.fullScreen;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(toggleObj.transform, false);
        RectTransform rtBg = bgObj.AddComponent<RectTransform>();
        rtBg.anchorMin = new Vector2(0, 0.5f);
        rtBg.anchorMax = new Vector2(0, 0.5f);
        rtBg.pivot = new Vector2(0, 0.5f);
        rtBg.anchoredPosition = new Vector2(0, 0);
        rtBg.sizeDelta = new Vector2(20, 20);
        Image imgBg = bgObj.AddComponent<Image>();
        imgBg.color = new Color(0.2f, 0.15f, 0.1f, 1f);
        toggle.targetGraphic = imgBg;

        GameObject checkObj = new GameObject("Checkmark");
        checkObj.transform.SetParent(bgObj.transform, false);
        RectTransform rtCheck = checkObj.AddComponent<RectTransform>();
        rtCheck.anchorMin = new Vector2(0.5f, 0.5f);
        rtCheck.anchorMax = new Vector2(0.5f, 0.5f);
        rtCheck.sizeDelta = new Vector2(14, 14);
        Image imgCheck = checkObj.AddComponent<Image>();
        imgCheck.color = new Color(0.3f, 0.9f, 0.3f, 1f);
        toggle.graphic = imgCheck;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(toggleObj.transform, false);
        RectTransform rtLabel = labelObj.AddComponent<RectTransform>();
        rtLabel.anchorMin = new Vector2(0, 0);
        rtLabel.anchorMax = new Vector2(1, 1);
        rtLabel.offsetMin = new Vector2(28, 0);
        rtLabel.offsetMax = Vector2.zero;
        TMP_Text tmpLabel = labelObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmpLabel.font = font;
        tmpLabel.text = label;
        tmpLabel.fontSize = 18;
        tmpLabel.color = new Color(0.22f, 0.14f, 0.06f, 1f);
        tmpLabel.alignment = TextAlignmentOptions.MidlineLeft;

        return toggle;
    }

    private struct SlotRefs
    {
        public Image thumbnail;
        public TMP_Text titleText;
        public TMP_Text dateText;
        public TMP_Text levelText;
        public Button playButton;
        public Button deleteButton;
    }

    private static SlotRefs BuildSlotUI(
        string name,
        Transform parent,
        Vector2 pos,
        int slotIndex,
        MainMenuController controller,
        TMP_FontAsset font,
        Sprite defaultThumb)
    {
        GameObject slotObj = new GameObject(name);
        slotObj.transform.SetParent(parent, false);

        RectTransform rt = slotObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(700, 180);

        // 1. Thumbnail on Left (226 x 144)
        GameObject thumbObj = new GameObject("Thumbnail");
        thumbObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtThumb = thumbObj.AddComponent<RectTransform>();
        rtThumb.anchorMin = new Vector2(0.5f, 0.5f);
        rtThumb.anchorMax = new Vector2(0.5f, 0.5f);
        rtThumb.pivot = new Vector2(0.5f, 0.5f);
        rtThumb.anchoredPosition = new Vector2(-200, 0);
        rtThumb.sizeDelta = new Vector2(226, 144);
        Image imgThumb = thumbObj.AddComponent<Image>();
        imgThumb.sprite = defaultThumb;
        imgThumb.preserveAspect = false;

        // 2. Title (Save Name) on Top-Right of thumbnail
        TMP_Text titleText = CreateTMPLabel("Title", slotObj.transform, new Vector2(10, 46), new Vector2(200, 32), $"Save {slotIndex}", 24, font);
        titleText.fontStyle = FontStyles.Bold;

        // 3. Delete Button on Top-Right of slot
        GameObject delBtnObj = new GameObject("DeleteButton");
        delBtnObj.transform.SetParent(slotObj.transform, false);
        RectTransform rtDel = delBtnObj.AddComponent<RectTransform>();
        rtDel.anchorMin = new Vector2(0.5f, 0.5f);
        rtDel.anchorMax = new Vector2(0.5f, 0.5f);
        rtDel.pivot = new Vector2(0.5f, 0.5f);
        rtDel.anchoredPosition = new Vector2(240, 46);
        rtDel.sizeDelta = new Vector2(76, 28);
        Image imgDel = delBtnObj.AddComponent<Image>();
        imgDel.color = new Color(0.76f, 0.25f, 0.21f, 0.95f);
        Button delBtn = delBtnObj.AddComponent<Button>();

        TMP_Text delText = CreateTMPLabel("DelText", delBtnObj.transform, Vector2.zero, new Vector2(76, 28), "HAPUS", 14, font);
        delText.alignment = TextAlignmentOptions.Center;
        delText.color = Color.white;
        delText.fontStyle = FontStyles.Bold;
        HookButton(delBtn, () => controller.DeleteSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Back);

        // 4. Date and Time below title
        TMP_Text dateText = CreateTMPLabel("Date", slotObj.transform, new Vector2(35, 10), new Vector2(250, 26), "03/11/2026 14:32", 18, font);

        // 5. Last Level below date
        TMP_Text levelText = CreateTMPLabel("Level", slotObj.transform, new Vector2(35, -26), new Vector2(250, 26), $"Level {slotIndex}", 18, font);

        // 6. Play Button (Over arrow on right)
        GameObject playBtnObj = CreateInvisibleButton("PlayButton", slotObj.transform, new Vector2(365, 0), new Vector2(75, 75));
        Button playBtn = playBtnObj.GetComponent<Button>();
        HookButton(playBtn, () => controller.LoadSaveSlot(slotIndex), UIButtonAudio.ClickAudioType.Confirm);

        return new SlotRefs
        {
            thumbnail = imgThumb,
            titleText = titleText,
            dateText = dateText,
            levelText = levelText,
            playButton = playBtn,
            deleteButton = delBtn
        };
    }
}
