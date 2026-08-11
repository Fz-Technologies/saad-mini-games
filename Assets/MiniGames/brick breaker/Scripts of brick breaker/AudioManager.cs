namespace MiniGame_BrickBreaker
{
    using UnityEngine;

    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        
        [Header("Audio Sources")]
        private AudioSource sfxSource;
        private AudioSource musicSource;
        
        [Header("Background Music")]
        public AudioClip backgroundMusic;
        
        [Header("Brick Hit Sounds")]
        public AudioClip brickNormalHit;
        public AudioClip brickMediumHit;
        public AudioClip brickHardHit;
        public AudioClip brickUnbreakableHit;
        
        [Header("Brick Break Sounds")]
        public AudioClip brickNormalBreak;
        public AudioClip brickMediumBreak;
        public AudioClip brickHardBreak;
        public AudioClip brickExplosiveBreak;
        public AudioClip brickDuplicateBreak;
        
        [Header("Other Sounds")]
        public AudioClip wallBounce;
        public AudioClip paddleHit;
        public AudioClip combo3;
        public AudioClip combo5;
        public AudioClip waveComplete;
        public AudioClip gameOver;
        public AudioClip ballLost;
        
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            // Setup SFX AudioSource
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            
            // Setup Music AudioSource
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.3f;
        }
        
        void Start()
        {
            // Load and play background music from Resources
            if (backgroundMusic == null)
            {
                backgroundMusic = Resources.Load<AudioClip>("BrickBreaker/Audio/BrickBreaker_BGM");
            }
            
            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.Play();
                Debug.Log("Brick Breaker background music started");
            }
        }
        
        public static AudioManager Instance => instance;
        
        public void PlayBrickHit(BrickType brickType)
        {
            AudioClip clip = null;
            float volume = 0.6f;
            
            switch (brickType)
            {
                case BrickType.Normal:
                    clip = brickNormalHit;
                    break;
                case BrickType.Medium:
                    clip = brickMediumHit;
                    volume = 0.65f;
                    break;
                case BrickType.Hard:
                    clip = brickHardHit;
                    volume = 0.7f;
                    break;
                case BrickType.Unbreakable:
                    clip = brickUnbreakableHit;
                    volume = 0.75f;
                    break;
                case BrickType.Explosive:
                    clip = brickNormalHit; // Use normal hit for explosive
                    break;
                case BrickType.DuplicateBall:
                    clip = brickNormalHit; // Use normal hit for duplicate
                    break;
            }
            
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
            
            // Very subtle vibration on hit (reduced from 3ms to 1ms)
            Vibrate(1);
        }
        
        public void PlayBrickDestroy(BrickType brickType)
        {
            AudioClip clip = null;
            float volume = 0.7f;
            
            switch (brickType)
            {
                case BrickType.Normal:
                    clip = brickNormalBreak;
                    break;
                case BrickType.Medium:
                    clip = brickMediumBreak;
                    volume = 0.75f;
                    break;
                case BrickType.Hard:
                    clip = brickHardBreak;
                    volume = 0.8f;
                    break;
                case BrickType.Explosive:
                    clip = brickExplosiveBreak;
                    volume = 0.9f;
                    break;
                case BrickType.DuplicateBall:
                    clip = brickDuplicateBreak;
                    volume = 0.85f;
                    break;
            }
            
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
            
            // Gentle vibration on destroy (reduced: explosive 12→3ms, normal 5→2ms)
            int vibrationMs = brickType == BrickType.Explosive ? 3 : 2;
            Vibrate(vibrationMs);
        }
        
        public void PlayWallBounce()
        {
            if (wallBounce != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(wallBounce, 0.4f);
            }
            // Reduced from 2ms to 1ms
            Vibrate(1);
        }
        
        public void PlayPaddleHit()
        {
            if (paddleHit != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(paddleHit, 0.5f);
            }
            // Reduced from 4ms to 2ms
            Vibrate(2);
        }
        
        public void PlayCombo(int comboCount)
        {
            if (comboCount >= 5 && combo5 != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(combo5, 0.8f);
                // Reduced from 10ms to 4ms
                Vibrate(4);
            }
            else if (comboCount >= 3 && combo3 != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(combo3, 0.7f);
                // Reduced from 6ms to 3ms
                Vibrate(3);
            }
        }
        
        public void PlayWaveComplete()
        {
            if (waveComplete != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(waveComplete, 0.9f);
            }
            // Reduced from 15ms to 5ms
            Vibrate(5);
        }
        
        public void PlayGameOver()
        {
            if (gameOver != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(gameOver, 0.8f);
            }
            // Reduced from 25ms to 8ms
            Vibrate(8);
        }
        
        public void PlayBallLost()
        {
            if (ballLost != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(ballLost, 0.6f);
            }
            // Reduced from 8ms to 3ms
            Vibrate(3);
        }
        
        private void Vibrate(long milliseconds)
        {
            #if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    {
                        using (AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                        {
                            vibrator.Call("vibrate", milliseconds);
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Vibration failed: {e.Message}");
            }
            #elif UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
            #endif
        }
    }
}
