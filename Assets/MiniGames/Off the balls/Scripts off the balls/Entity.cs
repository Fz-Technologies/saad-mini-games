namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Base class for all entities (orbs) that the player can interact with
    /// SETUP: Attach to entity prefabs with CircleCollider2D (set as Trigger)
    /// </summary>
    public class Entity : MonoBehaviour
    {
        [Header("Entity Type")]
        public EntityType entityType = EntityType.Booster;
        
        [Header("Booster Settings")]
        public float boostForce = 30f; // Increased from 15 - much stronger boost!
        
        [Header("Random Entity Settings")]
        public float randomLaunchForce = 35f; // Increased from 20
        
        [Header("Healer Settings")]
        public int healAmount = 1;
        
        [Header("Golden Settings")]
        public int bonusPoints = 100;
        
        [Header("Effects")]
        public GameObject particleEffectPrefab;
        public float screenShakeDuration = 0.15f;
        public float screenShakeMagnitude = 0.2f;
        public Animator animator; // Reference to animator for explosion animation
        
        [Header("Audio")]
        public AudioClip hitSound;
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private JuiceManager juiceManager;

        private void Start()
        {
            // Get animator if not assigned
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
            
            // Disable animator for all entities except Magnet (only Magnet loops continuously)
            if (animator != null && entityType != EntityType.Magnet)
            {
                animator.enabled = false;
            }
        }
        
        /// <summary>
        /// Sets manager references (called by spawner)
        /// </summary>
        public void SetReferences(GameManager gm, AudioManager am, JuiceManager jm)
        {
            gameManager = gm;
            audioManager = am;
            juiceManager = jm;
        }

        /// <summary>
        /// Handles collision with the player
        /// </summary>
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Component-based detection instead of tags
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player == null) return;
            
            // Spawn player collision particles
            if (player.particleController != null)
            {
                player.particleController.SpawnCollisionParticles();
            }
            
            // Spawn colorful particles based on entity type
            SpawnEntityParticles();
            
            // Play explosion animation for all entities except Magnet
            if (animator != null && entityType != EntityType.Magnet)
            {
                animator.enabled = true;
                // Play the default state (which is the explosion animation)
                animator.Play(0, 0, 0f);
            }
            
            // Apply entity-specific effect
            ApplyEffect(player);
            
            // Play entity-specific sound through AudioManager
            if (audioManager != null)
            {
                audioManager.PlayEntityHitSound(entityType);
            }
            
            // FIXED: Use particle pool for better performance and memory management
            if (particleEffectPrefab != null)
            {
                ParticlePool.Get(particleEffectPrefab, transform.position, Quaternion.identity);
            }
            
            // Trigger screen shake with varying intensity
            if (juiceManager != null)
            {
                float shakeMagnitude = entityType == EntityType.Golden ? 0.4f : screenShakeMagnitude;
                juiceManager.TriggerScreenShake(screenShakeDuration, shakeMagnitude);
            }
            
            // Destroy the entity after a short delay to let animation play
            Destroy(gameObject, 0.5f);
        }
        
        /// <summary>
        /// Spawns colorful particles based on entity type
        /// </summary>
        private void SpawnEntityParticles()
        {
            Color particleColor = Color.white;
            int particleCount = 40;
            float particleSize = 0.15f;
            
            switch (entityType)
            {
                case EntityType.Booster:
                    particleColor = new Color(0.2f, 0.5f, 1f); // Blue
                    particleCount = 50;
                    break;
                case EntityType.Spike:
                    particleColor = new Color(1f, 0.2f, 0.2f); // Red
                    particleCount = 60;
                    particleSize = 0.2f;
                    break;
                case EntityType.Random:
                    particleColor = new Color(0.8f, 0.3f, 1f); // Purple
                    particleCount = 45;
                    break;
                case EntityType.Healer:
                    particleColor = new Color(1f, 0.4f, 0.8f); // Pink
                    particleCount = 55;
                    break;
                case EntityType.Golden:
                    particleColor = new Color(1f, 0.9f, 0.2f); // Gold
                    particleCount = 80;
                    particleSize = 0.25f;
                    break;
            }
            
            // Create multiple particle bursts for extra juice
            for (int i = 0; i < 2; i++)
            {
                Vector3 offset = Random.insideUnitCircle * 0.3f;
                ParticleSpawner.CreateParticleEffect(
                    transform.position + offset, 
                    particleColor, 
                    particleCount / 2, 
                    particleSize
                );
            }
        }

        /// <summary>
        /// Applies the entity-specific effect based on type
        /// </summary>
        private void ApplyEffect(PlayerController player)
        {
            switch (entityType)
            {
                case EntityType.Booster:
                    ApplyBoosterEffect(player);
                    break;
                    
                case EntityType.Spike:
                    ApplySpikeEffect(player);
                    break;
                    
                case EntityType.Random:
                    ApplyRandomEffect(player);
                    break;
                    
                case EntityType.Healer:
                    ApplyHealerEffect(player);
                    break;
                    
                case EntityType.Golden:
                    ApplyGoldenEffect(player);
                    break;
            }
        }

        /// <summary>
        /// Booster: Gives STRONG upward velocity boost and resets jump
        /// </summary>
        private void ApplyBoosterEffect(PlayerController player)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Reset velocity completely and apply STRONG upward boost
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(Vector2.up * boostForce, ForceMode2D.Impulse);
            }
            
            player.ResetJump();
        }

        /// <summary>
        /// Spike: Instantly kills the player (does NOT reset jump)
        /// </summary>
        private void ApplySpikeEffect(PlayerController player)
        {
            player.DisappearAndDie(); // Instant kill
            
            // Stronger screen shake for death
            if (juiceManager != null)
            {
                juiceManager.TriggerScreenShake(0.5f, 0.8f);
            }
        }

        /// <summary>
        /// Random: Resets jump and launches player STRAIGHT UP with slight random angle
        /// </summary>
        private void ApplyRandomEffect(PlayerController player)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Generate random angle between 70 and 110 degrees (mostly upward)
                float randomAngle = Random.Range(70f, 110f) * Mathf.Deg2Rad;
                Vector2 randomDirection = new Vector2(
                    Mathf.Cos(randomAngle),
                    Mathf.Sin(randomAngle)
                );
                
                // Reset velocity and apply strong upward force
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(randomDirection * randomLaunchForce, ForceMode2D.Impulse);
            }
            
            player.ResetJump();
        }

        /// <summary>
        /// Healer: Resets jump and gives STRONG upward boost
        /// </summary>
        private void ApplyHealerEffect(PlayerController player)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Give strong upward boost
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(Vector2.up * boostForce, ForceMode2D.Impulse);
            }
            
            player.ResetJump();
        }

        /// <summary>
        /// Golden: Adds massive bonus points, resets jump, and gives STRONG upward boost
        /// </summary>
        private void ApplyGoldenEffect(PlayerController player)
        {
            if (gameManager != null)
            {
                gameManager.AddBonusPoints(bonusPoints);
            }
            
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Give strong upward boost
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(Vector2.up * boostForce * 1.2f, ForceMode2D.Impulse);
            }
            
            player.ResetJump();
        }
    }

    /// <summary>
    /// Enum defining all entity types
    /// </summary>
    public enum EntityType
    {
        Booster,  // Blue - gives upward boost
        Spike,    // Green - instant kill
        Random,   // Purple - random direction launch
        Healer,   // Pink - restores HP
        Golden,   // Gold - bonus points
        Magnet    // Black - pulls player in and kills
    }
}
