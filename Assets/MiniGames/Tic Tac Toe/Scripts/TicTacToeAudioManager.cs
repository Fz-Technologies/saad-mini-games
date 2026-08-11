using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Manages all audio for the Tic Tac Toe game
    /// </summary>
    public class TicTacToeAudioManager : MonoBehaviour
    {
        public static TicTacToeAudioManager Instance { get; private set; }

        [Header("Sound Effects")]
        public AudioClip cellClickSound;
        public AudioClip playerWinSound;
        public AudioClip playerLoseSound;
        public AudioClip drawSound;
        public AudioClip turnSwitchSound;
        public AudioClip aiMoveSound;
        public AudioClip panelShowSound;
        public AudioClip buttonClickSound;

        [Header("Background Music")]
        public AudioClip backgroundMusic;

        [Header("Audio Sources")]
        private AudioSource sfxSource;
        private AudioSource musicSource;

        [Header("Volume Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 1f;
        
        [Range(0f, 1f)]
        public float musicVolume = 0.6f;

        private void Awake()
        {
            // Singleton pattern - DON'T persist across scenes
            if (Instance == null)
            {
                Instance = this;
                // DON'T use DontDestroyOnLoad - we want this to be destroyed when scene changes
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            // Get or create audio sources
            AudioSource[] sources = GetComponents<AudioSource>();
            
            if (sources.Length == 0)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            else if (sources.Length == 1)
            {
                sfxSource = sources[0];
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            else
            {
                sfxSource = sources[0];
                musicSource = sources[1];
            }

            // Configure SFX AudioSource
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f; // 2D sound
            sfxSource.loop = false;

            // Configure Music AudioSource
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f; // 2D sound
            musicSource.loop = true; // Music loops
            musicSource.volume = musicVolume;
        }

        private void Start()
        {
            // Start playing background music
            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
                Debug.Log("[TicTacToe Audio] Background music started");
            }
        }

        private void OnDestroy()
        {
            // Stop music when this object is destroyed (scene change)
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
                Debug.Log("[TicTacToe Audio] Background music stopped (scene change)");
            }

            // Clear singleton reference
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Play cell click sound when player taps a cell
        /// </summary>
        public void PlayCellClick()
        {
            PlaySound(cellClickSound);
        }

        /// <summary>
        /// Play player win sound
        /// </summary>
        public void PlayPlayerWin()
        {
            PlaySound(playerWinSound);
        }

        /// <summary>
        /// Play player lose sound
        /// </summary>
        public void PlayPlayerLose()
        {
            PlaySound(playerLoseSound);
        }

        /// <summary>
        /// Play draw sound
        /// </summary>
        public void PlayDraw()
        {
            PlaySound(drawSound);
        }

        /// <summary>
        /// Play turn switch sound
        /// </summary>
        public void PlayTurnSwitch()
        {
            PlaySound(turnSwitchSound);
        }

        /// <summary>
        /// Play AI move sound
        /// </summary>
        public void PlayAIMove()
        {
            PlaySound(aiMoveSound);
        }

        /// <summary>
        /// Play panel show sound
        /// </summary>
        public void PlayPanelShow()
        {
            PlaySound(panelShowSound);
        }

        /// <summary>
        /// Play button click sound
        /// </summary>
        public void PlayButtonClick()
        {
            PlaySound(buttonClickSound);
        }

        /// <summary>
        /// Internal method to play a sound
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, sfxVolume);
            }
        }

        /// <summary>
        /// Stop background music (called when leaving game)
        /// </summary>
        public void StopMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
                Debug.Log("[TicTacToe Audio] Background music manually stopped");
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
        /// Set SFX volume
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }
    }
}
