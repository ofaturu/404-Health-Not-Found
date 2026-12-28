using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class PixelUIHelper
{
    public static readonly Color WoodDark = new Color(0.23f, 0.14f, 0.08f, 1f);
    public static readonly Color WoodMid = new Color(0.36f, 0.22f, 0.13f, 1f);
    public static readonly Color Brass = new Color(0.83f, 0.64f, 0.29f, 1f);
    public static readonly Color Parchment = new Color(0.91f, 0.85f, 0.73f, 1f);

    public static void ApplyWoodenPanel(GameObject panelObj, Color fallbackColor)
    {
        if (panelObj == null)
            return;

        Image img = panelObj.GetComponent<Image>();
        if (img == null)
            img = panelObj.AddComponent<Image>();

        Sprite panelSp = Resources.Load<Sprite>("UI/Common/wooden_parchment_panel");
        if (panelSp != null)
        {
            img.sprite = panelSp;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
        }
        else
        {
            img.color = fallbackColor;
            Outline outer = panelObj.AddComponent<Outline>();
            outer.effectColor = WoodDark;
            outer.effectDistance = new Vector2(5f, -5f);
        }
        img.raycastTarget = false;
    }

    public static TMP_Text CreateText(
        Transform parent,
        string name,
        string content,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        Color color,
        FontStyles style,
        TextAlignmentOptions align,
        TMP_FontAsset font,
        bool autoSize = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null)
            tmp.font = font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        if (autoSize)
        {
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 12f;
            tmp.fontSizeMax = fontSize;
        }
        return tmp;
    }

    public static Button CreateSpriteButton(
        Transform parent,
        string name,
        string fallbackLabel,
        string resourcePath,
        Vector2 pos,
        Vector2 size,
        Color fallbackColor,
        TMP_FontAsset font,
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
            o.effectColor = Brass;
            o.effectDistance = new Vector2(2f, -2f);
            fallbackTmp = CreateText(go.transform, "Label", fallbackLabel, Vector2.zero, size - new Vector2(16f, 8f), 22f, Color.white, FontStyles.Bold, TextAlignmentOptions.Center, font);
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
}
