using UnityEngine;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Manages all audio for the Sudoku game
    /// Handles SFX playback with volume control
    /// </summary>
    public class SudokuAudioManager : MonoBehaviour
    {
        public static SudokuAudioManager Instance { get; private set; }

        [Header("Audio Clips")]
        [SerializeField] private AudioClip cellSelectSound;
        [SerializeField] private AudioClip numberInputSound;
        [SerializeField] private AudioClip correctNumberSound;
        [SerializeField] private AudioClip wrongNumberSound;
        [SerializeField] private AudioClip eraseSound;
        [SerializeField] private AudioClip hintSound;
        [SerializeField] private AudioClip undoSound;
        [SerializeField] private AudioClip puzzleCompleteSound;
        [SerializeField] private AudioClip buttonClickSound;
        
        [Header("Background Music")]
        [SerializeField] private AudioClip backgroundMusic;

        [Header("Settings")]
        [SerializeField] private float sfxVolume = 0.7f;
        [SerializeField] private float musicVolume = 0.5f;
        [SerializeField] private bool sfxEnabled = true;
        [SerializeField] private bool musicEnabled = true;

        private AudioSource sfxSource;
        private AudioSource musicSource;

        private void Awake()
        {
            // Singleton pattern - ISOLATED, does NOT persist between scenes
            if (Instance == null)
            {
                Instance = this;
                // DO NOT use DontDestroyOnLoad - this is a mini game, isolated to this scene only
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Setup SFX audio source
            sfxSource = GetComponent<AudioSource>();
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
            sfxSource.loop = false;

            // Setup music audio source (separate from SFX)
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.volume = musicVolume;
            musicSource.loop = true;

            // Start background music
            PlayBackgroundMusic();
        }

        private void OnDestroy()
        {
            // Clean up singleton reference when scene unloads
            if (Instance == this)
            {
                Instance = null;
            }

            // Stop all audio when leaving scene
            StopAllAudio();
        }

        /// <summary>
        /// Play background music
        /// </summary>
        private void PlayBackgroundMusic()
        {
            if (musicEnabled && backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
            }
        }

        /// <summary>
        /// Stop all audio (called when leaving scene)
        /// </summary>
        private void StopAllAudio()
        {
            if (sfxSource != null)
                sfxSource.Stop();
            
            if (musicSource != null)
                musicSource.Stop();
        }

        /// <summary>
        /// Play cell select sound
        /// </summary>
        public void PlayCellSelect()
        {
            PlaySound(cellSelectSound);
        }

        /// <summary>
        /// Play number input sound
        /// </summary>
        public void PlayNumberInput()
        {
            PlaySound(numberInputSound);
        }

        /// <summary>
        /// Play correct number sound
        /// </summary>
        public void PlayCorrectNumber()
        {
            PlaySound(correctNumberSound);
        }

        /// <summary>
        /// Play wrong number sound
        /// </summary>
        public void PlayWrongNumber()
        {
            PlaySound(wrongNumberSound);
        }

        /// <summary>
        /// Play erase sound
        /// </summary>
        public void PlayErase()
        {
            PlaySound(eraseSound);
        }

        /// <summary>
        /// Play hint sound
        /// </summary>
        public void PlayHint()
        {
            PlaySound(hintSound);
        }

        /// <summary>
        /// Play undo sound
        /// </summary>
        public void PlayUndo()
        {
            PlaySound(undoSound);
        }

        /// <summary>
        /// Play puzzle complete sound
        /// </summary>
        public void PlayPuzzleComplete()
        {
            PlaySound(puzzleCompleteSound);
        }

        /// <summary>
        /// Play button click sound
        /// </summary>
        public void PlayButtonClick()
        {
            PlaySound(buttonClickSound);
        }

        /// <summary>
        /// Play a sound clip
        /// </summary>
        private void PlaySound(AudioClip clip)
        {
            if (!sfxEnabled || clip == null || sfxSource == null)
                return;

            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        /// <summary>
        /// Set SFX volume (0 to 1)
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
        }

        /// <summary>
        /// Set music volume (0 to 1)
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
        /// Toggle SFX on/off
        /// </summary>
        public void ToggleSFX(bool enabled)
        {
            sfxEnabled = enabled;
        }

        /// <summary>
        /// Toggle music on/off
        /// </summary>
        public void ToggleMusic(bool enabled)
        {
            musicEnabled = enabled;
            
            if (musicSource != null)
            {
                if (musicEnabled && !musicSource.isPlaying)
                {
                    PlayBackgroundMusic();
                }
                else if (!musicEnabled && musicSource.isPlaying)
                {
                    musicSource.Stop();
                }
            }
        }

        /// <summary>
        /// Get current SFX enabled state
        /// </summary>
        public bool IsSFXEnabled()
        {
            return sfxEnabled;
        }

        /// <summary>
        /// Get current music enabled state
        /// </summary>
        public bool IsMusicEnabled()
        {
            return musicEnabled;
        }
    }
}
