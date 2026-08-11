using UnityEngine;

namespace FindItGame
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        
        [Header("Background Music")]
        public AudioClip gameBackgroundMusic;
        public AudioClip menuMusic;
        [Range(0f, 1f)]
        public float musicVolume = 0.5f;
        public bool playMusicOnStart = true;
        
        [Header("Sound Effects")]
        public AudioClip correctAnswerSound;
        public AudioClip wrongAnswerSound;
        public AudioClip gameWinSound;
        public AudioClip objectSpawnSound;
        public AudioClip roundStartSound;
        public AudioClip uiClickSound;
        [Range(0f, 1f)]
        public float sfxVolume = 0.7f;
        
        [Header("Audio Sources")]
        private AudioSource musicSource;
        private AudioSource sfxSource;
        
        [Header("Settings")]
        public bool musicEnabled = true;
        public bool sfxEnabled = true;
        
        void Awake()
        {
            // Singleton pattern - NO DontDestroyOnLoad so it gets destroyed when scene changes
            if (Instance == null)
            {
                Instance = this;
                SetupAudioSources();
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void OnDestroy()
        {
            // Clean up when destroyed
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
    
    void Start()
    {
        if (playMusicOnStart && gameBackgroundMusic != null)
        {
            PlayGameMusic();
        }
    }
    
    void SetupAudioSources()
    {
        // Create music audio source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
        
        // Create SFX audio source
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }
    
    // Music Controls
    public void PlayGameMusic()
    {
        if (!musicEnabled || gameBackgroundMusic == null) return;
        
        if (musicSource.clip != gameBackgroundMusic)
        {
            musicSource.clip = gameBackgroundMusic;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }
    
    public void PlayMenuMusic()
    {
        if (!musicEnabled || menuMusic == null) return;
        
        if (musicSource.clip != menuMusic)
        {
            musicSource.clip = menuMusic;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }
    
    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }
    
    public void PauseMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }
    
    public void ResumeMusic()
    {
        if (!musicSource.isPlaying && musicSource.clip != null)
        {
            musicSource.UnPause();
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }
    
    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
        
        if (musicEnabled && !musicSource.isPlaying && musicSource.clip != null)
        {
            musicSource.Play();
        }
        else if (!musicEnabled && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }
    
    // SFX Controls
    public void PlayCorrectAnswerSFX()
    {
        PlaySFX(correctAnswerSound);
    }
    
    public void PlayWrongAnswerSFX()
    {
        PlaySFX(wrongAnswerSound);
    }
    
    public void PlayGameWinSFX()
    {
        PlaySFX(gameWinSound);
    }
    
    public void PlayObjectSpawnSFX()
    {
        PlaySFX(objectSpawnSound);
    }
    
    public void PlayRoundStartSFX()
    {
        PlaySFX(roundStartSound);
    }
    
    public void PlayUIClickSFX()
    {
        PlaySFX(uiClickSound);
    }
    
    public void PlaySFX(AudioClip clip)
    {
        if (!sfxEnabled || clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }
    
    public void ToggleSFX()
    {
        sfxEnabled = !sfxEnabled;
    }
    
    // Master Controls
    public void SetMasterVolume(float volume)
    {
        float normalizedVolume = Mathf.Clamp01(volume);
        SetMusicVolume(normalizedVolume);
        SetSFXVolume(normalizedVolume);
    }
    
    public void MuteAll()
    {
        musicSource.mute = true;
        sfxSource.mute = true;
    }
    
    public void UnmuteAll()
    {
        musicSource.mute = false;
        sfxSource.mute = false;
    }
}
}
