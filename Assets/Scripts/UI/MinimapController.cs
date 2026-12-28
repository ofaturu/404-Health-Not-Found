using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    private static MinimapController instance;

    [Header("Minimap Settings")]
    [SerializeField] private float orthographicSize = 10.5f;
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private Vector2 widgetSize = new Vector2(296f, 192f);
    [SerializeField] private Vector2 widgetMargin = new Vector2(-24f, -24f);

    private Camera minimapCamera;
    private RenderTexture minimapTexture;
    private GameObject minimapRoot;
    private RectTransform viewRect;
    private RectTransform keyMarker;
    private RectTransform portalMarker;
    private Transform keyTarget;
    private Transform portalTarget;
    private TMP_Text headerLabel;
    private Transform playerTransform;
    private PlayerHealth playerHealth;
    private TMP_FontAsset uiFont;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
            return;

        GameObject go = new GameObject("MinimapController");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<MinimapController>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        BindCurrentScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BindCurrentScene(scene.name);
    }

    private void BindCurrentScene(string sceneName)
    {
        bool isGameplay =
            sceneName.StartsWith("level", StringComparison.OrdinalIgnoreCase) ||
            sceneName.Equals("HiddenRoom", StringComparison.OrdinalIgnoreCase);

        if (!isGameplay)
        {
            if (minimapRoot != null)
                minimapRoot.SetActive(false);
            if (minimapCamera != null)
                minimapCamera.enabled = false;
            playerTransform = null;
            playerHealth = null;
            return;
        }

        TMP_Text anyTmp = FindFirstObjectByType<TMP_Text>();
        if (anyTmp != null)
            uiFont = anyTmp.font;

        EnsureMinimapObjects();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerTransform = playerObj != null ? playerObj.transform : null;
        playerHealth = FindFirstObjectByType<PlayerHealth>();

        KeyCollectible keyObj = FindFirstObjectByType<KeyCollectible>();
        keyTarget = keyObj != null ? keyObj.transform : null;

        PortalInteraction[] portals = FindObjectsByType<PortalInteraction>(FindObjectsSortMode.None);
        portalTarget = null;
        float bestX = float.MinValue;
        for (int i = 0; i < portals.Length; i++)
        {
            if (portals[i] != null && portals[i].transform.position.x > bestX)
            {
                bestX = portals[i].transform.position.x;
                portalTarget = portals[i].transform;
            }
        }

        if (headerLabel != null)
            headerLabel.text = GetLevelHeader(sceneName);

        if (playerTransform != null && minimapCamera != null)
        {
            minimapCamera.transform.position = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y + 1.2f,
                -10f
            );
        }

        if (minimapCamera != null)
            minimapCamera.enabled = true;
        if (minimapRoot != null)
            minimapRoot.SetActive(true);
    }

    private void LateUpdate()
    {
        if (minimapRoot == null || minimapCamera == null)
            return;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                playerTransform = playerObj.transform;
        }

        if (playerTransform == null)
        {
            if (minimapRoot.activeSelf)
                minimapRoot.SetActive(false);
            return;
        }

        bool hideForModal =
            Time.timeScale == 0f ||
            (QuizManager.Instance != null && QuizManager.Instance.IsQuizActive()) ||
            (playerHealth != null && playerHealth.IsDead);

        if (minimapRoot.activeSelf == hideForModal)
            minimapRoot.SetActive(!hideForModal);

        if (hideForModal)
            return;

        Vector3 targetPos = new Vector3(
            playerTransform.position.x,
            playerTransform.position.y + 1.2f,
            -10f
        );

        minimapCamera.transform.position = Vector3.Lerp(
            minimapCamera.transform.position,
            targetPos,
            followSpeed * Time.deltaTime
        );

        UpdateWorldMarker(keyMarker, keyTarget);
        UpdateWorldMarker(portalMarker, portalTarget);
    }

    private void UpdateWorldMarker(RectTransform marker, Transform target)
    {
        if (marker == null)
            return;

        if (target == null || !target.gameObject.activeInHierarchy || viewRect == null || minimapCamera == null)
        {
            if (marker.gameObject.activeSelf)
                marker.gameObject.SetActive(false);
            return;
        }

        if (!marker.gameObject.activeSelf)
            marker.gameObject.SetActive(true);

        Vector3 vp = minimapCamera.WorldToViewportPoint(target.position);
        float halfW = viewRect.rect.width * 0.5f - 8f;
        float halfH = viewRect.rect.height * 0.5f - 8f;

        float x = Mathf.Clamp((vp.x - 0.5f) * viewRect.rect.width, -halfW, halfW);
        float y = Mathf.Clamp((vp.y - 0.5f) * viewRect.rect.height, -halfH, halfH);
        marker.anchoredPosition = new Vector2(x, y);
    }

    private void EnsureMinimapObjects()
    {
        if (minimapTexture == null)
        {
            minimapTexture = new RenderTexture(320, 180, 16);
            minimapTexture.filterMode = FilterMode.Point;
            minimapTexture.Create();
        }

        if (minimapCamera == null)
        {
            GameObject camObj = new GameObject("MinimapCamera");
            camObj.transform.SetParent(transform, false);
            minimapCamera = camObj.AddComponent<Camera>();
            minimapCamera.orthographic = true;
            minimapCamera.orthographicSize = orthographicSize;
            minimapCamera.clearFlags = CameraClearFlags.SolidColor;
            minimapCamera.backgroundColor = new Color(0.08f, 0.11f, 0.20f, 1f);
            minimapCamera.cullingMask = ~(1 << LayerMask.NameToLayer("UI"));
            minimapCamera.depth = -10f;
            minimapCamera.targetTexture = minimapTexture;
        }

        if (minimapRoot != null)
            return;

        Color woodDark = new Color(0.23f, 0.14f, 0.08f, 0.96f);
        Color woodHeader = new Color(0.32f, 0.19f, 0.10f, 0.98f);
        Color brass = new Color(0.83f, 0.64f, 0.29f, 1f);

        GameObject canvasObj = new GameObject("MinimapCanvas");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 45;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Top-Right Container
        minimapRoot = new GameObject("MinimapFrame", typeof(RectTransform), typeof(Image));
        minimapRoot.transform.SetParent(canvasObj.transform, false);

        RectTransform rootRt = minimapRoot.GetComponent<RectTransform>();
        rootRt.anchorMin = new Vector2(1f, 1f);
        rootRt.anchorMax = new Vector2(1f, 1f);
        rootRt.pivot = new Vector2(1f, 1f);
        rootRt.anchoredPosition = widgetMargin;
        rootRt.sizeDelta = widgetSize;

        Image frameImg = minimapRoot.GetComponent<Image>();
        frameImg.color = woodDark;
        frameImg.raycastTarget = false;

        Outline outer = minimapRoot.AddComponent<Outline>();
        outer.effectColor = brass;
        outer.effectDistance = new Vector2(3f, -3f);

        // Header Bar
        GameObject headerObj = new GameObject("MinimapHeader", typeof(RectTransform), typeof(Image));
        headerObj.transform.SetParent(minimapRoot.transform, false);
        RectTransform hdrRt = headerObj.GetComponent<RectTransform>();
        hdrRt.anchorMin = new Vector2(0f, 1f);
        hdrRt.anchorMax = new Vector2(1f, 1f);
        hdrRt.pivot = new Vector2(0.5f, 1f);
        hdrRt.anchoredPosition = new Vector2(0f, -4f);
        hdrRt.sizeDelta = new Vector2(-8f, 28f);
        Image hdrImg = headerObj.GetComponent<Image>();
        hdrImg.color = woodHeader;
        hdrImg.raycastTarget = false;

        GameObject lblObj = new GameObject("HeaderLabel", typeof(RectTransform));
        lblObj.transform.SetParent(headerObj.transform, false);
        RectTransform lblRt = lblObj.GetComponent<RectTransform>();
        lblRt.anchorMin = Vector2.zero;
        lblRt.anchorMax = Vector2.one;
        lblRt.offsetMin = new Vector2(6f, 0f);
        lblRt.offsetMax = new Vector2(-6f, 0f);

        TextMeshProUGUI tmp = lblObj.AddComponent<TextMeshProUGUI>();
        if (uiFont != null)
            tmp.font = uiFont;
        tmp.fontSize = 14f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(0.98f, 0.92f, 0.75f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 10f;
        tmp.fontSizeMax = 14f;
        tmp.raycastTarget = false;
        headerLabel = tmp;

        // Live Minimap View (RawImage)
        GameObject viewObj = new GameObject("MinimapView", typeof(RectTransform), typeof(RawImage));
        viewObj.transform.SetParent(minimapRoot.transform, false);
        RectTransform viewRt = viewObj.GetComponent<RectTransform>();
        viewRt.anchorMin = Vector2.zero;
        viewRt.anchorMax = Vector2.one;
        viewRt.offsetMin = new Vector2(6f, 6f);
        viewRt.offsetMax = new Vector2(-6f, -34f);

        RawImage raw = viewObj.GetComponent<RawImage>();
        raw.texture = minimapTexture;
        raw.raycastTarget = false;
        viewRect = viewRt;

        keyMarker = CreateMapMarker(viewObj.transform, "KeyMarker", new Color(1f, 0.85f, 0.2f, 1f), 9f);
        portalMarker = CreateMapMarker(viewObj.transform, "PortalMarker", new Color(0.35f, 1f, 0.45f, 1f), 10f);

        // Center Player Marker Dot
        GameObject dotObj = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));
        dotObj.transform.SetParent(viewObj.transform, false);
        RectTransform dotRt = dotObj.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(0.5f, 0.5f);
        dotRt.anchorMax = new Vector2(0.5f, 0.5f);
        dotRt.anchoredPosition = new Vector2(0f, -8f);
        dotRt.sizeDelta = new Vector2(10f, 10f);

        Image dotImg = dotObj.GetComponent<Image>();
        dotImg.color = new Color(0.25f, 0.95f, 1f, 1f);
        dotImg.raycastTarget = false;

        Outline dotOut = dotObj.AddComponent<Outline>();
        dotOut.effectColor = Color.black;
        dotOut.effectDistance = new Vector2(1.5f, -1.5f);
    }

    private RectTransform CreateMapMarker(Transform parent, string name, Color color, float size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);

        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;

        Outline o = go.AddComponent<Outline>();
        o.effectColor = Color.black;
        o.effectDistance = new Vector2(1.2f, -1.2f);
        return rt;
    }

    private string GetLevelHeader(string sceneName)
    {
        string lower = sceneName.ToLowerInvariant();
        if (lower == "level1") return "LVL 1 • KESEHATAN TUBUH";
        if (lower == "level2") return "LVL 2 • KESEHATAN MENTAL";
        if (lower == "level3") return "LVL 3 • LINGKUNGAN & P3K";
        if (lower == "hiddenroom") return "BONUS • HIDDEN ROOM";
        return sceneName.ToUpperInvariant();
    }

    private void OnDestroy()
    {
        if (minimapTexture != null)
        {
            minimapTexture.Release();
            Destroy(minimapTexture);
            minimapTexture = null;
        }
    }
}
