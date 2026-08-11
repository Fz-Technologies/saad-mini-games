using UnityEngine;
using UnityEngine.SceneManagement;

namespace TapMatch
{
    /// <summary>
    /// Audio manager for Tap Match game sounds
    /// </summary>
    public class TapMatchAudioManager : MonoBehaviour
    {
        public static TapMatchAudioManager Instance;
        
        [Header("Music")]
        public AudioClip backgroundMusic;
        
        [Header("Sound Effects")]
        public AudioClip buttonClickSound;
        public AudioClip tileClickSound;
        public AudioClip tileMoveSound;
        public AudioClip matchSuccessSound;
        public AudioClip levelCompleteSound;
        public AudioClip gameOverSound;
        public AudioClip undoPowerupSound;
        public AudioClip hintPowerupSound;
        
        [Header("Audio Sources")]
        public AudioSource sfxSource;
        public AudioSource musicSource;
        
        [Header("Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 1f;
        [Range(0f, 1f)]
        public float musicVolume = 0.5f;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
            
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }
        
        private void Start()
        {
            PlayBackgroundMusic();
        }
        
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }
        
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }
        
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Tap Match")
            {
                StopBackgroundMusic();
            }
        }
        
        private void OnSceneUnloaded(Scene scene)
        {
            if (scene.name == "Tap Match")
            {
                StopBackgroundMusic();
            }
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
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
        
        public void PlayButtonClick()
        {
            PlaySound(buttonClickSound);
        }
        
        public void PlayTileClick()
        {
            PlaySound(tileClickSound);
        }
        
        public void PlayTileMove()
        {
            PlaySound(tileMoveSound);
        }
        
        public void PlayMatchSuccess()
        {
            PlaySound(matchSuccessSound);
        }
        
        public void PlayLevelComplete()
        {
            PlaySound(levelCompleteSound);
        }
        
        public void PlayGameOver()
        {
            PlaySound(gameOverSound);
        }
        
        public void PlayUndoPowerup()
        {
            PlaySound(undoPowerupSound);
        }
        
        public void PlayHintPowerup()
        {
            PlaySound(hintPowerupSound);
        }
        
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, sfxVolume);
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
        
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
        }
    }
}
