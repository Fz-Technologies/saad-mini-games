namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class AudioManager : MonoBehaviour
    {
        // Removed singleton to avoid conflicts with other mini-games
        
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        
        [Header("Sound Effects")]
        [SerializeField] private AudioClip grappleCollectSound;
        [SerializeField] private AudioClip greenSquareSound;
        [SerializeField] private AudioClip redSquareSound;
        [SerializeField] private AudioClip gameOverSound;
        
        [Header("Music")]
        [SerializeField] private AudioClip backgroundMusic;
        
        void Start()
        {
            // Play background music on loop
            if (musicSource != null && backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.loop = true;
                musicSource.volume = 0.4f;
                musicSource.Play();
            }
        }
        
        public void PlayGrappleCollect()
        {
            PlaySound(grappleCollectSound, 0.6f);
        }
        
        public void PlayGreenSquare()
        {
            PlaySound(greenSquareSound, 0.7f);
        }
        
        public void PlayRedSquare()
        {
            PlaySound(redSquareSound, 0.8f);
        }
        
        public void PlayGameOver()
        {
            PlaySound(gameOverSound, 0.9f);
        }
        
        void PlaySound(AudioClip clip, float volume)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }
    }
}
