using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AboutMenuController : MonoBehaviour
{
    // ==========================================
    // CONTENT SECTIONS (EDITABLE VIA INSPECTOR)
    // ==========================================

    [Header("1. Header")]
    [SerializeField] private string gameTitle = "404 – HEALTH NOT FOUND";
    [SerializeField] private string gameSubtitle = "2D Pixel Art Platformer";

    [Header("2. About The Game")]
    [TextArea(3, 6)]
    [SerializeField] private string aboutTheGame =
        "Game platformer pixel art tentang Milo, mahasiswa yang terlalu larut dalam tugas dan tuntutan akademik hingga mengabaikan kesehatan fisik serta mentalnya. Pemain menghadapi rintangan, musuh, dan kuis yang mencerminkan pentingnya keseimbangan hidup.";

    [Header("3. Story")]
    [TextArea(3, 6)]
    [SerializeField] private string story =
        "Ketika kondisi kesehatannya mencapai titik kritis akibat deadline dan burnout, Milo terjebak di dunia simulasi digital. Untuk kembali ke dunia nyata, ia harus mengumpulkan 3 kunci kesadaran (Flashdisk), menjaga energi, dan menaklukkan manifestasi kelelahan akademiknya.";

    [Header("4. Developer / Creator")]
    [SerializeField] private string developer = "Fatchur & Team";

    [Header("5. Made With")]
    [TextArea(2, 5)]
    [SerializeField] private string madeWith =
        "Engine: Unity 2022.3 LTS (C#)\nArt: 2D Pixel Art Assets\nAudio: Procedural 8-bit & Chiptune WAV Synthesis";

    [Header("6. Version & Credits")]
    [SerializeField] private string version = "Version 1.0.0";

    [TextArea(3, 6)]
    [SerializeField] private string credits =
        "- Dosen Pembimbing & Rekan Tim\n- Komunitas Indie Game Developer\n- Pixel Art & Font Asset Creators (Dungeon, Winter, Thaleah)";


    // ==========================================
    // UI REFERENCES
    // ==========================================

    [Header("UI Text References")]
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text aboutText;
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private TMP_Text developerText;
    [SerializeField] private TMP_Text madeWithText;
    [SerializeField] private TMP_Text versionAndCreditsText;

    [Header("Navigation References")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button backButton;
    [SerializeField] private ScrollRect scrollRect;


    // ==========================================
    // INITIALIZATION & LIFECYCLE
    // ==========================================

    private void Awake()
    {
        AutoWireReferences();
        SetupLayout();
        ApplyContentToUI();
    }

    private void OnEnable()
    {
        ApplyContentToUI();

        // Reset scroll position to top when panel is opened
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    public void SetupLayout()
    {
        if (scrollRect == null) scrollRect = GetComponentInChildren<ScrollRect>(true);
        if (scrollRect != null && scrollRect.content != null)
        {
            RectTransform contentRt = scrollRect.content;

            // Vertical Layout Group ensures items are stacked neatly with generous margins
            VerticalLayoutGroup vlg = contentRt.GetComponent<VerticalLayoutGroup>();
            if (vlg == null) vlg = contentRt.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 22, 8, 16);
            vlg.spacing = 12;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Content Size Fitter enables dynamic scroll height based on content
            ContentSizeFitter csf = contentRt.GetComponent<ContentSizeFitter>();
            if (csf == null) csf = contentRt.gameObject.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    public void ApplyContentToUI()
    {
        Color darkBrown = new Color(0.22f, 0.14f, 0.06f, 1f); // #38240F - dark parchment ink

        if (headerText != null)
        {
            headerText.text = $"<b>{gameTitle}</b>\n<size=78%>{gameSubtitle}</size>";
            headerText.color = darkBrown;
            headerText.fontSize = 20;
            headerText.alignment = TextAlignmentOptions.Center;
        }

        if (aboutText != null)
        {
            aboutText.text = $"<size=110%><b>ABOUT THE GAME</b></size>\n{aboutTheGame}";
            aboutText.color = darkBrown;
            aboutText.fontSize = 15;
            aboutText.alignment = TextAlignmentOptions.Left;
        }

        if (storyText != null)
        {
            storyText.text = $"<size=110%><b>STORY</b></size>\n{story}";
            storyText.color = darkBrown;
            storyText.fontSize = 15;
            storyText.alignment = TextAlignmentOptions.Left;
        }

        if (developerText != null)
        {
            developerText.text = $"<size=110%><b>DEVELOPER / CREATOR</b></size>\n{developer}";
            developerText.color = darkBrown;
            developerText.fontSize = 15;
            developerText.alignment = TextAlignmentOptions.Left;
        }

        if (madeWithText != null)
        {
            madeWithText.text = $"<size=110%><b>MADE WITH</b></size>\n{madeWith}";
            madeWithText.color = darkBrown;
            madeWithText.fontSize = 15;
            madeWithText.alignment = TextAlignmentOptions.Left;
        }

        if (versionAndCreditsText != null)
        {
            versionAndCreditsText.text = $"<size=110%><b>VERSION</b></size>\n{version}\n\n<size=110%><b>CREDITS & SPECIAL THANKS</b></size>\n{credits}";
            versionAndCreditsText.color = darkBrown;
            versionAndCreditsText.fontSize = 15;
            versionAndCreditsText.alignment = TextAlignmentOptions.Left;
        }
    }

    private void AutoWireReferences()
    {
        if (scrollRect == null) scrollRect = GetComponentInChildren<ScrollRect>(true);

        if (closeButton == null)
        {
            Transform tClose = transform.Find("CloseButton");
            if (tClose != null) closeButton = tClose.GetComponent<Button>();
        }
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(ClosePanel);
        }

        if (backButton == null)
        {
            Transform tBack = transform.Find("BackButton");
            if (tBack != null) backButton = tBack.GetComponent<Button>();
        }
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(ClosePanel);
        }

        // Auto find texts inside ScrollView Content if not set
        if (scrollRect != null && scrollRect.content != null)
        {
            Transform content = scrollRect.content;
            if (headerText == null) headerText = FindTMP(content, "HeaderText");
            if (aboutText == null) aboutText = FindTMP(content, "AboutText");
            if (storyText == null) storyText = FindTMP(content, "StoryText");
            if (developerText == null) developerText = FindTMP(content, "DeveloperText");
            if (madeWithText == null) madeWithText = FindTMP(content, "MadeWithText");
            if (versionAndCreditsText == null) versionAndCreditsText = FindTMP(content, "VersionAndCreditsText");
        }
    }

    private TMP_Text FindTMP(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    public void ClosePanel()
    {
        AudioManager.Instance?.PlayBack();
        MainMenuController mainCtrl = GetComponentInParent<MainMenuController>();
        if (mainCtrl == null) mainCtrl = FindObjectOfType<MainMenuController>();

        if (mainCtrl != null)
        {
            mainCtrl.BackToMainMenu();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
