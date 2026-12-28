using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string firstLevelSceneName = "level1";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // Memulai ulang game dari Level 1 (reset total HP, Coffee, dan Key)
    public void RestartFromBeginning()
    {
        AudioManager.Instance?.PlayClick();
        Time.timeScale = 1f;
        GameProgress.ResetPlayerState();

        if (KeyManager.Instance != null)
            KeyManager.Instance.ResetAllKeys();

        SceneManager.LoadScene(firstLevelSceneName);
    }

    // Memulai ulang level yang sedang dimainkan
    public void RetryLevel()
    {
        AudioManager.Instance?.PlayClick();
        Time.timeScale = 1f;
        GameProgress.ResetHealthOnly();

        string currentScene =
            SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(currentScene);
    }

    // Kembali ke menu utama
    public void GoToMainMenu()
    {
        AudioManager.Instance?.PlayBack();
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}