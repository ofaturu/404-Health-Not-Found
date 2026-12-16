using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    [Header("Main Menu Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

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