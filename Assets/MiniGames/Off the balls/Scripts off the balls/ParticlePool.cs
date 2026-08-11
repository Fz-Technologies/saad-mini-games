namespace MiniGame_BallJumper
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Simple particle pool to prevent excessive instantiation/destruction
    /// FIXED: Reduces garbage collection pressure and improves performance
    /// </summary>
    public class ParticlePool : MonoBehaviour
    {
        private static ParticlePool instance;
        private Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();
        
        private const int INITIAL_POOL_SIZE = 20;
        private const int MAX_POOL_SIZE = 50;
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Get a pooled particle effect or create new if needed
        /// </summary>
        public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (instance == null)
            {
                GameObject poolObj = new GameObject("ParticlePool");
                instance = poolObj.AddComponent<ParticlePool>();
            }
            
            string key = prefab.name;
            
            // Create pool if doesn't exist
            if (!instance.poolDictionary.ContainsKey(key))
            {
                instance.poolDictionary[key] = new Queue<GameObject>();
            }
            
            Queue<GameObject> pool = instance.poolDictionary[key];
            
            // Try to get from pool
            GameObject obj = null;
            while (pool.Count > 0 && obj == null)
            {
                obj = pool.Dequeue();
            }
            
            // Create new if pool was empty
            if (obj == null)
            {
                obj = Instantiate(prefab, instance.transform);
            }
            
            // Setup object
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            
            // Auto-return to pool after particle lifetime
            ParticleSystem ps = obj.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                instance.StartCoroutine(instance.ReturnToPoolAfterDelay(obj, key, ps.main.duration + 1f));
            }
            else
            {
                // Fallback for non-particle objects
                instance.StartCoroutine(instance.ReturnToPoolAfterDelay(obj, key, 2f));
            }
            
            return obj;
        }
        
        /// <summary>
        /// Return object to pool after delay
        /// </summary>
        private System.Collections.IEnumerator ReturnToPoolAfterDelay(GameObject obj, string key, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (obj != null)
            {
                Return(obj, key);
            }
        }
        
        /// <summary>
        /// Return object to pool
        /// </summary>
        private static void Return(GameObject obj, string key)
        {
            if (instance == null || obj == null) return;
            
            obj.SetActive(false);
            
            // Only pool if under max size
            if (instance.poolDictionary.ContainsKey(key))
            {
                Queue<GameObject> pool = instance.poolDictionary[key];
                
                if (pool.Count < MAX_POOL_SIZE)
                {
                    pool.Enqueue(obj);
                }
                else
                {
                    Destroy(obj); // Destroy excess objects
                }
            }
            else
            {
                Destroy(obj);
            }
        }
        
        /// <summary>
        /// Clear all pools (call on scene unload)
        /// </summary>
        public static void ClearAll()
        {
            if (instance == null) return;
            
            foreach (var pool in instance.poolDictionary.Values)
            {
                while (pool.Count > 0)
                {
                    GameObject obj = pool.Dequeue();
                    if (obj != null) Destroy(obj);
                }
            }
            
            instance.poolDictionary.Clear();
        }
        
        private void OnDestroy()
        {
            ClearAll();
        }
    }
}
