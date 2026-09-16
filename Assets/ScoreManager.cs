using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Transform player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI crystalText; // Markette veya oyun ekranında bakiye göstermek için

    [Header("Skor Değerleri")]
    public int score = 0;
    private int bonusScore = 0;

    [Header("Kalıcı Cüzdan (Market Parası)")]
    public int totalCrystals = 0;

    private const string TOTAL_CRYSTALS_KEY = "TotalCrystals";
    private const string HIGH_SCORE_KEY = "HighScore";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Kayıtlı kristal miktarını cihaz hafızasından oku
        totalCrystals = PlayerPrefs.GetInt(TOTAL_CRYSTALS_KEY, 0);
        UpdateCrystalUI();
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

    // Skor puanı ekleme (anlık tur için)
    public void AddScore(int amount)
    {
        bonusScore += amount;
    }

    // Kalıcı kristal ekleme ve kaydetme
    public void AddCrystal(int amount = 1)
    {
        totalCrystals += amount;
        PlayerPrefs.SetInt(TOTAL_CRYSTALS_KEY, totalCrystals);
        PlayerPrefs.Save();
        UpdateCrystalUI();
    }

    // Markette harcama kontrolü
    public bool SpendCrystals(int cost)
    {
        if (totalCrystals >= cost)
        {
            totalCrystals -= cost;
            PlayerPrefs.SetInt(TOTAL_CRYSTALS_KEY, totalCrystals);
            PlayerPrefs.Save();
            UpdateCrystalUI();
            return true;
        }
        return false;
    }

    // En yüksek skor yönetimi
    public void SaveHighScore()
    {
        int currentBest = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        if (score > currentBest)
        {
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, score);
            PlayerPrefs.Save();
        }
    }

    public int GetHighScore()
    {
        return PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    private void UpdateCrystalUI()
    {
        if (crystalText != null)
        {
            crystalText.text = totalCrystals.ToString();
        }
    }
}