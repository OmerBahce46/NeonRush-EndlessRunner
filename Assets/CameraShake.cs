using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private Vector3 initialPosition;
    private Camera cam;

    [Header("Dinamik FOV (Hız Hissi)")]
    public float baseFOV = 60f;
    public float maxFOV = 75f;
    public float fovLerpSpeed = 2f;

    private PlayerMovement player;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.fieldOfView = baseFOV;
        }

        // Sahnedeki oyuncuyu bul
        player = FindAnyObjectByType<PlayerMovement>();
    }

    void LateUpdate()
    {
        // Fizik ve hareket bittikten sonra kamera FOV değeri güncellenir
        if (cam != null && player != null)
        {
            float speedRatio = Mathf.InverseLerp(player.initialSpeed, player.maxSpeed, player.currentSpeed);
            float targetFOV = Mathf.Lerp(baseFOV, maxFOV, speedRatio);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * fovLerpSpeed);
        }
    }

    public void Shake(float duration = 0.25f, float magnitude = 0.3f)
    {
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        initialPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(initialPosition.x + x, initialPosition.y + y, initialPosition.z);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = initialPosition;
    }
}