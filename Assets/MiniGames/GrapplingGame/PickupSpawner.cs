namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using System.Collections.Generic;

    public class PickupSpawner : MonoBehaviour
    {
        public GameObject greenSquarePrefab;
        public GameObject redSquarePrefab;
        public Transform player;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleSpawner particleSpawner;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private PlayerDeathEffect deathEffect;
        [SerializeField] private DeathZone deathZone;
        
        public float spawnDistance = 50f;
        public float minDistanceBetweenPickups = 8f;
        public float groundYLevel = -3f;
        public float pickupScale = 3.0f;
        public int maxPickups = 50;
        
        public float greenSpawnChance = 0.25f;
        public float redSpawnChance = 0.05f;
        
        private List<GameObject> activePickups = new List<GameObject>();
        
        void Start()
        {
            if (player == null)
            {
                // Find player by component
                GrapplingHook playerComponent = FindObjectOfType<GrapplingHook>();
                if (playerComponent != null)
                {
                    player = playerComponent.transform;
                }
                else
                {
                    Debug.LogError("PickupSpawner: Could not find player!");
                    enabled = false;
                    return;
                }
            }
            
            // Find references if not set
            if (scoreManager == null)
                scoreManager = FindObjectOfType<ScoreManager>();
            if (audioManager == null)
                audioManager = FindObjectOfType<AudioManager>();
            if (particleSpawner == null)
                particleSpawner = FindObjectOfType<ParticleSpawner>();
            if (cameraShake == null)
                cameraShake = FindObjectOfType<CameraShake>();
            if (deathEffect == null)
                deathEffect = FindObjectOfType<PlayerDeathEffect>();
            if (deathZone == null)
                deathZone = FindObjectOfType<DeathZone>();
            
            // Spawn initial pickups
            for (int i = 0; i < 25; i++)
            {
                TrySpawnPickup();
            }
        }
        
        void Update()
        {
            if (player == null)
                return;
                
            // Keep spawning pickups continuously
            if (activePickups.Count < maxPickups)
            {
                TrySpawnPickup();
            }
            
            RemoveDistantPickups();
        }
        
        void TrySpawnPickup()
        {
            Vector2 playerPos = player.position;
            
            // Try to find a valid random position
            for (int attempts = 0; attempts < 5; attempts++)
            {
                float randomX = playerPos.x + Random.Range(-spawnDistance, spawnDistance);
                float randomY = playerPos.y + Random.Range(-spawnDistance * 0.5f, spawnDistance);
                
                Vector2 spawnPos = new Vector2(randomX, randomY);
                
                // Don't spawn below ground level
                if (spawnPos.y <= groundYLevel + 3f)
                    continue;
                
                // Don't spawn too close to player (outside camera view)
                if (Vector2.Distance(spawnPos, playerPos) < 15f)
                    continue;
                
                // Check distance from other pickups
                bool tooClose = false;
                foreach (GameObject existingPickup in activePickups)
                {
                    if (existingPickup != null && Vector2.Distance(spawnPos, existingPickup.transform.position) < minDistanceBetweenPickups)
                    {
                        tooClose = true;
                        break;
                    }
                }
                
                if (tooClose)
                    continue;
                
                // Decide which pickup to spawn
                float rand = Random.value;
                GameObject prefabToSpawn = null;
                
                if (rand < greenSpawnChance)
                {
                    prefabToSpawn = greenSquarePrefab;
                }
                else if (rand < greenSpawnChance + redSpawnChance)
                {
                    prefabToSpawn = redSquarePrefab;
                }
                
                if (prefabToSpawn != null)
                {
                    GameObject pickup = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
                    pickup.transform.parent = transform;
                    pickup.transform.localScale = Vector3.one * pickupScale;
                    
                    // Inject references based on type
                    GreenSquareCollision greenScript = pickup.GetComponent<GreenSquareCollision>();
                    if (greenScript != null)
                    {
                        greenScript.SetReferences(scoreManager, audioManager, particleSpawner, cameraShake);
                    }
                    
                    RedSquareCollision redScript = pickup.GetComponent<RedSquareCollision>();
                    if (redScript != null)
                    {
                        redScript.SetReferences(audioManager, particleSpawner, cameraShake, deathEffect, deathZone);
                    }
                    
                    activePickups.Add(pickup);
                }
                
                break;
            }
        }
        
        void RemoveDistantPickups()
        {
            Vector2 playerPos = player.position;
            float removeDistance = spawnDistance + 15f;
            
            for (int i = activePickups.Count - 1; i >= 0; i--)
            {
                if (activePickups[i] == null)
                {
                    activePickups.RemoveAt(i);
                    continue;
                }
                
                float distance = Vector2.Distance(activePickups[i].transform.position, playerPos);
                if (distance > removeDistance)
                {
                    Destroy(activePickups[i]);
                    activePickups.RemoveAt(i);
                }
            }
        }
    }
}
