using UnityEngine;

/// <summary>
/// Manages all audio for the Ludo game
/// Handles SFX playback with volume control
/// </summary>
public class LudoAudioManager : MonoBehaviour
{
    public static LudoAudioManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Dice Sounds")]
    [SerializeField] private AudioClip diceRoll;
    [SerializeField] private AudioClip diceLand;
    [SerializeField] private AudioClip diceSix;

    [Header("Piece Movement Sounds")]
    [SerializeField] private AudioClip pieceMove;
    [SerializeField] private AudioClip piecePlace;
    [SerializeField] private AudioClip piecePickup;
    [SerializeField] private AudioClip pieceCapture;
    [SerializeField] private AudioClip pieceFinish;

    [Header("Game Event Sounds")]
    [SerializeField] private AudioClip turnStart;
    [SerializeField] private AudioClip invalidMove;
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip gameWin;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.7f;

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

        // Create AudioSource for SFX if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        // Create AudioSource for Music if not assigned
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        // Configure SFX audio source
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;

        // Configure Music audio source
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = masterVolume * musicVolume;
    }

    private void Start()
    {
        // Start playing background music
        PlayBackgroundMusic();
    }

    private void OnDestroy()
    {
        // Stop music when scene changes
        StopBackgroundMusic();
    }

    #region Public Play Methods

    /// <summary>
    /// Play dice rolling sound (use at start of roll animation)
    /// </summary>
    public void PlayDiceRoll()
    {
        PlaySFX(diceRoll);
    }

    /// <summary>
    /// Play dice landing sound (use when dice shows final result)
    /// </summary>
    public void PlayDiceLand()
    {
        PlaySFX(diceLand);
    }

    /// <summary>
    /// Play special sound for rolling a six
    /// </summary>
    public void PlayDiceSix()
    {
        PlaySFX(diceSix);
    }

    /// <summary>
    /// Play piece movement sound (use during piece animation)
    /// </summary>
    public void PlayPieceMove()
    {
        PlaySFX(pieceMove);
    }

    /// <summary>
    /// Play piece placement sound (use when piece reaches destination)
    /// </summary>
    public void PlayPiecePlace()
    {
        PlaySFX(piecePlace);
    }

    /// <summary>
    /// Play piece pickup sound (use when selecting a piece)
    /// </summary>
    public void PlayPiecePickup()
    {
        PlaySFX(piecePickup);
    }

    /// <summary>
    /// Play piece capture sound (use when capturing opponent's piece)
    /// </summary>
    public void PlayPieceCapture()
    {
        PlaySFX(pieceCapture);
    }

    /// <summary>
    /// Play piece finish sound (use when piece reaches home)
    /// </summary>
    public void PlayPieceFinish()
    {
        PlaySFX(pieceFinish);
    }

    /// <summary>
    /// Play turn start notification sound
    /// </summary>
    public void PlayTurnStart()
    {
        PlaySFX(turnStart);
    }

    /// <summary>
    /// Play invalid move sound (use when player tries invalid action)
    /// </summary>
    public void PlayInvalidMove()
    {
        PlaySFX(invalidMove);
    }

    /// <summary>
    /// Play button click sound (use for UI interactions)
    /// </summary>
    public void PlayButtonClick()
    {
        PlaySFX(buttonClick);
    }

    /// <summary>
    /// Play game win sound (use when player wins the game)
    /// </summary>
    public void PlayGameWin()
    {
        PlaySFX(gameWin);
    }

    #endregion

    #region Music Control

    /// <summary>
    /// Play background music (loops automatically)
    /// </summary>
    public void PlayBackgroundMusic()
    {
        if (backgroundMusic == null || musicSource == null)
        {
            return;
        }

        musicSource.clip = backgroundMusic;
        musicSource.volume = masterVolume * musicVolume;
        musicSource.Play();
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

    /// <summary>
    /// Check if background music is playing
    /// </summary>
    public bool IsMusicPlaying()
    {
        return musicSource != null && musicSource.isPlaying;
    }

    #endregion

    #region Volume Control

    /// <summary>
    /// Set master volume (0-1)
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateVolume();
    }

    /// <summary>
    /// Set SFX volume (0-1)
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateVolume();
    }

    /// <summary>
    /// Set music volume (0-1)
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateVolume();
    }

    /// <summary>
    /// Get current master volume
    /// </summary>
    public float GetMasterVolume()
    {
        return masterVolume;
    }

    /// <summary>
    /// Get current SFX volume
    /// </summary>
    public float GetSFXVolume()
    {
        return sfxVolume;
    }

    /// <summary>
    /// Get current music volume
    /// </summary>
    public float GetMusicVolume()
    {
        return musicVolume;
    }

    /// <summary>
    /// Mute all audio
    /// </summary>
    public void MuteAll(bool mute)
    {
        sfxSource.mute = mute;
        musicSource.mute = mute;
    }

    /// <summary>
    /// Mute only SFX
    /// </summary>
    public void MuteSFX(bool mute)
    {
        sfxSource.mute = mute;
    }

    /// <summary>
    /// Mute only music
    /// </summary>
    public void MuteMusic(bool mute)
    {
        musicSource.mute = mute;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Play a sound effect with volume control
    /// </summary>
    private void PlaySFX(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, masterVolume * sfxVolume);
    }

    /// <summary>
    /// Update audio source volume
    /// </summary>
    private void UpdateVolume()
    {
        sfxSource.volume = masterVolume * sfxVolume;
        musicSource.volume = masterVolume * musicVolume;
    }

    #endregion

    #region Editor Helpers

#if UNITY_EDITOR
    [ContextMenu("Auto-Assign Audio Clips")]
    private void AutoAssignAudioClips()
    {
        string basePath = "Assets/MiniGames/ludo/Audio/SFX/";

        diceRoll = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "dice_roll.wav");
        diceLand = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "dice_land.wav");
        diceSix = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "dice_six.wav");
        
        pieceMove = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "piece_move.wav");
        piecePlace = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "piece_place.wav");
        piecePickup = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "piece_pickup.wav");
        pieceCapture = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "piece_capture.wav");
        pieceFinish = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "piece_finish.wav");
        
        turnStart = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "turn_start.wav");
        invalidMove = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "invalid_move.wav");
        buttonClick = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "button_click.wav");
        gameWin = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(basePath + "game_win.wav");

        // Load background music
        backgroundMusic = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MiniGames/ludo/Audio/Music/ludo_background_music.mp3");

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log("[Ludo Audio] All audio clips auto-assigned!");
    }
#endif

    #endregion
}
