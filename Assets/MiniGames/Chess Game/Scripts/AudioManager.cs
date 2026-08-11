namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections;
    using System.IO;

    /// <summary>
    /// Manages all audio playback for the chess game
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        private AudioSource audioSource;
        private AudioSource musicSource; // Separate source for background music
        private AudioClip moveSound;
        private AudioClip captureSound;
        private AudioClip castlingSound;
        private AudioClip checkSound;
        private AudioClip checkmateSound;
        private AudioClip backgroundMusic;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.playOnAwake = false;
            
            // Create separate audio source for background music
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.3f; // Lower volume for background music
        }

        private void Start()
        {
            StartCoroutine(LoadAudioClips());
        }

        private IEnumerator LoadAudioClips()
        {
            // Load from StreamingAssets (works on all platforms including mobile)
            string basePath = Path.Combine(Application.streamingAssetsPath, "Audio");
            
            yield return LoadAudioClip(Path.Combine(basePath, "move.wav"), clip => moveSound = clip);
            yield return LoadAudioClip(Path.Combine(basePath, "capture.wav"), clip => captureSound = clip);
            yield return LoadAudioClip(Path.Combine(basePath, "castling.wav"), clip => castlingSound = clip);
            yield return LoadAudioClip(Path.Combine(basePath, "check.wav"), clip => checkSound = clip);
            yield return LoadAudioClip(Path.Combine(basePath, "checkmate.wav"), clip => checkmateSound = clip);
            
            // Load background music
            yield return LoadAudioClip(Path.Combine(basePath, "chess_background_music.mp3"), clip => {
                backgroundMusic = clip;
                if (backgroundMusic != null)
                {
                    PlayBackgroundMusic();
                }
            }, AudioType.MPEG);
            
            Debug.Log($"AudioManager: Loaded sounds - Move: {moveSound != null}, Capture: {captureSound != null}, Castling: {castlingSound != null}, Check: {checkSound != null}, Checkmate: {checkmateSound != null}, Music: {backgroundMusic != null}");
        }

        private IEnumerator LoadAudioClip(string path, System.Action<AudioClip> callback, AudioType audioType = AudioType.WAV)
        {
            string url;
            
            // On Android, StreamingAssets is inside the APK, use different URL format
            #if UNITY_ANDROID && !UNITY_EDITOR
                url = path; // On Android, streamingAssetsPath already returns the correct URL
            #else
                // On other platforms, convert to file:/// URL
                if (!File.Exists(path))
                {
                    Debug.LogWarning($"Audio file not found: {path}");
                    yield break;
                }
                url = "file:///" + path.Replace("\\", "/");
            #endif
            
            using (UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(url, audioType))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    AudioClip clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(www);
                    if (clip != null)
                    {
                        callback?.Invoke(clip);
                        Debug.Log($"Successfully loaded audio: {Path.GetFileName(path)}");
                    }
                    else
                    {
                        Debug.LogError($"Failed to get audio clip from: {path}");
                    }
                }
                else
                {
                    Debug.LogError($"Failed to load audio: {path} - {www.error}");
                }
            }
        }

        public void PlayMoveSound()
        {
            if (moveSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(moveSound, 0.5f);
            }
        }

        public void PlayCaptureSound()
        {
            if (captureSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(captureSound, 0.6f);
            }
        }

        public void PlayCastlingSound()
        {
            if (castlingSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(castlingSound, 0.5f);
            }
        }

        public void PlayCheckSound()
        {
            if (checkSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(checkSound, 0.7f);
            }
        }

        public void PlayCheckmateSound()
        {
            if (checkmateSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(checkmateSound, 0.8f);
            }
        }
        
        public void PlayBackgroundMusic()
        {
            if (backgroundMusic != null && musicSource != null && !musicSource.isPlaying)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
                Debug.Log("Started playing background music");
            }
        }
        
        public void StopBackgroundMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }
        
        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
            {
                musicSource.volume = Mathf.Clamp01(volume);
            }
        }
    }
}
