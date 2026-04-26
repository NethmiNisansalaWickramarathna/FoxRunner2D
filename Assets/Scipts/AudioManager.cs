using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; // Mehema dammahama ona thanaka idan meka call karanna puluwan

    [Header("Background Music")]
    public AudioSource bgmSource;
    public AudioClip backgroundMusic;

    [Header("Sound Effects (SFX)")]
    public AudioSource sfxSource;
    public AudioClip coinSound;
    public AudioClip hitSound;
    public AudioClip starSound;

    void Awake()
    {
        // Singleton pattern (Game eka puratama inne eka AudioManager kenek)
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Game eka patan gannakota Music eka play karanawa
        if (backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // Sound ekak play karanna script eken call karana function ekak
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}