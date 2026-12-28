using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroStoryController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private string nextSceneName = "level1";

    [Header("Game Sprites (Inspector Editable)")]
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Sprite miloSprite;
    [SerializeField] private Sprite enemySprite;
    [SerializeField] private Sprite keySprite;
    [SerializeField] private Sprite waterBottleSprite;
    [SerializeField] private Sprite coffeeSprite;

    private TMP_FontAsset uiFont;
    private TMP_Text pageBadgeText;
    private GameObject[] pages = new GameObject[3];
    private Button prevButton;
    private Button nextButton;
    private Image nextButtonImage;
    private TMP_Text nextButtonFallbackLabel;

    private Sprite nextSprite;
    private Sprite startSprite;

    private int currentPage;

    private void Start()
    {
        Time.timeScale = 1f;

        TMP_Text anyTmp = FindFirstObjectByType<TMP_Text>();
        if (anyTmp != null)
            uiFont = anyTmp.font;

        nextSprite = Resources.Load<Sprite>("UI/Intro/btn_next");
        startSprite = Resources.Load<Sprite>("UI/Intro/btn_start");

        BuildUI();
        ShowPage(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.Return))
            NextPage();
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            PrevPage();
        else if (Input.GetKeyDown(KeyCode.Escape))
            StartLevel1();
    }

    private void BuildUI()
    {
        Color woodDark = new Color(0.23f, 0.14f, 0.08f, 1f);
        Color woodMid = new Color(0.36f, 0.22f, 0.13f, 1f);
        Color brass = new Color(0.83f, 0.64f, 0.29f, 1f);
        Color parchment = new Color(0.95f, 0.89f, 0.76f, 1f);
        Color orangeBtn = new Color(0.90f, 0.50f, 0.08f, 1f);

        GameObject canvasObj = new GameObject("IntroCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Fullscreen Background
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.raycastTarget = false;
        if (backgroundSprite != null)
        {
            bgImg.sprite = backgroundSprite;
            bgImg.color = Color.white;
        }
        else
        {
            bgImg.color = new Color(0.10f, 0.13f, 0.22f, 1f);
        }

        // Soft Dim Overlay
        GameObject dimObj = new GameObject("DimOverlay", typeof(RectTransform), typeof(Image));
        dimObj.transform.SetParent(canvasObj.transform, false);
        RectTransform dimRt = dimObj.GetComponent<RectTransform>();
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;
        dimRt.offsetMin = Vector2.zero;
        dimRt.offsetMax = Vector2.zero;
        Image dimImg = dimObj.GetComponent<Image>();
        dimImg.color = new Color(0.04f, 0.06f, 0.12f, 0.45f);
        dimImg.raycastTarget = false;

        // Main Wooden Parchment Panel (matching HowToPlayPanel)
        GameObject panel = new GameObject("StoryPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRt = panel.GetComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(1260f, 760f);

        Image panelImg = panel.GetComponent<Image>();
        panelImg.raycastTarget = false;
        Sprite panelSp = Resources.Load<Sprite>("UI/Common/wooden_parchment_panel");
        if (panelSp != null)
        {
            panelImg.sprite = panelSp;
            panelImg.type = Image.Type.Sliced;
            panelImg.color = Color.white;
        }
        else
        {
            panelImg.color = parchment;
            Outline outer = panel.AddComponent<Outline>();
            outer.effectColor = woodDark;
            outer.effectDistance = new Vector2(6f, -6f);
        }

        CreateText(
            panel.transform, "HeaderTitle", "PROLOGUE: 404 HEALTH NOT FOUND",
            new Vector2(0f, 252f), new Vector2(980f, 48f), 32, woodDark, FontStyles.Bold, TextAlignmentOptions.Center, false
        );

        pageBadgeText = CreateText(
            panel.transform, "PageBadge", "1 / 3  •  STORY",
            new Vector2(0f, 212f), new Vector2(600f, 30f), 19, woodMid, FontStyles.Bold, TextAlignmentOptions.Center, false
        );

        // Safe Inner Content Area inside wooden frame
        GameObject contentArea = new GameObject("ContentArea", typeof(RectTransform));
        contentArea.transform.SetParent(panel.transform, false);
        RectTransform caRt = contentArea.GetComponent<RectTransform>();
        caRt.anchorMin = new Vector2(0.5f, 0.5f);
        caRt.anchorMax = new Vector2(0.5f, 0.5f);
        caRt.anchoredPosition = new Vector2(0f, 10f);
        caRt.sizeDelta = new Vector2(980f, 380f);

        pages[0] = BuildPage1Story(contentArea.transform, woodDark, woodMid);
        pages[1] = BuildPage2Characters(contentArea.transform, woodDark, woodMid);
        pages[2] = BuildPage3Gameplay(contentArea.transform, woodDark, woodMid);

        // Bottom Navigation Sprite Buttons
        CreateSpriteActionButton(
            panel.transform, "SkipButton", "SKIP", "UI/Intro/btn_skip",
            new Vector2(-340f, -238f), new Vector2(210f, 70f), woodMid, brass, StartLevel1, out _, out _
        );

        CreateSpriteActionButton(
            panel.transform, "PrevButton", "BACK", "UI/PauseButtons/btn_back",
            new Vector2(105f, -238f), new Vector2(210f, 70f), woodMid, brass, PrevPage, out _, out _
        );
        prevButton = panel.transform.Find("PrevButton").GetComponent<Button>();

        nextButton = CreateSpriteActionButton(
            panel.transform, "NextButton", "NEXT", "UI/Intro/btn_next",
            new Vector2(340f, -238f), new Vector2(230f, 74f), orangeBtn, brass, NextPage, out nextButtonImage, out nextButtonFallbackLabel
        );
    }

    private GameObject BuildPage1Story(Transform parent, Color woodDark, Color woodMid)
    {
        GameObject page = CreatePageRoot("Page1_Story", parent);

        CreateSpriteBox(page.transform, "MiloPortrait", miloSprite, Color.white, new Vector2(-320f, 15f), new Vector2(220f, 220f));
        CreateText(page.transform, "MiloCaption", "MILO", new Vector2(-320f, -120f), new Vector2(220f, 36f), 24, woodDark, FontStyles.Bold, TextAlignmentOptions.Center, false);

        string story =
            "Milo adalah mahasiswa yang sering begadang, lupa minum air putih, dan menumpuk stres hingga akhirnya jatuh sakit.\n\n" +
            "Saat tersadar, ia terjebak di dunia digital misterius bernama \"404 Health Not Found\"!\n\n" +
            "Untuk kembali pulih, Milo harus menaklukkan 3 dunia kesehatan:\n" +
            "  •  Level 1 : Kesehatan Tubuh\n" +
            "  •  Level 2 : Kesehatan Mental\n" +
            "  •  Level 3 : Lingkungan, Digital & P3K";

        TMP_Text storyTxt = CreateText(page.transform, "StoryText", story, new Vector2(145f, 0f), new Vector2(640f, 350f), 21, woodDark, FontStyles.Normal, TextAlignmentOptions.Left, true);
        storyTxt.lineSpacing = 8f;
        return page;
    }

    private GameObject BuildPage2Characters(Transform parent, Color woodDark, Color woodMid)
    {
        GameObject page = CreatePageRoot("Page2_Characters", parent);

        CreateSpriteBox(page.transform, "MiloChar", miloSprite, Color.white, new Vector2(-310f, 65f), new Vector2(165f, 165f));
        CreateText(
            page.transform, "MiloDesc",
            "MILO (Karakter Utama)\nBerlari, melompat melewati lava & platform, serta menjawab kuis kesehatan untuk memulihkan diri.",
            new Vector2(-310f, -85f), new Vector2(330f, 130f), 19, woodDark, FontStyles.Normal, TextAlignmentOptions.Center, true
        );

        CreateSpriteBox(page.transform, "EnemyGreen", enemySprite, new Color(0.3f, 0.95f, 0.35f, 1f), new Vector2(25f, 110f), new Vector2(84f, 84f));
        CreateText(page.transform, "EnemyGreenTxt", "Level 1 — Virus Kesehatan Tubuh (Hijau)", new Vector2(270f, 110f), new Vector2(370f, 64f), 19, woodDark, FontStyles.Bold, TextAlignmentOptions.Left, true);

        CreateSpriteBox(page.transform, "EnemyRed", enemySprite, new Color(0.95f, 0.28f, 0.28f, 1f), new Vector2(25f, 0f), new Vector2(84f, 84f));
        CreateText(page.transform, "EnemyRedTxt", "Level 2 — Virus Kesehatan Mental (Merah)", new Vector2(270f, 0f), new Vector2(370f, 64f), 19, woodDark, FontStyles.Bold, TextAlignmentOptions.Left, true);

        CreateSpriteBox(page.transform, "EnemyBlue", enemySprite, new Color(0.28f, 0.62f, 1f, 1f), new Vector2(25f, -110f), new Vector2(84f, 84f));
        CreateText(page.transform, "EnemyBlueTxt", "Level 3 — Virus Lingkungan & P3K (Biru)", new Vector2(270f, -110f), new Vector2(370f, 64f), 19, woodDark, FontStyles.Bold, TextAlignmentOptions.Left, true);

        return page;
    }

    private GameObject BuildPage3Gameplay(Transform parent, Color woodDark, Color woodMid)
    {
        GameObject page = CreatePageRoot("Page3_Gameplay", parent);

        string controls =
            "KONTROL PERMAINAN\n\n" +
            "• A / D atau Panah : Bergerak\n" +
            "• Space / W / Atas : Melompat\n" +
            "• F : Ambil Key & Water Bottle\n" +
            "• E : Masuk / Kembali Portal\n" +
            "• Esc : Pause & Simpan Game\n\n" +
            "Jawab kuis dengan benar untuk mengalahkan musuh! Jika HP = 0, permainan berakhir.";

        TMP_Text ctrlTxt = CreateText(page.transform, "ControlsText", controls, new Vector2(-245f, 0f), new Vector2(450f, 350f), 19, woodDark, FontStyles.Normal, TextAlignmentOptions.Left, true);
        ctrlTxt.lineSpacing = 6f;

        CreateSpriteBox(page.transform, "KeyIcon", keySprite, Color.white, new Vector2(55f, 115f), new Vector2(72f, 72f));
        CreateText(page.transform, "KeyDesc", "Flashdisk Key (0/3)\nKumpulkan di setiap level untuk membuka akhir rahasia.", new Vector2(280f, 115f), new Vector2(350f, 80f), 18, woodDark, FontStyles.Normal, TextAlignmentOptions.Left, true);

        CreateSpriteBox(page.transform, "WaterIcon", waterBottleSprite, Color.white, new Vector2(55f, 0f), new Vector2(72f, 72f));
        CreateText(page.transform, "WaterDesc", "Water Bottle (Checkpoint)\nSimpan titik respawn aman di tengah level.", new Vector2(280f, 0f), new Vector2(350f, 80f), 18, woodDark, FontStyles.Normal, TextAlignmentOptions.Left, true);

        CreateSpriteBox(page.transform, "CoffeeIcon", coffeeSprite, Color.white, new Vector2(55f, -115f), new Vector2(72f, 72f));
        CreateText(page.transform, "CoffeeDesc", "Coffee (Heal HP)\nDidapat tiap 3x jawaban benar berurutan!", new Vector2(280f, -115f), new Vector2(350f, 80f), 18, woodDark, FontStyles.Normal, TextAlignmentOptions.Left, true);

        return page;
    }

    private GameObject CreatePageRoot(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }

    private void CreateSpriteBox(Transform parent, string name, Sprite spr, Color tint, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.sprite = spr;
        img.preserveAspect = true;
        img.color = spr != null ? tint : new Color(0.7f, 0.7f, 0.7f, 0.3f);
    }

    private TMP_Text CreateText(Transform parent, string name, string content, Vector2 pos, Vector2 size, float fontSize, Color color, FontStyles style, TextAlignmentOptions align, bool autoSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (uiFont != null)
            tmp.font = uiFont;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        if (autoSize)
        {
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 13f;
            tmp.fontSizeMax = fontSize;
        }
        return tmp;
    }

    private Button CreateSpriteActionButton(
        Transform parent,
        string name,
        string fallbackLabel,
        string resourcePath,
        Vector2 pos,
        Vector2 size,
        Color fallbackColor,
        Color borderColor,
        UnityAction onClick,
        out Image btnImage,
        out TMP_Text fallbackTmp)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        btnImage = go.GetComponent<Image>();
        Sprite sp = Resources.Load<Sprite>(resourcePath);
        if (sp != null)
        {
            btnImage.sprite = sp;
            btnImage.preserveAspect = true;
            btnImage.color = Color.white;
            fallbackTmp = null;
        }
        else
        {
            btnImage.color = fallbackColor;
            Outline o = go.AddComponent<Outline>();
            o.effectColor = borderColor;
            o.effectDistance = new Vector2(3f, -3f);
            fallbackTmp = CreateText(go.transform, "Label", fallbackLabel, Vector2.zero, size - new Vector2(16f, 8f), 22, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, false);
        }

        Button btn = go.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 0.96f, 0.88f, 1f);
        cb.pressedColor = new Color(0.84f, 0.80f, 0.74f, 1f);
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        return btn;
    }

    private void ShowPage(int index)
    {
        currentPage = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == currentPage);
        }

        if (pageBadgeText != null)
        {
            string[] titles = { "1 / 3  •  STORY", "2 / 3  •  KARAKTER & MUSUH", "3 / 3  •  GAMEPLAY & ITEM" };
            pageBadgeText.text = titles[currentPage];
        }

        if (prevButton != null)
            prevButton.gameObject.SetActive(currentPage > 0);

        bool isLast = currentPage == pages.Length - 1;
        if (nextButtonImage != null)
        {
            Sprite target = isLast ? startSprite : nextSprite;
            if (target != null)
                nextButtonImage.sprite = target;
        }
        if (nextButtonFallbackLabel != null)
            nextButtonFallbackLabel.text = isLast ? "START" : "NEXT";
    }

    public void NextPage()
    {
        AudioManager.Instance?.PlayClick();
        if (currentPage < pages.Length - 1)
            ShowPage(currentPage + 1);
        else
            StartLevel1();
    }

    public void PrevPage()
    {
        AudioManager.Instance?.PlayBack();
        if (currentPage > 0)
            ShowPage(currentPage - 1);
    }

    public void StartLevel1()
    {
        AudioManager.Instance?.PlayConfirm();
        SceneManager.LoadScene(nextSceneName);
    }
}
