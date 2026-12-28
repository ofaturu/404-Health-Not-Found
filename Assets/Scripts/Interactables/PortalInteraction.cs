using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PortalInteraction : MonoBehaviour
{
    [Header("Portal Settings")]
    [SerializeField] private string nextSceneName = "Level3";
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Visual & Prompt")]
    [SerializeField] private string customPromptText = "";
    [SerializeField] private bool applyPortalTint = false;
    [SerializeField] private Color portalTint = Color.white;

    [Header("UI Settings")]
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private TMP_Text promptText;

    private bool playerInRange;

    private void Start()
    {
        if (applyPortalTint)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                sr.color = portalTint;
        }

        if (interactionUI != null)
        {
            interactionUI.SetActive(false);
        }

        if (promptText != null)
        {
            promptText.text = string.IsNullOrWhiteSpace(customPromptText)
                ? "Tekan E untuk masuk portal"
                : customPromptText;
        }
    }

    private void Update()
    {
        if (!playerInRange)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            AudioManager.Instance?.PlayPortalEnter();
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (interactionUI != null)
        {
            interactionUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        if (interactionUI != null)
        {
            interactionUI.SetActive(false);
        }
    }
}