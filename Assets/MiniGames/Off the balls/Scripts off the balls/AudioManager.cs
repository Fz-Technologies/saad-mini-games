namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Manages all audio playback for the game
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        public AudioSource sfxSource;
        public AudioSource musicSource;
        
        [Header("Entity Hit Sounds")]
        public AudioClip boosterHitSound;
        public AudioClip randomHitSound;
        public AudioClip goldenHitSound;
        public AudioClip healerHitSound;
        public AudioClip spikeHitSound;
        
        [Header("Player Sounds")]
        public AudioClip playerLaunchSound;
        public AudioClip playerCollisionSound;
        
        [Header("UI Sounds")]
        public AudioClip uiClickSound;
        public AudioClip gameOverSound;
        
        [Header("Background Music")]
        public AudioClip backgroundMusic;
        
        [Header("Volume Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 0.7f;
        [Range(0f, 1f)]
        public float musicVolume = 0.4f;

        private void Awake()
        {
            // Create SFX audio source if not assigned
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
            
            // Create music audio source if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            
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
        /// Plays background music on loop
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
        /// Stops background music
        /// </summary>
        public void StopBackgroundMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        /// <summary>
        /// Plays a sound effect
        /// </summary>
        public void PlaySound(AudioClip clip, float volumeMultiplier = 1f)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volumeMultiplier * sfxVolume);
            }
        }

        /// <summary>
        /// Plays the appropriate sound for entity type
        /// </summary>
        public void PlayEntityHitSound(EntityType entityType)
        {
            AudioClip clipToPlay = null;
            
            switch (entityType)
            {
                case EntityType.Booster:
                    clipToPlay = boosterHitSound;
                    break;
                case EntityType.Random:
                    clipToPlay = randomHitSound;
                    break;
                case EntityType.Golden:
                    clipToPlay = goldenHitSound;
                    break;
                case EntityType.Healer:
                    clipToPlay = healerHitSound;
                    break;
                case EntityType.Spike:
                    clipToPlay = spikeHitSound;
                    break;
            }
            
            if (clipToPlay != null)
            {
                PlaySound(clipToPlay, 1.2f); // Play louder for impact
            }
        }
        
        /// <summary>
        /// Plays player launch sound
        /// </summary>
        public void PlayPlayerLaunch()
        {
            PlaySound(playerLaunchSound, 0.8f);
        }
        
        /// <summary>
        /// Plays player collision sound
        /// </summary>
        public void PlayPlayerCollision()
        {
            PlaySound(playerCollisionSound, 0.6f);
        }
        
        /// <summary>
        /// Plays UI click sound
        /// </summary>
        public void PlayUIClick()
        {
            PlaySound(uiClickSound, 1f);
        }
        
        /// <summary>
        /// Plays game over sound
        /// </summary>
        public void PlayGameOver()
        {
            PlaySound(gameOverSound, 1f);
        }
    }
}
