using UnityEngine;

namespace TowerGame
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Clips")]
    public AudioClip perfectPlaceSound;
    public AudioClip[] blockPlaceSounds; // Array for multiple place sounds
    public AudioClip pieceFallSound;
    public AudioClip tapSound;
    public AudioClip reviveSound;
    public AudioClip gameOverSound;
    public AudioClip cameraZoomSound;
    public AudioClip blockMoveSound;
    public AudioClip buttonClickSound;
    public AudioClip backgroundMusic;

    [Header("Audio Sources")]
    private AudioSource sfxSource;
    private AudioSource musicSource;
    private AudioSource loopSource;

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

        // Create audio sources
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        loopSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        loopSource.playOnAwake = false;
        loopSource.loop = true;
    }

    void Start()
    {
        // Play background music
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.volume = 0.5f;
            musicSource.Play();
        }
    }

    public void PlayPerfectPlace()
    {
        PlaySound(perfectPlaceSound, 1f);
    }

    public void PlayBlockPlace()
    {
        // Play a random block place sound from the array
        if (blockPlaceSounds != null && blockPlaceSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, blockPlaceSounds.Length);
            AudioClip randomClip = blockPlaceSounds[randomIndex];
            PlaySound(randomClip, 0.7f);
        }
    }

    public void PlayPieceFall()
    {
        PlaySound(pieceFallSound, 0.5f);
    }

    public void PlayTap()
    {
        PlaySound(tapSound, 0.4f);
    }

    public void PlayRevive()
    {
        PlaySound(reviveSound, 0.8f);
    }

    public void PlayGameOver()
    {
        PlaySound(gameOverSound, 0.8f);
    }

    public void PlayCameraZoom()
    {
        PlaySound(cameraZoomSound, 0.6f);
    }

    public void PlayButtonClick()
    {
        PlaySound(buttonClickSound, 0.5f);
    }

    public void PlayBlockMoveLoop()
    {
        if (blockMoveSound != null && !loopSource.isPlaying)
        {
            loopSource.clip = blockMoveSound;
            loopSource.volume = 0.3f;
            loopSource.Play();
        }
    }

    public void StopBlockMoveLoop()
    {
        loopSource.Stop();
    }

    private void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
}
