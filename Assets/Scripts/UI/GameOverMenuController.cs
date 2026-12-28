using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenuController : MonoBehaviour
{
    private const string FirstLevelScene = "level1";
    private const string MainMenuScene = "MainMenu";

    private static GameOverMenuController instance;

    private Canvas menuCanvas;
    private CanvasGroup canvasGroup;
    private GameObject panelRoot;
    private PlayerHealth subscribedHealth;
    private TMP_FontAsset uiFont;
    private bool isShowing;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
            return;

        GameObject go = new GameObject("GameOverMenuController");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<GameOverMenuController>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnsubscribeHealth();
    }

    private void Start()
    {
        BindCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        isShowing = false;
        if (panelRoot != null)
            panelRoot.SetActive(false);

        BindCurrentScene();
    }

    private void BindCurrentScene()
    {
        UnsubscribeHealth();

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Equals(MainMenuScene, StringComparison.OrdinalIgnoreCase))
            return;

        TMP_Text anyTmp = FindFirstObjectByType<TMP_Text>();
        if (anyTmp != null)
            uiFont = anyTmp.font;

        PlayerHealth ph = FindFirstObjectByType<PlayerHealth>();
        if (ph != null)
        {
            subscribedHealth = ph;
            subscribedHealth.OnDeath += HandlePlayerDeath;
        }
    }

    private void UnsubscribeHealth()
    {
        if (subscribedHealth != null)
        {
            subscribedHealth.OnDeath -= HandlePlayerDeath;
            subscribedHealth = null;
        }
    }

    private void HandlePlayerDeath()
    {
        if (isShowing)
            return;

        isShowing = true;

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null)
            pc.canMove = false;

        if (QuizManager.Instance != null)
            QuizManager.Instance.ForceCloseOnDeath();

        GameOverButtons legacy = FindFirstObjectByType<GameOverButtons>();
        if (legacy != null && legacy.gameObject != null)
            legacy.gameObject.SetActive(false);

        EnsureMenuUI();
        panelRoot.SetActive(true);
        Time.timeScale = 0f;

        StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        if (canvasGroup == null)
            yield break;

        canvasGroup.alpha = 0f;
        float t = 0f;
        const float duration = 0.25f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private void EnsureMenuUI()
    {
        if (panelRoot != null)
            return;

        Color woodDark = new Color(0.23f, 0.14f, 0.08f, 1f);
        Color woodMid = new Color(0.36f, 0.22f, 0.13f, 1f);
        Color brass = new Color(0.83f, 0.64f, 0.29f, 1f);
        Color parchment = new Color(0.91f, 0.85f, 0.73f, 1f);
        Color crimson = new Color(0.72f, 0.15f, 0.13f, 1f);

        GameObject canvasObj = new GameObject("GameOverCanvas");
        canvasObj.transform.SetParent(transform, false);

        menuCanvas = canvasObj.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        panelRoot = new GameObject("GameOverOverlay", typeof(RectTransform), typeof(Image));
        panelRoot.transform.SetParent(canvasObj.transform, false);
        canvasGroup = panelRoot.AddComponent<CanvasGroup>();

        RectTransform overlayRt = panelRoot.GetComponent<RectTransform>();
        overlayRt.anchorMin = Vector2.zero;
        overlayRt.anchorMax = Vector2.one;
        overlayRt.offsetMin = Vector2.zero;
        overlayRt.offsetMax = Vector2.zero;
        panelRoot.GetComponent<Image>().color = new Color(0.04f, 0.06f, 0.10f, 0.78f);

        // Framed wooden parchment panel matching HowToPlayPanel & PauseMenu
        GameObject card = new GameObject("GameOverPanelCard", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(panelRoot.transform, false);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(540f, 480f);

        Image cardImg = card.GetComponent<Image>();
        Sprite panelSp = Resources.Load<Sprite>("UI/Common/wooden_parchment_panel");
        if (panelSp != null)
        {
            cardImg.sprite = panelSp;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = Color.white;
        }
        else
        {
            cardImg.color = parchment;
            Outline outer = card.AddComponent<Outline>();
            outer.effectColor = woodDark;
            outer.effectDistance = new Vector2(5f, -5f);

            GameObject innerBorder = new GameObject("InnerBorder", typeof(RectTransform), typeof(Image));
            innerBorder.transform.SetParent(card.transform, false);
            RectTransform ibRt = innerBorder.GetComponent<RectTransform>();
            ibRt.anchorMin = Vector2.zero;
            ibRt.anchorMax = Vector2.one;
            ibRt.offsetMin = new Vector2(10f, 10f);
            ibRt.offsetMax = new Vector2(-10f, -10f);
            innerBorder.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            Outline ibOut = innerBorder.AddComponent<Outline>();
            ibOut.effectColor = brass;
            ibOut.effectDistance = new Vector2(2f, -2f);
        }

        CreateText(
            card.transform,
            "TitleText",
            "GAME OVER",
            new Vector2(0f, 174f),
            new Vector2(440f, 54f),
            36,
            crimson,
            FontStyles.Bold
        );

        CreateText(
            card.transform,
            "SubtitleText",
            "HP Milo Habis! Jaga kesehatanmu dan coba lagi.",
            new Vector2(0f, 122f),
            new Vector2(440f, 40f),
            18,
            woodDark,
            FontStyles.Bold
        );

        CreateSpriteButton(
            card.transform,
            "RestartGameButton",
            "RESTART GAME",
            "UI/GameOver/btn_restart_game",
            new Vector2(0f, 32f),
            new Vector2(360f, 82f),
            new Color(0.90f, 0.50f, 0.08f, 1f),
            brass,
            OnRestartFromBeginningClicked
        );

        CreateSpriteButton(
            card.transform,
            "RetryLevelButton",
            "RETRY LEVEL",
            "UI/GameOver/btn_retry_level",
            new Vector2(0f, -64f),
            new Vector2(360f, 82f),
            woodMid,
            brass,
            OnRetryLevelClicked
        );

        CreateSpriteButton(
            card.transform,
            "MainMenuButton",
            "MAIN MENU",
            "UI/PauseButtons/btn_exit_menu",
            new Vector2(0f, -160f),
            new Vector2(360f, 82f),
            woodMid,
            brass,
            OnMainMenuClicked
        );

        panelRoot.SetActive(false);
    }

    private void CreateText(
        Transform parent,
        string objName,
        string content,
        Vector2 anchoredPos,
        Vector2 size,
        float fontSize,
        Color color,
        FontStyles style)
    {
        GameObject go = new GameObject(objName);
        go.transform.SetParent(parent, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (uiFont != null)
            tmp.font = uiFont;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.Normal;
    }

    private void CreateSpriteButton(
        Transform parent,
        string objName,
        string fallbackLabel,
        string resourcePath,
        Vector2 anchoredPos,
        Vector2 size,
        Color fallbackColor,
        Color outlineColor,
        UnityAction onClick)
    {
        GameObject btnObj = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = btnObj.GetComponent<Image>();
        Sprite spr = Resources.Load<Sprite>(resourcePath);
        if (spr != null)
        {
            img.sprite = spr;
            img.preserveAspect = true;
            img.color = Color.white;
        }
        else
        {
            img.color = fallbackColor;
            Outline o = btnObj.AddComponent<Outline>();
            o.effectColor = outlineColor;
            o.effectDistance = new Vector2(2f, -2f);
            CreateText(btnObj.transform, "Label", fallbackLabel, Vector2.zero, size - new Vector2(20f, 12f), 22, Color.white, FontStyles.Bold);
        }

        Button btn = btnObj.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 0.96f, 0.88f, 1f);
        cb.pressedColor = new Color(0.84f, 0.80f, 0.74f, 1f);
        btn.colors = cb;
        btn.onClick.AddListener(onClick);
    }

    private void OnRestartFromBeginningClicked()
    {
        AudioManager.Instance?.PlayClick();
        Time.timeScale = 1f;
        isShowing = false;
        if (panelRoot != null)
            panelRoot.SetActive(false);

        GameProgress.ResetPlayerState();
        if (KeyManager.Instance != null)
            KeyManager.Instance.ResetAllKeys();

        SceneManager.LoadScene(FirstLevelScene);
    }

    private void OnRetryLevelClicked()
    {
        AudioManager.Instance?.PlayClick();
        Time.timeScale = 1f;
        isShowing = false;
        if (panelRoot != null)
            panelRoot.SetActive(false);

        GameProgress.ResetHealthOnly();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnMainMenuClicked()
    {
        AudioManager.Instance?.PlayBack();
        Time.timeScale = 1f;
        isShowing = false;
        if (panelRoot != null)
            panelRoot.SetActive(false);

        SceneManager.LoadScene(MainMenuScene);
    }
}
