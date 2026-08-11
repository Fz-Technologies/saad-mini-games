namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using System.Collections.Generic;

    public class PlatformSpawner : MonoBehaviour
    {
        public GameObject platformPrefab;
        public Transform player;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleSpawner particleSpawner;
        [SerializeField] private CameraShake cameraShake;
        
        public float spawnDistance = 25f;
        public float minDistanceBetweenPoints = 6f;
        public float groundYLevel = -3f;
        public float grapplePointScale = 1.2f;
        public int maxGrapplePoints = 50;
        
        private List<GameObject> activePlatforms = new List<GameObject>();
        
        void Start()
        {
            if (player == null)
            {
                // Find player by component instead of name
                GrapplingHook playerComponent = FindFirstObjectByType<GrapplingHook>();
                if (playerComponent != null)
                {
                    player = playerComponent.transform;
                }
            }
            
            if (platformPrefab == null)
            {
                Debug.LogError("Platform prefab not assigned!");
                return;
            }
            
            // Spawn initial grapple points
            for (int i = 0; i < 20; i++)
            {
                SpawnRandomGrapplePoint();
            }
        }
        
        void Update()
        {
            // Keep spawning new points as player moves
            if (activePlatforms.Count < maxGrapplePoints)
            {
                SpawnRandomGrapplePoint();
            }
            
            RemoveDistantPlatforms();
        }
        
        void SpawnRandomGrapplePoint()
        {
            Vector2 playerPos = player.position;
            
            // Try to find a valid random position
            for (int attempts = 0; attempts < 10; attempts++)
            {
                // Random position around player
                float randomX = playerPos.x + Random.Range(-spawnDistance, spawnDistance);
                float randomY = playerPos.y + Random.Range(-spawnDistance * 0.5f, spawnDistance);
                
                Vector2 spawnPos = new Vector2(randomX, randomY);
                
                // Don't spawn below ground level (death zone)
                if (spawnPos.y <= groundYLevel + 2f)
                    continue;
                
                // Don't spawn too close to player
                if (Vector2.Distance(spawnPos, playerPos) < 4f)
                    continue;
                
                // Check distance from other grapple points
                bool tooClose = false;
                foreach (GameObject existingPoint in activePlatforms)
                {
                    if (existingPoint != null && Vector2.Distance(spawnPos, existingPoint.transform.position) < minDistanceBetweenPoints)
                    {
                        tooClose = true;
                        break;
                    }
                }
                
                if (tooClose)
                    continue;
                
                // Spawn the grapple point
                GameObject grapplePoint = Instantiate(platformPrefab, spawnPos, Quaternion.identity);
                grapplePoint.transform.parent = transform;
                grapplePoint.transform.localScale = Vector3.one * grapplePointScale;
                // No tag needed - using component-based detection
                
                // Inject references
                GrapplePointCollect collectScript = grapplePoint.GetComponent<GrapplePointCollect>();
                if (collectScript != null)
                {
                    collectScript.SetReferences(scoreManager, audioManager, particleSpawner, cameraShake);
                }
                
                activePlatforms.Add(grapplePoint);
                break;
            }
        }
        
        void RemoveDistantPlatforms()
        {
            Vector2 playerPos = player.position;
            float removeDistance = spawnDistance + 15f;
            
            for (int i = activePlatforms.Count - 1; i >= 0; i--)
            {
                if (activePlatforms[i] == null)
                {
                    activePlatforms.RemoveAt(i);
                    continue;
                }
                
                float distance = Vector2.Distance(activePlatforms[i].transform.position, playerPos);
                if (distance > removeDistance)
                {
                    Destroy(activePlatforms[i]);
                    activePlatforms.RemoveAt(i);
                }
            }
        }
    }
}
