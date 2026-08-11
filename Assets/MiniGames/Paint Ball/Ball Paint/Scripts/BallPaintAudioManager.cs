using UnityEngine;
using System.Collections.Generic;

namespace BallPaintGame
{
    /// <summary>
    /// Manages audio for Ball Paint game - guitar notes, bounce sounds, etc.
    /// </summary>
    public class BallPaintAudioManager : MonoBehaviour
    {
        [Header("Movement Whoosh Sounds")]
        public AudioClip[] whooshSounds;
        
        [Header("Other Sound Effects")]
        public AudioClip ballCollision;
        public AudioClip levelComplete;
        public AudioClip buttonClick;
        
        [Header("Background Music")]
        public AudioClip backgroundMusic;
        
        [Header("Audio Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 0.7f;
        
        [Range(0f, 1f)]
        public float musicVolume = 0.5f;
        
        private AudioSource sfxSource;
        private AudioSource musicSource;
        private int currentWhooshIndex = 0;
        
        public static BallPaintAudioManager Instance { get; private set; }
        
        private void Awake()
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
            
            // Create audio sources
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
            
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }
        
        private void Start()
        {
            // Start playing background music
            PlayBackgroundMusic();
        }
        
        /// <summary>
        /// Play next whoosh sound in sequence (cycles through whoosh sounds)
        /// </summary>
        public void PlayPaintTileSound()
        {
            if (whooshSounds == null || whooshSounds.Length == 0)
            {
                return;
            }
            
            // Play current whoosh
            PlaySFX(whooshSounds[currentWhooshIndex]);
            
            // Move to next whoosh (cycle back to 0 after last sound)
            currentWhooshIndex = (currentWhooshIndex + 1) % whooshSounds.Length;
        }
        
        /// <summary>
        /// Play ball collision sound (when hitting edge)
        /// </summary>
        public void PlayBounceSound()
        {
            PlaySFX(ballCollision);
        }
        
        /// <summary>
        /// Play level complete sound
        /// </summary>
        public void PlayLevelCompleteSound()
        {
            PlaySFX(levelComplete);
        }
        
        /// <summary>
        /// Play button click sound
        /// </summary>
        public void PlayButtonClickSound()
        {
            PlaySFX(buttonClick);
        }
        
        /// <summary>
        /// Play a sound effect
        /// </summary>
        private void PlaySFX(AudioClip clip)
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
                sfxSource.volume = sfxVolume;
        }
        
        /// <summary>
        /// Set music volume
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
                musicSource.volume = musicVolume;
        }
        
        /// <summary>
        /// Reset whoosh sequence back to first sound
        /// </summary>
        public void ResetWhooshSequence()
        {
            currentWhooshIndex = 0;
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
        /// Stop background music
        /// </summary>
        public void StopBackgroundMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
        
        /// <summary>
        /// Pause background music
        /// </summary>
        public void PauseBackgroundMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Pause();
            }
        }
        
        /// <summary>
        /// Resume background music
        /// </summary>
        public void ResumeBackgroundMusic()
        {
            if (musicSource != null && !musicSource.isPlaying)
            {
                musicSource.UnPause();
            }
        }
    }
}
