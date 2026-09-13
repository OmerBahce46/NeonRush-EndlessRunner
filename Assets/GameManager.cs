using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Referansları")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverScoreText; 
    public GameObject newHighScoreText;
    public GameObject pausePanel;

    [HideInInspector]
    public bool isGameOver = false;
    [HideInInspector]
    public bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (newHighScoreText != null) newHighScoreText.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (!isGameOver)
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCrashSound();
        }

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.25f, 0.35f);
        }

        Time.timeScale = 0f;

        int currentScore = ScoreManager.Instance != null ? (int)ScoreManager.Instance.score : 0;
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        bool isNewRecord = false;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            isNewRecord = true;
        }

        if (gameOverScoreText != null)
        {
            gameOverScoreText.text = $"Score: {currentScore} | Best: {highScore}";
        }

        if (newHighScoreText != null)
        {
            newHighScoreText.SetActive(isNewRecord);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkıldı.");

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}