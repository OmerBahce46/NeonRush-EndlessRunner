using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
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
                player.ActivateShield();

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayShieldSound();
                }

                Destroy(gameObject);
            }
        }
    }
}