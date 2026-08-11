using UnityEngine;

namespace FruitMerge
{
    /// <summary>
    /// Audio manager for Fruit Merge game - handles all SFX and background music
    /// </summary>
    public class FruitMergeAudioManager : MonoBehaviour
    {
        public static FruitMergeAudioManager Instance { get; private set; }
        
        [Header("Background Music")]
        public AudioClip backgroundMusic;
        
        [Header("Game Sound Effects")]
        public AudioClip fruitMerge;
        public AudioClip fruitComboMerge;
        public AudioClip watermelonMerge;
        public AudioClip fruitDrop;
        public AudioClip fruitPickup;
        public AudioClip scorePoint;
        public AudioClip gameOver;
        public AudioClip buttonClick;
        
        [Header("Audio Sources")]
        private AudioSource musicSource;
        private AudioSource sfxSource;
        
        [Header("Volume Settings")]
        [Range(0f, 1f)] public float musicVolume = 0.4f;
        [Range(0f, 1f)] public float sfxVolume = 0.7f;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                SetupAudioSources();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void SetupAudioSources()
        {
            // Music AudioSource
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.spatialBlend = 0f;
            musicSource.priority = 256;
            
            // SFX AudioSource
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
            sfxSource.spatialBlend = 0f;
            sfxSource.priority = 128;
        }
        
        private void Start()
        {
            // Play background music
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
        
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
        
        // Game-specific sound methods
        public void PlayFruitMerge() => PlaySound(fruitMerge);
        public void PlayFruitComboMerge() => PlaySound(fruitComboMerge);
        public void PlayWatermelonMerge() => PlaySound(watermelonMerge);
        public void PlayFruitDrop() => PlaySound(fruitDrop);
        public void PlayFruitPickup() => PlaySound(fruitPickup);
        public void PlayScorePoint() => PlaySound(scorePoint);
        public void PlayGameOver() => PlaySound(gameOver);
        public void PlayButtonClick() => PlaySound(buttonClick);
        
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
        
        private void OnDestroy()
        {
            // Clean up when leaving the scene
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }
    }
}
