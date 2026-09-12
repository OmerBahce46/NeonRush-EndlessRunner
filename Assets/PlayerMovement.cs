using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [Header("İleri Hız Ayarları")]
    public float initialSpeed = 12f;
    public float currentSpeed;
    public float accelerationRate = 0.4f;
    public float maxSpeed = 35f;

    [Header("Dinamik Sağa-Sola Manevra")]
    public float minStrafeSpeed = 10f;
    public float maxStrafeSpeed = 18f;
    private float activeStrafeSpeed;

    [Header("Yol Kenarı ve Düşme Sınırları")]
    public float maxSideLimit = 2.8f;
    public float fallThreshold = -2f;

    [Header("Kalkan / Can Ayarları")]
    public GameObject shieldVisual;
    public GameObject shieldBreakEffectPrefab; // Kırılma efekti prefabı
    public int shieldCount = 0;

    [Header("Mıknatıs Ayarları")]
    public GameObject magnetVisual;
    public bool isMagnetActive = false;
    public float magnetDuration = 7f;
    public float magnetRadius = 15f;
    private float magnetTimer = 0f;

    private float horizontalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = initialSpeed;
        activeStrafeSpeed = minStrafeSpeed;

        if (shieldVisual != null) shieldVisual.SetActive(false);
        if (magnetVisual != null) magnetVisual.SetActive(false);
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // İleri ivmelenme
        if (currentSpeed < maxSpeed)
        {
            currentSpeed += accelerationRate * Time.deltaTime;
        }

        float speedRatio = Mathf.InverseLerp(initialSpeed, maxSpeed, currentSpeed);
        activeStrafeSpeed = Mathf.Lerp(minStrafeSpeed, maxStrafeSpeed, speedRatio);

        // Yoldan düşme kontrolü
        if (transform.position.y < fallThreshold)
        {
            RestartGame();
        }

        // Mıknatıs sayacı
        if (isMagnetActive)
        {
            magnetTimer -= Time.deltaTime;
            PullNearbyCrystals();

            if (magnetTimer <= 0f)
            {
                isMagnetActive = false;
                if (magnetVisual != null) magnetVisual.SetActive(false);
            }
        }
    }

    void FixedUpdate()
    {
        // Dönme ve yatay fizik hızını sıfırla (Çekme bug'ını önler)
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        // Hedef pozisyonu hesapla ve uygula
        float newX = rb.position.x + (horizontalInput * activeStrafeSpeed * Time.fixedDeltaTime);
        float newZ = rb.position.z + (currentSpeed * Time.fixedDeltaTime);

        Vector3 targetPos = new Vector3(newX, rb.position.y, newZ);
        rb.MovePosition(targetPos);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (shieldCount > 0)
            {
                shieldCount--;

                // 1. Kalkan kırılma efektini oyuncunun konumunda oluştur
                if (shieldBreakEffectPrefab != null)
                {
                    Instantiate(shieldBreakEffectPrefab, transform.position, Quaternion.identity);
                }

                // 2. Çarpışma sesini çal
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCrashSound();
                }

                // 3. Engeli yok et ve kamerayı salla
                Destroy(collision.gameObject);

                if (CameraShake.Instance != null)
                {
                    CameraShake.Instance.Shake(0.18f, 0.25f);
                }

                // Kalkan hakkı bittiyse cam küreyi kapat
                if (shieldCount <= 0 && shieldVisual != null)
                {
                    shieldVisual.SetActive(false);
                }
            }
            else
            {
                RestartGame();
            }
        }
    }

    public void ActivateShield()
    {
        shieldCount++;
        if (shieldVisual != null && !shieldVisual.activeSelf)
        {
            shieldVisual.SetActive(true);
        }
    }

    public void ActivateMagnet()
    {
        isMagnetActive = true;
        magnetTimer = magnetDuration;

        if (magnetVisual != null) magnetVisual.SetActive(true);
    }

    void PullNearbyCrystals()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, magnetRadius);
        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag("Crystal"))
            {
                Crystal crystal = col.GetComponent<Crystal>();
                if (crystal != null)
                {
                    crystal.StartPull(transform);
                }
            }
        }
    }

    void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}