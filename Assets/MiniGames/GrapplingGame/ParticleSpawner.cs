namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class ParticleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject hitParticlesPrefab;
        
        public void SpawnHitParticles(Vector3 position, Color color)
        {
            if (hitParticlesPrefab != null)
            {
                GameObject particles = Instantiate(hitParticlesPrefab, position, Quaternion.identity);
                ParticleSystem ps = particles.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    // Set particle color
                    var main = ps.main;
                    main.startColor = color;
                    
                    // Make particles bigger and scatter more
                    main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.8f);
                    main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 15f);
                    main.gravityModifier = 2f; // Make particles fall faster
                    
                    // Increase particle count
                    var emission = ps.emission;
                    emission.rateOverTime = 0;
                    emission.SetBursts(new ParticleSystem.Burst[] {
                        new ParticleSystem.Burst(0f, 50, 100) // Burst 50-100 particles
                    });
                    
                    // Wider spread
                    var shape = ps.shape;
                    shape.angle = 45f; // Wider cone angle
                    
                    ps.Play();
                }
                Destroy(particles, 3f); // Longer lifetime for falling particles
            }
        }
        
        // Overload for backward compatibility
        public void SpawnHitParticles(Vector3 position)
        {
            SpawnHitParticles(position, Color.white);
        }
    }
}
