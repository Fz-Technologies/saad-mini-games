using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuAudioManager : MonoBehaviour
{
    public static MainMenuAudioManager Instance { get; private set; }
    
    [Header("UI Sound Effects")]
    public AudioClip buttonClick;
    public AudioClip panelOpen;
    public AudioClip panelClose;
    public AudioClip toggle;
    public AudioClip back;
    public AudioClip gameSelect;
    public AudioClip pageTurn;
    public AudioClip cardSwipe;
    public AudioClip success;
    public AudioClip sparkle;
    public AudioClip error;
    public AudioClip starCollect;
    public AudioClip scroll;
    public AudioClip countdown;
    
    [Header("Background Music")]
    public AudioClip backgroundMusic;
    
    private AudioSource sfxSource;
    private AudioSource musicSource;
    private string currentScene;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAudioClips();
            SetupAudioSources();
            
            // Subscribe to scene change events
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from scene change events
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentScene = scene.name;
        
        // Stop music when entering game scenes, resume when returning to MainMenu
        if (scene.name == "MainMenu")
        {
            ResumeMusic();
        }
        else
        {
            // Stop music for all other scenes (game scenes)
            StopMusic();
        }
    }
    
    void LoadAudioClips()
    {
        // Load all audio clips from Resources
        buttonClick = Resources.Load<AudioClip>("Audio/SFX/UI_Button_Click");
        panelOpen = Resources.Load<AudioClip>("Audio/SFX/UI_Panel_Open");
        panelClose = Resources.Load<AudioClip>("Audio/SFX/UI_Panel_Close");
        toggle = Resources.Load<AudioClip>("Audio/SFX/UI_Toggle");
        back = Resources.Load<AudioClip>("Audio/SFX/UI_Back");
        gameSelect = Resources.Load<AudioClip>("Audio/SFX/UI_Game_Select");
        pageTurn = Resources.Load<AudioClip>("Audio/SFX/UI_Page_Turn");
        cardSwipe = Resources.Load<AudioClip>("Audio/SFX/UI_Card_Swipe");
        success = Resources.Load<AudioClip>("Audio/SFX/UI_Success");
        sparkle = Resources.Load<AudioClip>("Audio/SFX/UI_Sparkle");
        error = Resources.Load<AudioClip>("Audio/SFX/UI_Error");
        starCollect = Resources.Load<AudioClip>("Audio/SFX/UI_Star_Collect");
        scroll = Resources.Load<AudioClip>("Audio/SFX/UI_Scroll");
        countdown = Resources.Load<AudioClip>("Audio/SFX/UI_Countdown");
        backgroundMusic = Resources.Load<AudioClip>("Audio/Music/MainMenu_BGM_Gamey");
        
        Debug.Log("Audio clips loaded from Resources");
    }
    
    void SetupAudioSources()
    {
        // SFX AudioSource
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = 0.7f;
        sfxSource.spatialBlend = 0f;
        sfxSource.priority = 128;
        
        // Music AudioSource
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0.3f;
        musicSource.spatialBlend = 0f;
        musicSource.priority = 256;
        
        Debug.Log("MainMenuAudioManager: Audio sources initialized");
    }
    
    void Start()
    {
        // Play background music
        if (backgroundMusic != null && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
            Debug.Log("Background music started");
        }
    }
    
    public void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
            Debug.Log($"Playing sound: {clip.name}");
        }
    }
    
    // Convenience methods
    public void PlayButtonClick() => PlaySound(buttonClick);
    public void PlayPanelOpen() => PlaySound(panelOpen);
    public void PlayPanelClose() => PlaySound(panelClose);
    public void PlayToggle() => PlaySound(toggle);
    public void PlayBack() => PlaySound(back);
    public void PlayGameSelect() => PlaySound(gameSelect);
    public void PlayPageTurn() => PlaySound(pageTurn);
    public void PlayCardSwipe() => PlaySound(cardSwipe);
    public void PlaySuccess() => PlaySound(success);
    public void PlaySparkle() => PlaySound(sparkle);
    public void PlayError() => PlaySound(error);
    public void PlayStarCollect() => PlaySound(starCollect);
    public void PlayScroll() => PlaySound(scroll);
    public void PlayCountdown() => PlaySound(countdown);
    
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
    
    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
            Debug.Log("Main menu music stopped");
        }
    }
    
    public void ResumeMusic()
    {
        if (musicSource != null && !musicSource.isPlaying && backgroundMusic != null)
        {
            musicSource.Play();
            Debug.Log("Main menu music resumed");
        }
    }
    
    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }
}
