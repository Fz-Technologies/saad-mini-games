namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Manages all audio playback for Flappy Dragon mini-game
    /// </summary>
    public class AudioManager : MonoBehaviour
    {

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Effects (Placeholder)")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Volume Settings")]
    [SerializeField] private float musicVolume = 0.5f;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private float jumpSoundVolume = 2.5f; // Extra volume boost for dragon flap

    private void Awake()
    {
        // No singleton pattern
    }

    private void Start()
    {
        Debug.Log("AudioManager Start called");
        
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
            musicSource.loop = true;
            Debug.Log($"Music source configured. Volume: {musicVolume}");
        }
        else
        {
            Debug.LogError("Music source is NULL!");
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
            Debug.Log($"SFX source configured. Volume: {sfxVolume}");
        }
        else
        {
            Debug.LogError("SFX source is NULL!");
        }

        PlayBackgroundMusic();
    }

    public void PlayJumpSound()
    {
        PlaySFX(jumpSound, jumpSoundVolume);
    }

    public void PlayCoinSound()
    {
        PlaySFX(coinSound);
    }

    public void PlayDeathSound()
    {
        PlaySFX(deathSound);
    }

    private void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeMultiplier);
        }
    }

    public void PlayBackgroundMusic()
    {
        Debug.Log($"PlayBackgroundMusic called. MusicSource: {musicSource != null}, BGMusic: {backgroundMusic != null}");
        
        if (musicSource != null && backgroundMusic != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
            Debug.Log("Background music started playing!");
        }
        else
        {
            if (musicSource == null) Debug.LogError("Music source is NULL!");
            if (backgroundMusic == null) Debug.LogError("Background music clip is NULL!");
            if (musicSource != null && musicSource.isPlaying) Debug.Log("Music is already playing");
        }
    }

    public void StopBackgroundMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
    }
}
