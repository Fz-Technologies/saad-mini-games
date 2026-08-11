using UnityEngine;

namespace BasketBallFlap
{
    public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    
    [Header("Music")]
    [SerializeField] private AudioClip backgroundMusic;
    
    [Header("Sound Effects")]
    [SerializeField] private AudioClip basketballBounce;
    [SerializeField] private AudioClip basketballScore;
    [SerializeField] private AudioClip gameOverBuzzer;
    [SerializeField] private AudioClip rimHit;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Don't use DontDestroyOnLoad so this AudioManager is destroyed when scene changes
        }
        else
        {
            Destroy(gameObject);
        }
        
        // Start playing background music
        PlayBackgroundMusic();
    }
    
    private void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.volume = 0.25f; // Decreased music volume
            musicSource.Play();
        }
    }
    
    public void PlayBounce()
    {
        PlaySFX(basketballBounce, 1.2f); // Increased SFX volume
    }
    
    public void PlayScore()
    {
        PlaySFX(basketballScore, 1.3f); // Increased SFX volume
    }
    
    public void PlayGameOver()
    {
        PlaySFX(gameOverBuzzer, 1.0f); // Increased SFX volume
    }
    
    public void PlayRimHit()
    {
        PlaySFX(rimHit, 1.2f); // Increased SFX volume
    }
    
    private void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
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
    }
    }
}
