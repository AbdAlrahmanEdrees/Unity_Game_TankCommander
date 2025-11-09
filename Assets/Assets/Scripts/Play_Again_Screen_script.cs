using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button retryButton;

    void Start()
    {
        gameOverUI.SetActive(false);
        easyButton.onClick.AddListener(() => StartGame("Easy"));
        mediumButton.onClick.AddListener(() => StartGame("Medium"));
        hardButton.onClick.AddListener(() => StartGame("Hard"));
        retryButton.onClick.AddListener(RetryGame);
    }

    public void ShowGameOverScreen()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
    }

    void StartGame(string difficulty)
    {
        Time.timeScale = 1f;
        Debug.Log("Starting game with difficulty: " + difficulty);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}