using UnityEngine;


namespace NumberMergeGame
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Sound Effects")]
    public AudioClip buttonClick;
    public AudioClip tileSlide;
    public AudioClip tileDrop;
    public AudioClip tileMerge;
    public AudioClip achievement;
    public AudioClip gameOver;
    public AudioClip undo;

    [Header("Music")]
    public AudioClip backgroundMusic;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float sfxVolume = 0.7f;
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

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
            return;
        }

        // Create audio sources if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        UpdateVolume();
        
        // Start playing background music
        PlayBackgroundMusic();
    }

    private void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }

    public void PlayTileSlide()
    {
        PlaySFX(tileSlide, 0.5f);
    }

    public void PlayTileDrop()
    {
        PlaySFX(tileDrop);
    }

    public void PlayTileMerge()
    {
        PlaySFX(tileMerge);
    }

    public void PlayAchievement()
    {
        PlaySFX(achievement);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOver);
    }

    public void PlayUndo()
    {
        PlaySFX(undo);
    }

    private void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * volumeMultiplier);
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateVolume();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateVolume();
    }

    private void UpdateVolume()
    {
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public void ToggleSFX()
    {
        sfxVolume = sfxVolume > 0 ? 0 : 0.7f;
        UpdateVolume();
    }

    public void ToggleMusic()
    {
        musicVolume = musicVolume > 0 ? 0 : 0.5f;
        UpdateVolume();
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
