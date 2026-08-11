using UnityEngine;

namespace MiniGame_BallJumper
{
    /// <summary>
    /// Controls particle effects for player movement, collisions, and launches
    /// </summary>
    public class PlayerParticleController : MonoBehaviour
    {
        [Header("Particle Systems")]
        public ParticleSystem launchParticles;
        public ParticleSystem collisionParticles;
        public ParticleSystem movementParticles;
        
        private Rigidbody2D rb;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        /// <summary>
        /// Spawns particles when player launches
        /// </summary>
        public void SpawnLaunchParticles()
        {
            if (launchParticles != null)
            {
                launchParticles.Play();
            }
            
            // Spawn extra burst particles for more juice
            ParticleSpawner.CreateParticleEffect(
                transform.position, 
                new Color(1f, 1f, 0.5f), 
                25, 
                0.12f
            );
        }

        /// <summary>
        /// Spawns particles on collision
        /// </summary>
        public void SpawnCollisionParticles()
        {
            if (collisionParticles != null)
            {
                collisionParticles.Play();
            }
            
            // Spawn extra impact particles
            ParticleSpawner.CreateParticleEffect(
                transform.position, 
                new Color(0.8f, 0.9f, 1f), 
                20, 
                0.1f
            );
        }
    }
}
