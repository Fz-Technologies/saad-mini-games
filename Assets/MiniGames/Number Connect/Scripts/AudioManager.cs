using UnityEngine;


namespace NumberConnectGame
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    [Header("Background Music")]
    public AudioClip backgroundMusic;
    
    [Header("UI Sounds")]
    public AudioClip buttonClick;
    public AudioClip gameOver;
    public AudioClip undo;
    
    [Header("Gameplay Sounds")]
    public AudioClip tileSelect;      // When you first tap a tile
    public AudioClip tileAdd;         // When you drag over and add a tile to chain
    public AudioClip tileDrop;        // When new tiles drop down
    
    [Header("Merge Sounds - Tiered by Value")]
    public AudioClip mergeSmall;      // For merging 2-16
    public AudioClip mergeMedium;     // For merging 32-64
    public AudioClip mergeLarge;      // For merging 128-256
    
    [Header("Special Sounds")]
    public AudioClip achievement;     // When reaching 256
    
    [Header("Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;
    public bool musicEnabled = true;
    public bool sfxEnabled = true;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Setup audio sources if not assigned
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
        
        LoadSettings();
    }
    
    private void Start()
    {
        PlayBackgroundMusic();
    }
    
    private void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && musicEnabled && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }
    
    // === UI SOUNDS ===
    
    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }
    
    public void PlayGameOver()
    {
        PlaySFX(gameOver);
    }
    
    public void PlayUndo()
    {
        PlaySFX(undo);
    }
    
    // === GAMEPLAY SOUNDS ===
    
    public void PlayTileSelect()
    {
        PlaySFX(tileSelect);
    }
    
    public void PlayTileAdd()
    {
        PlaySFX(tileAdd);
    }
    
    public void PlayTileDrop()
    {
        PlaySFX(tileDrop);
    }
    
    // === MERGE SOUNDS - Smart Selection Based on Value ===
    
    public void PlayTileMerge(int resultValue)
    {
        AudioClip mergeClip = null;
        
        // Select merge sound based on resulting tile value
        if (resultValue <= 64)
        {
            mergeClip = mergeSmall;      // Small: 2-64
        }
        else if (resultValue <= 512)
        {
            mergeClip = mergeMedium;     // Medium: 128-512
        }
        else
        {
            mergeClip = mergeLarge;      // Large: 1024+
        }
        
        PlaySFX(mergeClip);
    }
    
    public void PlayTileMerge()
    {
        // Fallback for calls without value
        PlaySFX(mergeSmall);
    }
    
    // === SPECIAL SOUNDS ===
    
    public void PlayAchievement()
    {
        PlaySFX(achievement);
    }
    
    // === HELPER METHODS ===
    
    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxEnabled && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }
    
    // === SETTINGS ===
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
        SaveSettings();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveSettings();
    }
    
    public void ToggleMusic(bool enabled)
    {
        musicEnabled = enabled;
        if (musicSource != null)
        {
            if (musicEnabled)
            {
                if (!musicSource.isPlaying)
                    PlayBackgroundMusic();
            }
            else
            {
                musicSource.Stop();
            }
        }
        SaveSettings();
    }
    
    public void ToggleSFX(bool enabled)
    {
        sfxEnabled = enabled;
        SaveSettings();
    }
    
    private void SaveSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.SetInt("SFXEnabled", sfxEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    private void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
        
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }
}
}
