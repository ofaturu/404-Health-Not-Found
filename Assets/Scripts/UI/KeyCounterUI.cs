using TMPro;
using UnityEngine;

public class KeyCounterUI : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private TMP_Text keyCountText;

    [Header("Key Settings")]
    [SerializeField] private int targetKeys = 3;
    [SerializeField] private bool positionAboveCoffee = true;
    [SerializeField] private Vector2 aboveCoffeePosition = new Vector2(225f, 232f);

    private int lastDisplayedCount = -1;

    private void Start()
    {
        if (positionAboveCoffee)
        {
            RectTransform rt = GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.zero;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = aboveCoffeePosition;
            }
        }

        UpdateKeyDisplay();
    }

    private void Update()
    {
        UpdateKeyDisplay();
    }

    private void UpdateKeyDisplay()
    {
        if (keyCountText == null)
            return;

        if (KeyManager.Instance == null)
        {
            keyCountText.text = "KEY 0 / " + targetKeys;
            return;
        }

        int currentKeys = KeyManager.Instance.TotalKeys;
        currentKeys = Mathf.Clamp(currentKeys, 0, targetKeys);

        if (currentKeys == lastDisplayedCount)
            return;

        lastDisplayedCount = currentKeys;

        keyCountText.text = "KEY " + currentKeys + " / " + targetKeys;
    }
}