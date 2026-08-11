namespace MiniGame_WordConnect
{
    using UnityEngine;

    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Music")]
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField] private AudioSource musicSource;

        [Header("SFX")]
        [SerializeField] private AudioClip tileSelect;
        [SerializeField] private AudioClip tileDeselect;
        [SerializeField] private AudioClip tileFlashCorrect;
        [SerializeField] private AudioClip tileFlashWrong;
        [SerializeField] private AudioClip wordDrag;
        [SerializeField] private AudioClip wordCorrect;
        [SerializeField] private AudioClip wordWrong;
        [SerializeField] private AudioClip wordListUpdate;
        [SerializeField] private AudioClip wordCountUpdate;
        [SerializeField] private AudioClip particlePop;
        [SerializeField] private AudioClip confettiBurst;
        [SerializeField] private AudioClip levelComplete;
        [SerializeField] private AudioClip levelTransition;
        [SerializeField] private AudioClip hintButton;
        [SerializeField] private AudioClip buttonClick;
        [SerializeField] private AudioClip timerWarning;
        [SerializeField] private AudioClip timeUp;
        [SerializeField] private AudioClip cameraShake;
        [SerializeField] private AudioClip scorePopup;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        [SerializeField] private AudioSource timerSource;

        [Header("Settings")]
        [SerializeField] private float musicVolume = 0.5f;
        [SerializeField] private float sfxVolume = 0.7f;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                SetupAudioSources();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            PlayBackgroundMusic();
        }

        private void SetupAudioSources()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.playOnAwake = false;

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;

            if (uiSource == null)
            {
                uiSource = gameObject.AddComponent<AudioSource>();
            }
            uiSource.playOnAwake = false;
            uiSource.volume = sfxVolume;

            if (timerSource == null)
            {
                timerSource = gameObject.AddComponent<AudioSource>();
            }
            timerSource.playOnAwake = false;
            timerSource.loop = true;
            timerSource.volume = sfxVolume * 0.6f;
        }

        private void PlayBackgroundMusic()
        {
            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
            }
        }

        // Music Controls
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
            if (sfxSource != null) sfxSource.volume = sfxVolume;
            if (uiSource != null) uiSource.volume = sfxVolume;
            if (timerSource != null) timerSource.volume = sfxVolume * 0.6f;
        }

        // SFX Methods
        public void PlayTileSelect()
        {
            PlaySFX(tileSelect, sfxSource, 0.5f);
        }

        public void PlayTileDeselect()
        {
            PlaySFX(tileDeselect, sfxSource, 0.4f);
        }

        public void PlayTileFlashCorrect()
        {
            PlaySFX(tileFlashCorrect, sfxSource, 0.7f);
        }

        public void PlayTileFlashWrong()
        {
            PlaySFX(tileFlashWrong, sfxSource, 0.6f);
        }

        public void PlayWordDrag()
        {
            PlaySFX(wordDrag, sfxSource, 0.3f);
        }

        public void PlayWordCorrect()
        {
            PlaySFX(wordCorrect, sfxSource, 0.8f);
        }

        public void PlayWordWrong()
        {
            PlaySFX(wordWrong, sfxSource, 0.7f);
        }

        public void PlayWordListUpdate()
        {
            PlaySFX(wordListUpdate, uiSource, 0.4f);
        }

        public void PlayWordCountUpdate()
        {
            PlaySFX(wordCountUpdate, uiSource, 0.5f);
        }

        public void PlayParticlePop()
        {
            PlaySFX(particlePop, sfxSource, 0.3f);
        }

        public void PlayConfettiBurst()
        {
            PlaySFX(confettiBurst, sfxSource, 0.9f);
        }

        public void PlayLevelComplete()
        {
            PlaySFX(levelComplete, sfxSource, 1f);
        }

        public void PlayLevelTransition()
        {
            PlaySFX(levelTransition, sfxSource, 0.6f);
        }

        public void PlayHintButton()
        {
            PlaySFX(hintButton, uiSource, 0.7f);
        }

        public void PlayButtonClick()
        {
            PlaySFX(buttonClick, uiSource, 0.6f);
        }

        public void PlayCameraShake()
        {
            PlaySFX(cameraShake, sfxSource, 0.5f);
        }

        public void PlayScorePopup()
        {
            PlaySFX(scorePopup, sfxSource, 0.6f);
        }

        public void PlayTimeUp()
        {
            PlaySFX(timeUp, sfxSource, 0.8f);
        }

        // Timer Warning (looping)
        public void StartTimerWarning()
        {
            if (timerWarning != null && timerSource != null)
            {
                timerSource.clip = timerWarning;
                timerSource.Play();
            }
        }

        public void StopTimerWarning()
        {
            if (timerSource != null)
            {
                timerSource.Stop();
            }
        }

        private void PlaySFX(AudioClip clip, AudioSource source, float volumeScale = 1f)
        {
            if (clip != null && source != null)
            {
                source.PlayOneShot(clip, volumeScale);
            }
        }
    }
}
