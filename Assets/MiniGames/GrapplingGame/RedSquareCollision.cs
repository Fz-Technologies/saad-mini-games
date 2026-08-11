namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using System.Collections;

    public class RedSquareCollision : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleSpawner particleSpawner;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private PlayerDeathEffect deathEffect;
        [SerializeField] private DeathZone deathZone;
        
        private bool hasCollided = false;
        
        void OnTriggerEnter2D(Collider2D other)
        {
            // Component-based detection instead of tags
            if (other.GetComponent<GrapplingHook>() != null && !hasCollided)
            {
                hasCollided = true;
                
                // Play death sound
                if (audioManager != null)
                {
                    audioManager.PlayRedSquare();
                }
                
                // Spawn red particles
                if (particleSpawner != null)
                {
                    particleSpawner.SpawnHitParticles(transform.position, Color.red);
                }
                
                // Camera shake based on player velocity
                Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
                if (playerRb != null && cameraShake != null)
                {
                    float velocity = playerRb.linearVelocity.magnitude;
                    float shakeIntensity = Mathf.Clamp(velocity * 0.04f, 0.15f, 0.5f);
                    cameraShake.Shake(shakeIntensity, 0.25f);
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
                
                // Kill player immediately - don't wait for animation
                KillPlayer(other.gameObject);
                
                // Destroy this red square after short delay
                Destroy(gameObject, 0.3f);
            }
        }
        
        void KillPlayer(GameObject player)
        {
            // Explode player into pieces
            if (deathEffect != null)
            {
                deathEffect.ExplodePlayer(player);
            }
            
            // Trigger death through DeathZone to show revive panel first
            if (deathZone != null)
            {
                // Pause time for death effect
                Time.timeScale = 0f;
                
                // Show revive panel with circular countdown
                if (deathZone.revivePanel != null)
                {
                    deathZone.revivePanel.SetActive(true);
                    
                    // Start circular countdown timer
                    if (deathZone.circularCountdownTimer != null)
                    {
                        deathZone.circularCountdownTimer.StartCountdown(() => {
                            // When countdown ends, show game over panel
                            if (deathZone.revivePanel != null)
                            {
                                deathZone.revivePanel.SetActive(false);
                            }
                            if (deathZone.gameOverPanel != null)
                            {
                                deathZone.gameOverPanel.SetActive(true);
                            }
                        });
                    }
                    else
                    {
                        // Fallback: show game over after 5 seconds
                        StartCoroutine(ShowGameOverAfterDelay(5f));
                    }
                }
                else
                {
                    // Fallback: show game over panel immediately
                    if (deathZone.gameOverPanel != null)
                    {
                        deathZone.gameOverPanel.SetActive(true);
                    }
                }
            }
        }
        
        System.Collections.IEnumerator ShowGameOverAfterDelay(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (deathZone != null)
            {
                if (deathZone.revivePanel != null)
                {
                    deathZone.revivePanel.SetActive(false);
                }
                if (deathZone.gameOverPanel != null)
                {
                    deathZone.gameOverPanel.SetActive(true);
                }
            }
        }
        
        public void SetReferences(AudioManager am, ParticleSpawner ps, CameraShake cs, PlayerDeathEffect de, DeathZone dz)
        {
            audioManager = am;
            particleSpawner = ps;
            cameraShake = cs;
            deathEffect = de;
            deathZone = dz;
        }
    }
}
