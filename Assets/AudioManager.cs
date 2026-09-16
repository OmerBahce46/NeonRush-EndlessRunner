using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    [Header("Audio Clips")]
    public AudioClip collectSound;
    public AudioClip crashSound;
    public AudioClip shieldSound;
    public AudioClip magnetSound;

    [Header("Shop Audio Clips")]
    public AudioClip buttonClickSound;
    public AudioClip buySuccessSound;
    public AudioClip equipSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Sahnedeki iki AudioSource bileşenini otomatik bulur
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sources.Length >= 2)
            {
                sfxSource = sources[0];
                bgmSource = sources[1];
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = volume;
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

    // Market Sesleri
    public void PlayButtonClickSound()
    {
        if (sfxSource != null && buttonClickSound != null)
        {
            sfxSource.PlayOneShot(buttonClickSound);
        }
    }

    public void PlayBuySuccessSound()
    {
        if (sfxSource != null && buySuccessSound != null)
        {
            sfxSource.PlayOneShot(buySuccessSound);
        }
    }

    public void PlayEquipSound()
    {
        if (sfxSource != null && equipSound != null)
        {
            sfxSource.PlayOneShot(equipSound);
        }
    }
}