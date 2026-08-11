namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using System.Collections;

    public class GreenSquareCollision : MonoBehaviour
    {
        [SerializeField] private int scoreValue = 100;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleSpawner particleSpawner;
        [SerializeField] private CameraShake cameraShake;
        
        private bool hasCollided = false;
        
        void OnTriggerEnter2D(Collider2D other)
        {
            // Component-based detection instead of tags
            if (other.GetComponent<GrapplingHook>() != null && !hasCollided)
            {
                hasCollided = true;
                
                // Add bonus score
                if (scoreManager != null)
                {
                    scoreManager.AddScore(scoreValue);
                }
                
                // Play sound
                if (audioManager != null)
                {
                    audioManager.PlayGreenSquare();
                }
                
                // Spawn yellow particles
                if (particleSpawner != null)
                {
                    particleSpawner.SpawnHitParticles(transform.position, Color.yellow);
                }
                
                // Camera shake based on player velocity
                Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
                if (playerRb != null && cameraShake != null)
                {
                    float velocity = playerRb.linearVelocity.magnitude;
                    float shakeIntensity = Mathf.Clamp(velocity * 0.03f, 0.1f, 0.4f);
                    cameraShake.Shake(shakeIntensity, 0.2f);
                }
                
                // Disable collider immediately to prevent multiple collisions
                Collider2D collider = GetComponent<Collider2D>();
                if (collider != null)
                {
                    collider.enabled = false;
                }
                
                // Enable animator to play animation once
                Animator animator = GetComponent<Animator>();
                if (animator != null)
                {
                    animator.enabled = true;
                }
                
                // Destroy after animation (0.5 seconds)
                StartCoroutine(DestroyAfterAnimation());
            }
        }
        
        IEnumerator DestroyAfterAnimation()
        {
            yield return new WaitForSeconds(0.5f);
            Destroy(gameObject);
        }
        
        public void SetReferences(ScoreManager sm, AudioManager am, ParticleSpawner ps, CameraShake cs)
        {
            scoreManager = sm;
            audioManager = am;
            particleSpawner = ps;
            cameraShake = cs;
        }
    }
}
