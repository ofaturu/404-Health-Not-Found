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

        const string scenePath = "Assets/Scenes/MainMenu.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            Debug.LogError($"Scene not found: {scenePath}");
            return;
        }

        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // 1. Load audio clips
        AudioClip bgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/Music/bgm_menu_ambient_forest.wav");
        AudioClip sfxHover = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/UI/sfx_ui_hover.wav");
        AudioClip sfxClick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/UI/sfx_ui_click.wav");
        AudioClip sfxConfirm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/UI/sfx_ui_confirm.wav");
        AudioClip sfxBack = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/UI/sfx_ui_back.wav");
        AudioClip sfxJump = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/Gameplay/sfx_jump.wav");
        AudioClip sfxLaptop = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/Gameplay/sfx_laptop_throw.wav");
        AudioClip sfxPickup = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/Gameplay/sfx_pickup.wav");
        AudioClip sfxDamage = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/Gameplay/sfx_damage.wav");
        AudioClip sfxDeath = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Audio/SFX/Gameplay/sfx_death.wav");

        // 2. Load panel sprites
        Sprite spContinue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Panels/ContinuePanel.png");
        Sprite spHowToPlay = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Panels/HowToPlayPanel.png");
        Sprite spSettings = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Panels/SettingsPanel.png");
        Sprite spAbout = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Panels/AboutPanel.png");
        Sprite spIconAbout = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_about_exclamation.png");
        Sprite spIconClose = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_close_x.png");

        // 3. Load thumbnails
        Sprite thumbL1 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Thumbnails/thumbnail_level1.png");
        Sprite thumbL2 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Thumbnails/thumbnail_level2.png");
        Sprite thumbL3 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Thumbnails/thumbnail_level3.png");
        Sprite thumbHidden = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Thumbnails/thumbnail_hidden.png");
        Sprite thumbEmpty = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Thumbnails/thumbnail_empty.png");

        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

        // 4. AudioManager
        GameObject audioMgrObj = GameObject.Find("AudioManager");
        if (audioMgrObj == null) audioMgrObj = new GameObject("AudioManager");

        AudioManager audioMgr = audioMgrObj.GetComponent<AudioManager>();
        if (audioMgr == null) audioMgr = audioMgrObj.AddComponent<AudioManager>();

        audioMgr.AssignClips(bgm, sfxHover, sfxClick, sfxConfirm, sfxBack,
            sfxJump, sfxLaptop, sfxPickup, sfxDamage, sfxDeath);

        // 5. GameManager / MainMenuController
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null) gmObj = new GameObject("GameManager");

        MainMenuController controller = gmObj.GetComponent<MainMenuController>();
        if (controller == null) controller = gmObj.AddComponent<MainMenuController>();

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            MainMenuController camCtrl = mainCam.GetComponent<MainMenuController>();
            if (camCtrl != null) UnityEngine.Object.DestroyImmediate(camCtrl);
        }

        // 6. Canvas
        Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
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

        Transform mainMenuPanel = canvas.transform.Find("MainMenuPanel");
        Button btnContinue = null;

        if (mainMenuPanel != null)
        {
            Button btnStart = FindButton(mainMenuPanel, "Start");
            btnContinue = FindButton(mainMenuPanel, "Continue");
            Button btnHowToPlay = FindButton(mainMenuPanel, "How To Play");
            Button btnSettings = FindButton(mainMenuPanel, "Settings");
            Button btnExit = FindButton(mainMenuPanel, "Exit Game");

            HookButton(btnStart, controller.NewGame, UIButtonAudio.ClickAudioType.Confirm);
            HookButton(btnContinue, controller.ContinueGame, UIButtonAudio.ClickAudioType.Click);
            HookButton(btnHowToPlay, controller.OpenHowToPlay, UIButtonAudio.ClickAudioType.Click);
            HookButton(btnSettings, controller.OpenSettings, UIButtonAudio.ClickAudioType.Click);
            HookButton(btnExit, controller.ExitGame, UIButtonAudio.ClickAudioType.Click);
        }
        else
        {
            Debug.LogWarning("MainMenuPanel was not found on the Canvas. Main menu buttons were not wired.");
        }

        // 7. How To Play panel
        Transform oldHowToPlay = canvas.transform.Find("HowToPlayPanel");
        GameObject howToPlayObj = oldHowToPlay != null
            ? oldHowToPlay.gameObject : new GameObject("HowToPlayPanel");

        howToPlayObj.transform.SetParent(canvas.transform, false);
        DestroyChildrenImmediate(howToPlayObj.transform);

        RectTransform rtHTP = GetOrAddRectTransform(howToPlayObj);
        SetCenteredRect(rtHTP, new Vector2(745, 465), new Vector2(0, -95));

        Image imgHTP = GetOrAddImage(howToPlayObj);
        imgHTP.sprite = spHowToPlay;
        imgHTP.type = Image.Type.Simple;
        imgHTP.preserveAspect = true;
        imgHTP.color = Color.white;
        imgHTP.raycastTarget = true;

        GameObject htpBackObj = CreateInvisibleButton("BackButton", howToPlayObj.transform,
            new Vector2(0, -184), new Vector2(240, 56));

        HookButton(htpBackObj.GetComponent<Button>(), controller.BackToMainMenu,
            UIButtonAudio.ClickAudioType.Back);

        howToPlayObj.SetActive(false);

        // 8. Settings panel
        Transform oldSettings = canvas.transform.Find("SettingPanel");
        if (oldSettings == null) oldSettings = canvas.transform.Find("SettingsPanel");

        GameObject settingsObj = oldSettings != null
            ? oldSettings.gameObject : new GameObject("SettingsPanel");

        settingsObj.name = "SettingsPanel";
        settingsObj.transform.SetParent(canvas.transform, false);
        DestroyChildrenImmediate(settingsObj.transform);

        RectTransform rtSet = GetOrAddRectTransform(settingsObj);
        SetCenteredRect(rtSet, new Vector2(769, 448), new Vector2(0, -95));

        Image imgSet = GetOrAddImage(settingsObj);
        imgSet.sprite = spSettings;
        imgSet.type = Image.Type.Simple;
        imgSet.preserveAspect = true;
        imgSet.color = Color.white;
        imgSet.raycastTarget = true;

        Slider musicSlider = CreateSimpleSlider("MusicSlider", settingsObj.transform,
            new Vector2(108, 62), new Vector2(220, 22), new Color(0.20f, 0.72f, 0.13f, 1f));

        TMP_Text musicText = CreateTMPLabel("MusicPercentText", settingsObj.transform,
            new Vector2(282, 62), new Vector2(70, 30), "70%", 20, fontAsset);
        musicText.alignment = TextAlignmentOptions.Center;
        musicText.fontStyle = FontStyles.Bold;

        musicSlider.onValueChanged.AddListener(controller.SetMusicVolume);
        musicSlider.onValueChanged.AddListener(val =>
            musicText.text = $"{Mathf.RoundToInt(val * 100)}%");

        Slider sfxSlider = CreateSimpleSlider("SFXSlider", settingsObj.transform,
            new Vector2(108, 14), new Vector2(220, 22), new Color(0.11f, 0.53f, 0.95f, 1f));

        TMP_Text sfxText = CreateTMPLabel("SFXPercentText", settingsObj.transform,
            new Vector2(282, 14), new Vector2(70, 30), "70%", 20, fontAsset);
        sfxText.alignment = TextAlignmentOptions.Center;
        sfxText.fontStyle = FontStyles.Bold;

        sfxSlider.onValueChanged.AddListener(controller.SetSFXVolume);
        sfxSlider.onValueChanged.AddListener(val =>
            sfxText.text = $"{Mathf.RoundToInt(val * 100)}%");

        GameObject btnPrevRes = CreateArrowButton("BtnPrevRes", settingsObj.transform,
            new Vector2(12, -34), new Vector2(34, 34), "<", fontAsset);

        HookButton(btnPrevRes.GetComponent<Button>(), controller.PrevResolution,
            UIButtonAudio.ClickAudioType.Click);

        TMP_Text resText = CreateTMPLabel("ResolutionText", settingsObj.transform,
            new Vector2(145, -34), new Vector2(210, 30), "1920 x 1080", 20, fontAsset);

        resText.alignment = TextAlignmentOptions.Center;
        resText.fontStyle = FontStyles.Bold;

        GameObject btnNextRes = CreateArrowButton("BtnNextRes", settingsObj.transform,
            new Vector2(278, -34), new Vector2(34, 34), ">", fontAsset);

        HookButton(btnNextRes.GetComponent<Button>(), controller.NextResolution,
            UIButtonAudio.ClickAudioType.Click);

        Toggle fsToggle = CreateSimpleToggle("FullscreenToggle", settingsObj.transform,
            new Vector2(108, -80), new Vector2(190, 28), "Fullscreen", fontAsset);

        fsToggle.onValueChanged.AddListener(controller.SetFullscreen);

        GameObject setBackObj = CreateInvisibleButton("BackButton", settingsObj.transform,
            new Vector2(0, -184), new Vector2(240, 56));

        HookButton(setBackObj.GetComponent<Button>(), controller.BackToMainMenu,
            UIButtonAudio.ClickAudioType.Back);

        settingsObj.SetActive(false);

        // 9. Continue panel
        Transform oldContinue = canvas.transform.Find("ContinuePanel");

        GameObject continueObj = oldContinue != null
            ? oldContinue.gameObject : new GameObject("ContinuePanel");

        continueObj.transform.SetParent(canvas.transform, false);
        DestroyChildrenImmediate(continueObj.transform);

        RectTransform rtCont = GetOrAddRectTransform(continueObj);
        SetCenteredRect(rtCont, new Vector2(875, 825), new Vector2(0, -110));
        continueObj.transform.localScale = new Vector3(0.76f, 0.76f, 1f);

        Image imgCont = GetOrAddImage(continueObj);
        imgCont.sprite = spContinue;
        imgCont.type = Image.Type.Simple;
        imgCont.preserveAspect = true;
        imgCont.color = Color.white;
        imgCont.raycastTarget = true;

        SlotRefs slot1 = BuildSlotUI("Slot1", continueObj.transform, new Vector2(0, 66),
            1, controller, fontAsset, thumbL1);

        SlotRefs slot2 = BuildSlotUI("Slot2", continueObj.transform, new Vector2(0, -150),
            2, controller, fontAsset, thumbL2);

        GameObject contBackObj = CreateInvisibleButton("BackButton", continueObj.transform,
            new Vector2(0, -342), new Vector2(260, 65));

        HookButton(contBackObj.GetComponent<Button>(), controller.BackToMainMenu,
            UIButtonAudio.ClickAudioType.Back);

        continueObj.SetActive(false);

        // 10. About button
        Transform oldAboutBtn = canvas.transform.Find("AboutButton");

        GameObject aboutBtnObj = oldAboutBtn != null
            ? oldAboutBtn.gameObject : new GameObject("AboutButton");

        aboutBtnObj.transform.SetParent(canvas.transform, false);

        RectTransform rtAB = GetOrAddRectTransform(aboutBtnObj);
        rtAB.anchorMin = rtAB.anchorMax = Vector2.one;
        rtAB.pivot = Vector2.one;
        rtAB.anchoredPosition = new Vector2(-36, -36);
        rtAB.sizeDelta = new Vector2(76, 76);

        Image imgAB = GetOrAddImage(aboutBtnObj);
        imgAB.sprite = spIconAbout;
        imgAB.preserveAspect = true;
        imgAB.color = Color.white;

        Button btnAB = aboutBtnObj.GetComponent<Button>();
        if (btnAB == null) btnAB = aboutBtnObj.AddComponent<Button>();

        HookButton(btnAB, controller.OpenAboutPanel,
            UIButtonAudio.ClickAudioType.Click);

        // 11. About panel
        Transform oldAboutPanel = canvas.transform.Find("AboutPanel");

        GameObject aboutPanelObj = oldAboutPanel != null
            ? oldAboutPanel.gameObject : new GameObject("AboutPanel");

        aboutPanelObj.transform.SetParent(canvas.transform, false);
        DestroyChildrenImmediate(aboutPanelObj.transform);

        RectTransform rtAP = GetOrAddRectTransform(aboutPanelObj);
        SetCenteredRect(rtAP, new Vector2(769, 448), new Vector2(0, -95));

        Image imgAP = GetOrAddImage(aboutPanelObj);
        imgAP.sprite = spAbout;
        imgAP.type = Image.Type.Simple;
        imgAP.preserveAspect = true;
        imgAP.color = Color.white;
        imgAP.raycastTarget = true;

        Button closeBtn = null;

        GameObject apBackObj = CreateInvisibleButton("BackButton", aboutPanelObj.transform,
            new Vector2(0, -184), new Vector2(240, 56));

        Button apBackBtn = apBackObj.GetComponent<Button>();
        HookButton(apBackBtn, controller.BackToMainMenu,
            UIButtonAudio.ClickAudioType.Back);

        GameObject apScroll = new GameObject("ScrollView");
        apScroll.transform.SetParent(aboutPanelObj.transform, false);

        RectTransform rtScroll = GetOrAddRectTransform(apScroll);
        SetCenteredRect(rtScroll, new Vector2(544, 174), new Vector2(-8, -4));

        ScrollRect apSr = apScroll.AddComponent<ScrollRect>();
        apSr.horizontal = false;
        apSr.vertical = true;
        apSr.movementType = ScrollRect.MovementType.Clamped;

        GameObject apView = new GameObject("Viewport");
        apView.transform.SetParent(apScroll.transform, false);

        RectTransform rtView = GetOrAddRectTransform(apView);
        rtView.anchorMin = Vector2.zero;
        rtView.anchorMax = Vector2.one;
        rtView.pivot = new Vector2(0, 1);
        rtView.sizeDelta = Vector2.zero;

        apView.AddComponent<RectMask2D>();
        apSr.viewport = rtView;

        GameObject apContent = new GameObject("Content");
        apContent.transform.SetParent(apView.transform, false);

        RectTransform rtContent = GetOrAddRectTransform(apContent);
        rtContent.anchorMin = new Vector2(0, 1);
        rtContent.anchorMax = new Vector2(1, 1);
        rtContent.pivot = new Vector2(0.5f, 1);
        rtContent.sizeDelta = Vector2.zero;

        apSr.content = rtContent;

        TMP_Text tHeader = CreateTMPLabel("HeaderText", apContent.transform, Vector2.zero,
            Vector2.zero, "<b>404 – HEALTH NOT FOUND</b>\n<size=78%>2D Pixel Art Platformer</size>", 20, fontAsset);

        tHeader.alignment = TextAlignmentOptions.Center;

        TMP_Text tAbout = CreateTMPLabel("AboutText", apContent.transform, Vector2.zero,
            Vector2.zero, "<size=115%><b>ABOUT THE GAME</b></size>\n...", 18, fontAsset);

        TMP_Text tStory = CreateTMPLabel("StoryText", apContent.transform, Vector2.zero,
            Vector2.zero, "<size=115%><b>STORY</b></size>\n...", 18, fontAsset);

        TMP_Text tDev = CreateTMPLabel("DeveloperText", apContent.transform, Vector2.zero,
            Vector2.zero, "<size=115%><b>DEVELOPER / CREATOR</b></size>\n...", 18, fontAsset);

        TMP_Text tMade = CreateTMPLabel("MadeWithText", apContent.transform, Vector2.zero,
            Vector2.zero, "<size=115%><b>MADE WITH</b></size>\n...", 18, fontAsset);

        TMP_Text tVerCred = CreateTMPLabel("VersionAndCreditsText", apContent.transform,
            Vector2.zero, Vector2.zero,
            "<size=115%><b>VERSION & CREDITS</b></size>\n...", 18, fontAsset);

        AboutMenuController aboutCtrl = aboutPanelObj.GetComponent<AboutMenuController>();
        if (aboutCtrl == null)
            aboutCtrl = aboutPanelObj.AddComponent<AboutMenuController>();

        aboutCtrl.SetupLayout();
        aboutCtrl.ApplyContentToUI();

        SerializedObject soAbout = new SerializedObject(aboutCtrl);

        SetObjectReference(soAbout, "headerText", tHeader);
        SetObjectReference(soAbout, "aboutText", tAbout);
        SetObjectReference(soAbout, "storyText", tStory);
        SetObjectReference(soAbout, "developerText", tDev);
        SetObjectReference(soAbout, "madeWithText", tMade);
        SetObjectReference(soAbout, "versionAndCreditsText", tVerCred);
        SetObjectReference(soAbout, "closeButton", closeBtn);
        SetObjectReference(soAbout, "backButton", apBackBtn);
        SetObjectReference(soAbout, "scrollRect", apSr);

        soAbout.ApplyModifiedProperties();

        aboutPanelObj.SetActive(false);

        // 12. Bind serialized fields on MainMenuController
        SerializedObject so = new SerializedObject(controller);

        so.FindProperty("firstLevelScene").stringValue = "level1";

        SetObjectReference(so, "mainMenuPanel",
            mainMenuPanel != null ? mainMenuPanel.gameObject : null);

        SetObjectReference(so, "continuePanel", continueObj);
        SetObjectReference(so, "howToPlayPanel", howToPlayObj);
        SetObjectReference(so, "settingsPanel", settingsObj);
        SetObjectReference(so, "aboutPanel", aboutPanelObj);
        SetObjectReference(so, "continueButton", btnContinue);
        SetObjectReference(so, "aboutButton", btnAB);

        BindSlot(so, "slot1", slot1);
        BindSlot(so, "slot2", slot2);

        SetObjectReference(so, "thumbnailLevel1", thumbL1);
        SetObjectReference(so, "thumbnailLevel2", thumbL2);
        SetObjectReference(so, "thumbnailLevel3", thumbL3);
        SetObjectReference(so, "thumbnailHidden", thumbHidden);
        SetObjectReference(so, "thumbnailEmpty", thumbEmpty);

        SetObjectReference(so, "musicSlider", musicSlider);
        SetObjectReference(so, "sfxSlider", sfxSlider);
        SetObjectReference(so, "musicPercentText", musicText);
        SetObjectReference(so, "sfxPercentText", sfxText);
        SetObjectReference(so, "resolutionText", resText);
        SetObjectReference(so, "fullscreenToggle", fsToggle);

        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[MainMenuBuilder] Main Menu successfully configured and saved!");
    }

    private static void DestroyChildrenImmediate(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
    }

    private static RectTransform GetOrAddRectTransform(GameObject obj)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        if (rt == null) rt = obj.AddComponent<RectTransform>();
        return rt;
    }

    private static void SetCenteredRect(RectTransform rt, Vector2 size, Vector2 pos)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
    }

    private static Image GetOrAddImage(GameObject obj)
    {
        Image img = obj.GetComponent<Image>();
        if (img == null) img = obj.AddComponent<Image>();
        return img;
    }

    private static void SetObjectReference(SerializedObject so,
        string propertyName, UnityEngine.Object value)
    {
        SerializedProperty property = so.FindProperty(propertyName);

        if (property == null)
        {
            Debug.LogWarning(
                $"Serialized field '{propertyName}' was not found on {so.targetObject.name}.");
            return;
        }

        property.objectReferenceValue = value;
    }

    private static void BindSlot(SerializedObject so, string prefix, SlotRefs slot)
    {
        SetObjectReference(so, prefix + "Thumbnail", slot.thumbnail);
        SetObjectReference(so, prefix + "TitleText", slot.titleText);
        SetObjectReference(so, prefix + "DateText", slot.dateText);
        SetObjectReference(so, prefix + "LevelText", slot.levelText);
        SetObjectReference(so, prefix + "PlayButton", slot.playButton);
        SetObjectReference(so, prefix + "DeleteButton", slot.deleteButton);
    }

    private static Button FindButton(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private static void HookButton(Button btn,
        UnityEngine.Events.UnityAction action,
        UIButtonAudio.ClickAudioType audioType)
    {
        if (btn == null) return;

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);

        UIButtonAudio btnAudio = btn.GetComponent<UIButtonAudio>();

        if (btnAudio == null)
            btnAudio = btn.gameObject.AddComponent<UIButtonAudio>();

        btnAudio.SetClickType(audioType);
    }

    private static GameObject CreateInvisibleButton(string name,
        Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        SetCenteredRect(rt, size, pos);

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.005f);
        img.raycastTarget = true;

        obj.AddComponent<Button>();

        return obj;
    }

    private static TMP_Text CreateTMPLabel(string name, Transform parent,
        Vector2 pos, Vector2 size, string text, float fontSize, TMP_FontAsset font)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        SetCenteredRect(rt, size, pos);

        TMP_Text tmp = obj.AddComponent<TextMeshProUGUI>();

        if (font != null)
            tmp.font = font;

        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = new Color(0.22f, 0.14f, 0.06f, 1f);
        tmp.alignment = TextAlignmentOptions.Left;

        // Updated TextMeshPro API; replaces obsolete enableWordWrapping.
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;

        return tmp;
    }

    private static GameObject CreateArrowButton(string name,
        Transform parent, Vector2 pos, Vector2 size,
        string symbol, TMP_FontAsset font)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rt = obj.AddComponent<RectTransform>();
        SetCenteredRect(rt, size, pos);

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.95f, 0.52f, 0.08f, 1f);
        img.raycastTarget = true;

        obj.AddComponent<Button>();

        TMP_Text lbl = CreateTMPLabel("ArrowText", obj.transform, Vector2.zero, size, symbol, 20, font);
        lbl.alignment = TextAlignmentOptions.Center;
        lbl.color = Color.white;
        lbl.fontStyle = FontStyles.Bold;

        return obj;
    }

    private static Slider CreateSimpleSlider(string name,
        Transform parent, Vector2 pos, Vector2 size, Color fillColor)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform rt = sliderObj.AddComponent<RectTransform>();
        SetCenteredRect(rt, size, pos);

        Image bgImg = sliderObj.AddComponent<Image>();
        bgImg.color = new Color(0.71f, 0.55f, 0.35f, 1f);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.7f;
        slider.targetGraphic = bgImg;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);

        RectTransform rtFA = fillArea.AddComponent<RectTransform>();
        rtFA.anchorMin = Vector2.zero;
        rtFA.anchorMax = Vector2.one;
        rtFA.sizeDelta = new Vector2(-10, 0);

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform, false);

        RectTransform rtFill = fillObj.AddComponent<RectTransform>();
        rtFill.sizeDelta = Vector2.zero;

        Image fillImg = fillObj.AddComponent<Image>();
        fillImg.color = fillColor;

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);

        RectTransform rtHA = handleArea.AddComponent<RectTransform>();
        rtHA.anchorMin = Vector2.zero;
        rtHA.anchorMax = Vector2.one;
        rtHA.sizeDelta = new Vector2(-12, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);

        RectTransform rtH = handle.AddComponent<RectTransform>();
        rtH.sizeDelta = new Vector2(20, 24);

        Image hImg = handle.AddComponent<Image>();
        hImg.color = new Color(0.62f, 0.32f, 0.11f, 1f);

        slider.handleRect = rtH;
        slider.fillRect = rtFill;

        return slider;
    }

    private static Toggle CreateSimpleToggle(string name,
        Transform parent, Vector2 pos, Vector2 size,
        string label, TMP_FontAsset font)
    {
        GameObject toggleObj = new GameObject(name);
        toggleObj.transform.SetParent(parent, false);

        RectTransform rt = toggleObj.AddComponent<RectTransform>();
        SetCenteredRect(rt, size, pos);

        Toggle toggle = toggleObj.AddComponent<Toggle>();
        toggle.isOn = Screen.fullScreen;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(toggleObj.transform, false);

        RectTransform rtBg = bgObj.AddComponent<RectTransform>();
        rtBg.anchorMin = new Vector2(0, 0.5f);
        rtBg.anchorMax = new Vector2(0, 0.5f);
        rtBg.pivot = new Vector2(0, 0.5f);
        rtBg.anchoredPosition = Vector2.zero;
        rtBg.sizeDelta = new Vector2(20, 20);

        Image imgBg = bgObj.AddComponent<Image>();
        imgBg.color = new Color(0.2f, 0.15f, 0.1f, 1f);

        toggle.targetGraphic = imgBg;

        GameObject checkObj = new GameObject("Checkmark");
        checkObj.transform.SetParent(bgObj.transform, false);

        RectTransform rtCheck = checkObj.AddComponent<RectTransform>();
        rtCheck.anchorMin = rtCheck.anchorMax = new Vector2(0.5f, 0.5f);
        rtCheck.pivot = new Vector2(0.5f, 0.5f);
        rtCheck.sizeDelta = new Vector2(14, 14);

        Image imgCheck = checkObj.AddComponent<Image>();
        imgCheck.color = new Color(0.3f, 0.9f, 0.3f, 1f);

        toggle.graphic = imgCheck;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(toggleObj.transform, false);

        RectTransform rtLabel = labelObj.AddComponent<RectTransform>();
        rtLabel.anchorMin = Vector2.zero;
        rtLabel.anchorMax = Vector2.one;
        rtLabel.offsetMin = new Vector2(28, 0);
        rtLabel.offsetMax = Vector2.zero;

        TMP_Text tmpLabel = labelObj.AddComponent<TextMeshProUGUI>();

        if (font != null)
            tmpLabel.font = font;

        tmpLabel.text = label;
        tmpLabel.fontSize = 18;
        tmpLabel.color = new Color(0.22f, 0.14f, 0.06f, 1f);
        tmpLabel.alignment = TextAlignmentOptions.MidlineLeft;
        tmpLabel.raycastTarget = false;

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

    private static SlotRefs BuildSlotUI(string name,
        Transform parent, Vector2 pos, int slotIndex,
        MainMenuController controller, TMP_FontAsset font,
        Sprite defaultThumb)
    {
        GameObject slotObj = new GameObject(name);
        slotObj.transform.SetParent(parent, false);

        RectTransform rt = slotObj.AddComponent<RectTransform>();
        SetCenteredRect(rt, new Vector2(700, 180), pos);

        GameObject thumbObj = new GameObject("Thumbnail");
        thumbObj.transform.SetParent(slotObj.transform, false);

        RectTransform rtThumb = thumbObj.AddComponent<RectTransform>();
        SetCenteredRect(rtThumb, new Vector2(210, 134), new Vector2(-205, 0));

        Image imgThumb = thumbObj.AddComponent<Image>();
        imgThumb.sprite = defaultThumb;
        imgThumb.preserveAspect = false;

        TMP_Text titleText = CreateTMPLabel("Title", slotObj.transform,
            new Vector2(42, 44), new Vector2(220, 32),
            $"Save {slotIndex}", 24, font);

        titleText.fontStyle = FontStyles.Bold;

        GameObject delBtnObj = new GameObject("DeleteButton");
        delBtnObj.transform.SetParent(slotObj.transform, false);

        RectTransform rtDel = delBtnObj.AddComponent<RectTransform>();
        SetCenteredRect(rtDel, new Vector2(78, 28), new Vector2(228, 44));

        Image imgDel = delBtnObj.AddComponent<Image>();
        imgDel.color = new Color(0.76f, 0.25f, 0.21f, 0.95f);

        Button delBtn = delBtnObj.AddComponent<Button>();

        TMP_Text delText = CreateTMPLabel("DelText", delBtnObj.transform,
            Vector2.zero, new Vector2(78, 28), "HAPUS", 14, font);

        delText.alignment = TextAlignmentOptions.Center;
        delText.color = Color.white;
        delText.fontStyle = FontStyles.Bold;

        HookButton(delBtn, () => controller.DeleteSaveSlot(slotIndex),
            UIButtonAudio.ClickAudioType.Back);

        TMP_Text dateText = CreateTMPLabel("Date", slotObj.transform,
            new Vector2(58, 6), new Vector2(250, 26),
            "03/11/2026 14:32", 18, font);

        TMP_Text levelText = CreateTMPLabel("Level", slotObj.transform,
            new Vector2(58, -30), new Vector2(250, 26),
            $"Level {slotIndex}", 18, font);

        GameObject playBtnObj = CreateInvisibleButton("PlayButton",
            slotObj.transform, new Vector2(362, 0), new Vector2(70, 75));

        Button playBtn = playBtnObj.GetComponent<Button>();

        HookButton(playBtn, () => controller.LoadSaveSlot(slotIndex),
            UIButtonAudio.ClickAudioType.Confirm);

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