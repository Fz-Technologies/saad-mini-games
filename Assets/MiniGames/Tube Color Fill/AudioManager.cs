using UnityEngine;

namespace TubeColorFill
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;
        
        public AudioSource sfxAudioSource;
        public AudioSource musicAudioSource;
        
        [Header("Sound Effects")]
        public AudioClip tubeSelectSound;      // TubeSelect.wav
        public AudioClip liquidPourSound;      // LiquidPour.wav
        public AudioClip tubeCompleteSound;    // TubeComplete.wav (when a tube is fully sorted)
        public AudioClip gameWinSound;         // GameWin.wav
        public AudioClip buttonClickSound;     // ButtonClick.wav
        public AudioClip invalidMoveSound;     // InvalidMove.wav
        public AudioClip undoSound;            // Undo.wav
        
        [Header("Background Music")]
        public AudioClip backgroundMusic;      // Background music track
        
        [Header("Volume Settings")]
        [Range(0f, 1f)]
        public float sfxVolume = 1f;
        [Range(0f, 1f)]
        public float musicVolume = 0.6f;
        
        void Awake()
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
            
            // Setup SFX audio source
            if (sfxAudioSource == null)
            {
                sfxAudioSource = GetComponent<AudioSource>();
                if (sfxAudioSource == null)
                {
                    sfxAudioSource = gameObject.AddComponent<AudioSource>();
                }
            }
            
            // Setup Music audio source
            if (musicAudioSource == null)
            {
                // Find or create second audio source for music
                AudioSource[] sources = GetComponents<AudioSource>();
                if (sources.Length > 1)
                {
                    musicAudioSource = sources[1];
                }
                else
                {
                    musicAudioSource = gameObject.AddComponent<AudioSource>();
                }
            }
            
            // Configure music source for looping
            musicAudioSource.loop = true;
            musicAudioSource.playOnAwake = false;
        }
        
        void Start()
        {
            PlayBackgroundMusic();
        }
        
        public void PlayBackgroundMusic()
        {
            if (backgroundMusic != null && musicAudioSource != null)
            {
                musicAudioSource.clip = backgroundMusic;
                musicAudioSource.volume = musicVolume;
                musicAudioSource.loop = true;
                musicAudioSource.Play();
            }
        }
        
        public void StopBackgroundMusic()
        {
            if (musicAudioSource != null)
            {
                musicAudioSource.Stop();
            }
        }
        
        public void PlayPourSound()
        {
            if (liquidPourSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(liquidPourSound, sfxVolume);
        }
        
        public void PlaySelectSound()
        {
            if (tubeSelectSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(tubeSelectSound, sfxVolume);
        }
        
        public void PlaySuccessSound()
        {
            if (tubeCompleteSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(tubeCompleteSound, sfxVolume);
        }
        
        public void PlayWinSound()
        {
            if (gameWinSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(gameWinSound, sfxVolume);
        }
        
        public void PlayButtonClick()
        {
            if (buttonClickSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(buttonClickSound, sfxVolume);
        }
        
        public void PlayInvalidMove()
        {
            if (invalidMoveSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(invalidMoveSound, sfxVolume);
        }
        
        public void PlayUndoSound()
        {
            if (undoSound != null && sfxAudioSource != null)
                sfxAudioSource.PlayOneShot(undoSound, sfxVolume);
        }
        
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }
        
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicAudioSource != null)
            {
                musicAudioSource.volume = musicVolume;
            }
        }
    }
}
