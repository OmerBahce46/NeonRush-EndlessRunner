using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Dönüş Hızı")]
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    [Header("Toplama Ayarları")]
    public int scoreBonus = 10;
    public GameObject collectEffect;

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Bonus skoru ekle
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(scoreBonus);
            }

            // Kristal toplama sesini çal
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCollectSound();
            }

            // Parçacık efektini oluştur
            if (collectEffect != null)
            {
                Instantiate(collectEffect, transform.position, Quaternion.identity);
            }

            // Kristali yok et
            Destroy(gameObject);
        }
    }
}