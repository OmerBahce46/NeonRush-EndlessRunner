using UnityEngine;

public class MagnetPowerUp : MonoBehaviour
{
    [Header("Dönme Hızı")]
    public float rotateSpeed = 90f;

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.ActivateMagnet();

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayMagnetSound();
                }

                Destroy(gameObject);
            }
        }
    }
}