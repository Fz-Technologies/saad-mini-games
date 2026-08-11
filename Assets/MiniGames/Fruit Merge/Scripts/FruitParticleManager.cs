using UnityEngine;

namespace FruitMerge
{
    /// <summary>
    /// Manages particle effects for fruit merging with object pooling for optimization
    /// </summary>
    public class FruitParticleManager : MonoBehaviour
    {
        private static FruitParticleManager instance;
        
        [Header("Particle Pool Settings")]
        [SerializeField] private GameObject particlePrefab;
        [SerializeField] private int poolSize = 10;
        
        private ParticleSystem[] particlePool;
        private int currentPoolIndex = 0;
        
        private void Awake()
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
            
            InitializePool();
        }
        
        /// <summary>
        /// Initialize particle system pool to avoid instantiation during gameplay
        /// </summary>
        private void InitializePool()
        {
            if (particlePrefab == null)
            {
                Debug.LogError("[FruitParticleManager] Particle prefab not assigned!");
                return;
            }
            
            particlePool = new ParticleSystem[poolSize];
            
            for (int i = 0; i < poolSize; i++)
            {
                GameObject particleObj = Instantiate(particlePrefab, transform);
                particleObj.SetActive(false);
                particlePool[i] = particleObj.GetComponent<ParticleSystem>();
                
                if (particlePool[i] == null)
                {
                    Debug.LogError("[FruitParticleManager] Particle prefab must have a ParticleSystem component!");
                }
            }
            
            Debug.Log($"[FruitParticleManager] Initialized particle pool with {poolSize} particles");
        }
        
        /// <summary>
        /// Play particle effect at merge position with fruit color
        /// </summary>
        public static void PlayMergeEffect(Vector3 position, Color fruitColor)
        {
            if (instance == null || instance.particlePool == null)
            {
                Debug.LogWarning("[FruitParticleManager] Particle manager not initialized!");
                return;
            }
            
            // Get next particle from pool (circular)
            ParticleSystem ps = instance.particlePool[instance.currentPoolIndex];
            instance.currentPoolIndex = (instance.currentPoolIndex + 1) % instance.poolSize;
            
            if (ps == null) return;
            
            // Stop if already playing
            if (ps.isPlaying)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            
            // Position the particle system
            ps.transform.position = position;
            ps.gameObject.SetActive(true);
            
            // Set particle color to match fruit
            var main = ps.main;
            main.startColor = fruitColor;
            
            // Play the effect
            ps.Play();
            
            // Auto-disable after duration
            instance.StartCoroutine(instance.DisableAfterDuration(ps, main.duration + main.startLifetime.constantMax));
        }
        
        private System.Collections.IEnumerator DisableAfterDuration(ParticleSystem ps, float duration)
        {
            yield return new WaitForSeconds(duration);
            
            if (ps != null)
            {
                ps.gameObject.SetActive(false);
            }
        }
    }
}
