using UnityEngine;

public class Crystal : MonoBehaviour
{
    [Header("Dönme Ayarı")]
    public float rotateSpeed = 90f;

    [Header("Mıknatıs Ayarı")]
    public float pullSpeed = 25f;
    private Transform targetPlayer;
    private bool isBeingPulled = false;

    [Header("Görsel Efekt")]
    public GameObject collectEffectPrefab;

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);

        if (isBeingPulled && targetPlayer != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPlayer.position,
                pullSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPlayer.position) < 1.2f)
            {
                Collect();
            }
        }
    }

    public void StartPull(Transform playerTransform)
    {
        targetPlayer = playerTransform;
        isBeingPulled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    void Collect()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(1);     // Anlık mesafe/bonus skoru
            ScoreManager.Instance.AddCrystal(1);   // Kalıcı market parası (PlayerPrefs)
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCollectSound();
        }

        // Efekt patlatma
        if (collectEffectPrefab != null)
        {
            Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}