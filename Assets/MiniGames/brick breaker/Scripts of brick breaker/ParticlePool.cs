namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Object pooling system for particle systems to reduce instantiation overhead
    /// </summary>
    public class ParticlePool : MonoBehaviour
    {
        private static ParticlePool instance;
        public static ParticlePool Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject poolObj = new GameObject("ParticlePool");
                    instance = poolObj.AddComponent<ParticlePool>();
                    // REMOVED DontDestroyOnLoad - this is a mini game, should be isolated
                }
                return instance;
            }
        }

        // Separate pools for different particle types
        private Queue<GameObject> dustPool = new Queue<GameObject>();
        private Queue<GameObject> sparkPool = new Queue<GameObject>();
        private Queue<GameObject> tinyDustPool = new Queue<GameObject>();
        
        private int initialPoolSize = 30;
        private int maxPoolSize = 100;
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                // REMOVED DontDestroyOnLoad - particles clean up when scene unloads
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        private void OnDestroy()
        {
            // Clean up singleton reference when scene unloads
            if (instance == this)
            {
                instance = null;
            }
        }

        public GameObject GetDustParticle()
        {
            return GetOrCreateParticle(dustPool, "DustParticles");
        }

        public GameObject GetSparkParticle()
        {
            return GetOrCreateParticle(sparkPool, "SparkParticles");
        }

        public GameObject GetTinyDustParticle()
        {
            return GetOrCreateParticle(tinyDustPool, "TinyDust");
        }

        private GameObject GetOrCreateParticle(Queue<GameObject> pool, string name)
        {
            GameObject particle = null;
            
            // Try to get from pool
            while (pool.Count > 0)
            {
                particle = pool.Dequeue();
                if (particle != null && !particle.activeInHierarchy)
                {
                    particle.SetActive(true);
                    return particle;
                }
            }
            
            // Create new if pool is empty
            particle = new GameObject(name);
            particle.AddComponent<ParticleSystem>();
            particle.AddComponent<PooledParticle>().pool = pool;
            return particle;
        }

        public void ReturnToPool(GameObject particle, Queue<GameObject> pool)
        {
            if (particle == null) return;
            
            // Check pool size limit
            if (pool.Count < maxPoolSize)
            {
                particle.SetActive(false);
                particle.transform.SetParent(transform);
                pool.Enqueue(particle);
            }
            else
            {
                Destroy(particle);
            }
        }
    }

    /// <summary>
    /// Component attached to pooled particles to handle auto-return
    /// </summary>
    public class PooledParticle : MonoBehaviour
    {
        public Queue<GameObject> pool;
        private ParticleSystem ps;
        private float returnDelay = 1f;
        private float timer;

        private void Awake()
        {
            ps = GetComponent<ParticleSystem>();
        }

        private void OnEnable()
        {
            timer = returnDelay;
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f || (ps != null && !ps.IsAlive()))
            {
                ParticlePool.Instance.ReturnToPool(gameObject, pool);
            }
        }
    }
}
