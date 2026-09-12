using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Transform player;
    public TextMeshProUGUI scoreText;

    public int score = 0;
    private int bonusScore = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Update()
    {
        if (player != null)
        {
            // Mesafe skoru + toplanan kristal bonusları
            score = Mathf.Max(0, (int)player.position.z) + bonusScore;

            if (scoreText != null)
            {
                scoreText.text = score.ToString();
            }
        }
    }

    // Rotator.cs'in aradığı fonksiyon:
    public void AddScore(int amount)
    {
        bonusScore += amount;
    }
}