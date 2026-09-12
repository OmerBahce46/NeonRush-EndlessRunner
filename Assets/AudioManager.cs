using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip collectSound;
    public AudioClip crashSound;
    public AudioClip shieldSound;
    public AudioClip magnetSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayCollectSound()
    {
        if (sfxSource != null && collectSound != null)
        {
            sfxSource.PlayOneShot(collectSound);
        }
    }

    public void PlayCrashSound()
    {
        if (sfxSource != null && crashSound != null)
        {
            sfxSource.PlayOneShot(crashSound);
        }
    }

    public void PlayShieldSound()
    {
        if (sfxSource != null && shieldSound != null)
        {
            sfxSource.PlayOneShot(shieldSound);
        }
    }

    public void PlayMagnetSound()
    {
        if (sfxSource != null && magnetSound != null)
        {
            sfxSource.PlayOneShot(magnetSound);
        }
    }
}