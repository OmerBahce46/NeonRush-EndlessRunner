using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SkinItem
{
    public string skinName;
    public Material skinMaterial;
    public int price;
    public bool isUnlocked;
}

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Skin Listesi")]
    public SkinItem[] skins;

    [Header("UI Elemanları (Market Ekranı İçin)")]
    public TextMeshProUGUI skinNameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;
    public Button equipButton;
    public TextMeshProUGUI totalCrystalsText;
    public Image skinPreviewImage;

    private int currentSkinIndex = 0;
    private const string SELECTED_SKIN_KEY = "SelectedSkinIndex";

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

        LoadSkinData();
    }

    void Start()
    {
        ApplySkinToPlayer();
        UpdateUI();
    }

    void LoadSkinData()
    {
        if (skins != null && skins.Length > 0)
        {
            skins[0].isUnlocked = true;
        }

        for (int i = 1; i < skins.Length; i++)
        {
            skins[i].isUnlocked = PlayerPrefs.GetInt("SkinUnlocked_" + i, 0) == 1;
        }

        currentSkinIndex = PlayerPrefs.GetInt(SELECTED_SKIN_KEY, 0);
    }

    public void NextSkin()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClickSound();

        currentSkinIndex = (currentSkinIndex + 1) % skins.Length;
        UpdateUI();
    }

    public void PreviousSkin()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClickSound();

        currentSkinIndex--;
        if (currentSkinIndex < 0) currentSkinIndex = skins.Length - 1;
        UpdateUI();
    }

    public void BuySkin()
    {
        SkinItem skin = skins[currentSkinIndex];

        if (ScoreManager.Instance != null && ScoreManager.Instance.SpendCrystals(skin.price))
        {
            skin.isUnlocked = true;
            PlayerPrefs.SetInt("SkinUnlocked_" + currentSkinIndex, 1);
            PlayerPrefs.Save();

            if (AudioManager.Instance != null) AudioManager.Instance.PlayBuySuccessSound();

            EquipSkin();
            UpdateUI();
        }
        else
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCrashSound(); // Uyarı/yetersiz efekti olarak
            Debug.Log("Yetersiz kristal!");
        }
    }

    public void EquipSkin()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEquipSound();

        PlayerPrefs.SetInt(SELECTED_SKIN_KEY, currentSkinIndex);
        PlayerPrefs.Save();

        ApplySkinToPlayer();
        UpdateUI();
    }

    public void ApplySkinToPlayer()
    {
        int selectedIndex = PlayerPrefs.GetInt(SELECTED_SKIN_KEY, 0);
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null && skins != null && skins.Length > selectedIndex)
        {
            MeshRenderer renderer = player.GetComponent<MeshRenderer>();
            if (renderer != null && skins[selectedIndex].skinMaterial != null)
            {
                renderer.material = skins[selectedIndex].skinMaterial;
            }
        }
    }

    void UpdateUI()
    {
        if (skins == null || skins.Length == 0) return;

        SkinItem skin = skins[currentSkinIndex];
        int equippedIndex = PlayerPrefs.GetInt(SELECTED_SKIN_KEY, 0);

        if (skinNameText != null) skinNameText.text = skin.skinName;
        if (totalCrystalsText != null && ScoreManager.Instance != null)
        {
            totalCrystalsText.text = ScoreManager.Instance.totalCrystals.ToString();
        }

        if (skinPreviewImage != null && skin.skinMaterial != null)
        {
            skinPreviewImage.color = skin.skinMaterial.color;
        }

        if (skin.isUnlocked)
        {
            if (buyButton != null) buyButton.gameObject.SetActive(false);
            if (equipButton != null)
            {
                equipButton.gameObject.SetActive(true);
                equipButton.interactable = (currentSkinIndex != equippedIndex);
            }
            if (priceText != null) priceText.text = (currentSkinIndex == equippedIndex) ? "KUSANILDI" : "SAHIPSIN";
        }
        else
        {
            if (buyButton != null) buyButton.gameObject.SetActive(true);
            if (equipButton != null) equipButton.gameObject.SetActive(false);
            if (priceText != null) priceText.text = skin.price.ToString() + " Kristal";
        }
    }
}