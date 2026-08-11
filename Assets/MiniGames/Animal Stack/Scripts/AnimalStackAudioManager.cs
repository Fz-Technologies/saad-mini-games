using UnityEngine;

namespace AnimalStack
{
    /// <summary>
    /// Manages all audio for Animal Stack game
    /// </summary>
    public class AnimalStackAudioManager : MonoBehaviour
    {
        public static AnimalStackAudioManager Instance;
        
        [Header("SFX Audio Clips")]
        public AudioClip animalLandSFX;
        public AudioClip animalDropSFX;
        public AudioClip animalRotateSFX;
        public AudioClip scorePointSFX;
        public AudioClip gameOverSFX;
        public AudioClip buttonClickSFX;
        
        [Header("Music")]
        public AudioClip backgroundMusic;
        
        [Header("Audio Sources")]
        public AudioSource sfxSource;
        public AudioSource musicSource;
        
        [Header("Volume Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 0.7f;
        [Range(0f, 1f)]
        public float musicVolume = 0.5f;
        
        void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            // Create SFX audio source if not assigned
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            sfxSource.volume = sfxVolume;
            
            // Create Music audio source if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            musicSource.volume = musicVolume;
            musicSource.loop = true; // Music loops continuously
        }
        
        void Start()
        {
            // Start playing background music
            PlayBackgroundMusic();
        }
        
        /// <summary>
        /// Play background music
        /// </summary>
        public void PlayBackgroundMusic()
        {
            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
            }
        }
        
        /// <summary>
        /// Stop background music (call when returning to main menu)
        /// </summary>
        public void StopBackgroundMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
        
        /// <summary>
        /// Set music volume
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
        }
        
        /// <summary>
        /// Play sound when animal lands successfully
        /// </summary>
        public void PlayAnimalLand()
        {
            PlaySFX(animalLandSFX);
        }
        
        /// <summary>
        /// Play sound when animal is dropped
        /// </summary>
        public void PlayAnimalDrop()
        {
            PlaySFX(animalDropSFX);
        }
        
        /// <summary>
        /// Play sound when animal rotates
        /// </summary>
        public void PlayAnimalRotate()
        {
            PlaySFX(animalRotateSFX);
        }
        
        /// <summary>
        /// Play sound when score increases
        /// </summary>
        public void PlayScorePoint()
        {
            PlaySFX(scorePointSFX);
        }
        
        /// <summary>
        /// Play sound when game is over
        /// </summary>
        public void PlayGameOver()
        {
            PlaySFX(gameOverSFX);
        }
        
        /// <summary>
        /// Play sound for button clicks
        /// </summary>
        public void PlayButtonClick()
        {
            PlaySFX(buttonClickSFX);
        }
        
        /// <summary>
        /// Internal method to play a sound effect
        /// </summary>
        void PlaySFX(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, sfxVolume);
            }
        }
        
        /// <summary>
        /// Set SFX volume
        /// </summary>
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
