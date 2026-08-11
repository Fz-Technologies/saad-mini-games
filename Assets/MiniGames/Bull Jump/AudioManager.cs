using UnityEngine;

namespace BullJump
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("Background Music")]
    public AudioClip backgroundMusic;
    
    [Header("Animal Sounds")]
    public AudioClip bullRunningSound;
    public AudioClip eagleFlyingSound;
    
    [Header("Player Sounds")]
    public AudioClip jumpSound;
    public AudioClip landingSound;
    public AudioClip hitSound;
    
    [Header("Game Sounds")]
    public AudioClip heartLostSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip cameraShakeSound;
    
    [Header("UI Sounds")]
    public AudioClip buttonClickSound;
    
    [Header("Audio Sources")]
    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource animalSource;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Don't use DontDestroyOnLoad so this AudioManager is destroyed when scene changes
            SetupAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void SetupAudioSources()
    {
        // Music source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false; // Changed to false to control manually
        musicSource.volume = 0.5f;
        musicSource.ignoreListenerPause = true; // Ignore pause
        
        // SFX source
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = 0.7f;
        sfxSource.ignoreListenerPause = true; // Ignore pause
        
        // Animal source (for looping animal sounds)
        animalSource = gameObject.AddComponent<AudioSource>();
        animalSource.playOnAwake = false;
        animalSource.volume = 0.6f;
        animalSource.ignoreListenerPause = true; // Ignore pause
    }
    
    void Start()
    {
        PlayBackgroundMusic();
    }
    
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }
    
    public void StopBackgroundMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
    
    // Animal Sounds
    public void PlayBullRunning()
    {
        if (bullRunningSound != null && animalSource != null)
        {
            animalSource.clip = bullRunningSound;
            animalSource.loop = true;
            animalSource.Play();
        }
    }
    
    public void PlayEagleFlying()
    {
        if (eagleFlyingSound != null && animalSource != null)
        {
            animalSource.clip = eagleFlyingSound;
            animalSource.loop = false;
            animalSource.Play();
        }
    }
    
    public void StopAnimalSound()
    {
        if (animalSource != null)
        {
            animalSource.Stop();
        }
    }
    
    // Player Sounds
    public void PlayJump()
    {
        PlaySFX(jumpSound);
    }
    
    public void PlayLanding()
    {
        PlaySFX(landingSound);
    }
    
    public void PlayHit()
    {
        PlaySFX(hitSound);
    }
    
    // Game Sounds
    public void PlayHeartLost()
    {
        PlaySFX(heartLostSound);
    }
    
    public void PlayWin()
    {
        PlaySFX(winSound);
    }
    
    public void PlayLose()
    {
        PlaySFX(loseSound);
    }
    
    public void PlayCameraShake()
    {
        PlaySFX(cameraShakeSound);
    }
    
    // UI Sounds
    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }
    
    // Helper method to play one-shot sounds
    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    // Volume controls
    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = Mathf.Clamp01(volume);
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = Mathf.Clamp01(volume);
        }
    }

    private void OnDestroy()
    {
        // Stop all audio when this AudioManager is destroyed (e.g., when leaving the scene)
        if (musicSource != null)
        {
            musicSource.Stop();
        }
        if (sfxSource != null)
        {
            sfxSource.Stop();
        }
        if (animalSource != null)
        {
            animalSource.Stop();
        }
    }
}
}
