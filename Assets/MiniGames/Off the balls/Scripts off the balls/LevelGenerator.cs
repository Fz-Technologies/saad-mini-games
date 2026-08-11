namespace MiniGame_BallJumper
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Procedurally generates entities with height-based density reduction
    /// SETUP: Attach to an empty GameObject in the scene
    /// </summary>
    public class LevelGenerator : MonoBehaviour
    {
    [Header("Entity Prefabs")]
    public GameObject boosterPrefab;
    public GameObject spikePrefab;
    public GameObject randomPrefab;
    public GameObject healerPrefab;
    public GameObject goldenPrefab;
    public GameObject magnetPrefab;
    
    [Header("Spawn Settings")]
    public Transform player;
    public float spawnDistanceAhead = 100f; // Increased from 30 - spawn MUCH further ahead
    public float spawnCheckInterval = 0.5f; // How often to check for spawning
    public float horizontalSpawnRange = 8f; // Adjusted to match visible play area
    
    [Header("Density Settings")]
    public float baseSpawnDensity = 0.5f; // Increased from 0.3 - MASSIVE amount of entities
    public float densityReductionRate = 0.001f; // Reduced from 0.002 - extremely slow reduction
    public float minDensity = 0.2f; // Increased from 0.1 - tons of entities at high altitudes
    public float verticalSpacing = 10f; // Reduced from 15 - very close together
    
    [Header("Entity Spawn Weights")]
    [Range(0, 100)] public float boosterWeight = 50f; // Blue balls
    [Range(0, 100)] public float spikeWeight = 10f; // Red spikes
    [Range(0, 100)] public float randomWeight = 25f; // Increased - spawn more random entities
    [Range(0, 100)] public float healerWeight = 7f; // Green healers
    [Range(0, 100)] public float goldenWeight = 15f; // Increased - spawn more golden entities
    [Range(0, 100)] public float magnetWeight = 0.5f; // Very rare spawn - dangerous!
    
    [Header("Magnet Ball Settings")]
    public float magnetMinHeight = 50f; // Magnet balls only spawn above this height
    
    [Header("Spawn Control")]
    public int maxEntitiesPerRow = 6; // Increased from 4 - allow 6 entities per row
    public float minDistanceBetweenEntities = 5f; // Reduced from 8 - much closer
    public int maxSpawnAttempts = 25; // Increased attempts to find valid positions
    
    [Header("Optimization Settings")]
    public float cullDistanceBehind = 50f; // Destroy entities this far behind the player
    public float cullCheckInterval = 2f; // How often to check for culling
    private float cullTimer = 0f;
    
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private JuiceManager juiceManager;
    
    private float lastSpawnHeight = 0f;
    private float lastPlayerX = 0f; // Track player's last horizontal position
    private float spawnTimer = 0f;
    private Camera mainCamera;
    private List<Vector3> recentSpawnPositions = new List<Vector3>();
    private HashSet<Vector2Int> spawnedChunks = new HashSet<Vector2Int>(); // Track which chunks have been spawned
    
    // Chunk system for horizontal spawning
    private const float CHUNK_SIZE = 16f; // Size of each horizontal chunk
    
    // Entity tracking for efficient culling (FIXED: no more FindGameObjectsWithTag)
    private List<GameObject> spawnedEntities = new List<GameObject>();
    private const int MAX_TRACKED_ENTITIES = 500; // Prevent unbounded growth

    private void Start()
    {
        mainCamera = Camera.main;
        
        if (player != null)
        {
            lastPlayerX = player.position.x;
        }
        
        // Initial spawn
        SpawnInitialEntities();
    }

    private void Update()
    {
        if (player == null) return;
        
        spawnTimer += Time.deltaTime;
        cullTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnCheckInterval)
        {
            spawnTimer = 0f;
            CheckAndSpawnEntities();
            
            // Also check for horizontal movement
            CheckHorizontalMovement();
        }
        
        // Cull entities that are far behind the player to save performance
        if (cullTimer >= cullCheckInterval)
        {
            cullTimer = 0f;
            CullDistantEntities();
        }
    }
    
    /// <summary>
    /// Destroys entities that are far behind the player to optimize performance
    /// FIXED: Track entities instead of expensive FindGameObjectsWithTag
    /// </summary>
    private void CullDistantEntities()
    {
        if (player == null) return;
        
        float playerY = player.position.y;
        float cullThreshold = playerY - cullDistanceBehind;
        
        // FIXED: Use tracked list instead of FindGameObjectsWithTag (MASSIVE performance improvement)
        int culledCount = 0;
        
        // Remove destroyed/culled entities from our tracking list
        for (int i = spawnedEntities.Count - 1; i >= 0; i--)
        {
            GameObject entity = spawnedEntities[i];
            
            // Remove null references (destroyed entities)
            if (entity == null)
            {
                spawnedEntities.RemoveAt(i);
                continue;
            }
            
            // Destroy entities that are below the cull threshold
            if (entity.transform.position.y < cullThreshold)
            {
                Destroy(entity);
                spawnedEntities.RemoveAt(i);
                culledCount++;
            }
        }
        
        // Clean up recent spawn positions list to prevent it from growing too large
        if (recentSpawnPositions.Count > 100)
        {
            recentSpawnPositions.RemoveRange(0, recentSpawnPositions.Count - 100);
        }
        
        // FIXED: Aggressively clean up spawned chunks that are far behind (prevent unbounded growth)
        HashSet<Vector2Int> chunksToRemove = new HashSet<Vector2Int>();
        int cullChunkY = Mathf.FloorToInt(cullThreshold / verticalSpacing);
        
        foreach (Vector2Int chunk in spawnedChunks)
        {
            if (chunk.y < cullChunkY - 10) // Keep some extra margin
            {
                chunksToRemove.Add(chunk);
            }
        }
        
        foreach (Vector2Int chunk in chunksToRemove)
        {
            spawnedChunks.Remove(chunk);
        }
        
        // SAFETY: If entity list grows too large, force aggressive cleanup
        if (spawnedEntities.Count > MAX_TRACKED_ENTITIES)
        {
            // Sort by Y position and remove bottom 20%
            spawnedEntities.Sort((a, b) => 
            {
                if (a == null) return -1;
                if (b == null) return 1;
                return a.transform.position.y.CompareTo(b.transform.position.y);
            });
            
            int removeCount = Mathf.Min(100, spawnedEntities.Count / 5);
            for (int i = 0; i < removeCount; i++)
            {
                if (spawnedEntities[i] != null)
                {
                    Destroy(spawnedEntities[i]);
                }
            }
            spawnedEntities.RemoveRange(0, removeCount);
        }
    }
    
    /// <summary>
    /// Checks if player has moved significantly horizontally and spawns entities in new areas
    /// </summary>
    private void CheckHorizontalMovement()
    {
        float currentPlayerX = player.position.x;
        float horizontalMovement = Mathf.Abs(currentPlayerX - lastPlayerX);
        
        // If player moved horizontally, spawn new entities in that direction
        if (horizontalMovement > horizontalSpawnRange * 0.3f)
        {
            lastPlayerX = currentPlayerX;
            
            // Spawn entities in the new horizontal area for current and future heights
            float playerHeight = player.position.y;
            float maxHeight = playerHeight + spawnDistanceAhead;
            
            // Spawn entities in vertical chunks in the new horizontal area
            for (float height = Mathf.Max(0, playerHeight - 20f); height < maxHeight; height += verticalSpacing)
            {
                // Spawn in the direction the player is moving
                SpawnEntitiesInChunk(currentPlayerX - horizontalSpawnRange, height);
                SpawnEntitiesInChunk(currentPlayerX + horizontalSpawnRange, height);
            }
        }
    }
    
    /// <summary>
    /// Spawns entities in a specific chunk (horizontal and vertical area)
    /// </summary>
    private void SpawnEntitiesInChunk(float centerX, float height)
    {
        // Calculate chunk coordinates
        int chunkX = Mathf.FloorToInt(centerX / CHUNK_SIZE);
        int chunkY = Mathf.FloorToInt(height / verticalSpacing);
        Vector2Int chunkCoord = new Vector2Int(chunkX, chunkY);
        
        // Skip if this chunk was already spawned
        if (spawnedChunks.Contains(chunkCoord))
        {
            return;
        }
        
        // Mark chunk as spawned
        spawnedChunks.Add(chunkCoord);
        
        // Spawn entities in this chunk
        int entitiesToSpawn = Mathf.Min(maxEntitiesPerRow, Mathf.Max(3, Mathf.RoundToInt(CalculateDensity(height) * verticalSpacing * 3f)));
        
        for (int i = 0; i < entitiesToSpawn; i++)
        {
            SpawnRandomEntityInChunk(centerX, height, i, entitiesToSpawn);
        }
    }
    
    /// <summary>
    /// Spawns a random entity within a specific chunk
    /// </summary>
    private void SpawnRandomEntityInChunk(float centerX, float height, int index, int totalEntities)
    {
        GameObject prefabToSpawn = SelectRandomEntityPrefab(height);
        if (prefabToSpawn == null) return;
        
        Vector3 spawnPosition = Vector3.zero;
        bool foundValidPosition = false;
        
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            // Distribute entities across the chunk
            float sectionWidth = (horizontalSpawnRange * 2f) / totalEntities;
            float sectionStart = (centerX - horizontalSpawnRange) + (index * sectionWidth);
            float sectionEnd = sectionStart + sectionWidth;
            
            float randomX = Random.Range(sectionStart, sectionEnd);
            spawnPosition = new Vector3(randomX, height, 0);
            
            if (IsPositionValid(spawnPosition))
            {
                foundValidPosition = true;
                break;
            }
        }
        
        if (foundValidPosition)
        {
            GameObject spawnedEntity = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, transform);
            
            // FIXED: Track spawned entity for efficient culling
            spawnedEntities.Add(spawnedEntity);
            
            Entity entityComponent = spawnedEntity.GetComponent<Entity>();
            if (entityComponent != null)
            {
                entityComponent.SetReferences(gameManager, audioManager, juiceManager);
            }
            
            recentSpawnPositions.Add(spawnPosition);
            
            if (recentSpawnPositions.Count > 100)
            {
                recentSpawnPositions.RemoveAt(0);
            }
        }
    }

    /// <summary>
    /// Spawns initial entities at the start of the game - optimized for performance
    /// </summary>
    private void SpawnInitialEntities()
    {
        float startX = player != null ? player.position.x : 0f;
        
        // Spawn entities from ground level up to 300 units high initially (reduced for performance)
        // Cover a wide horizontal area around the starting position
        for (float height = 8f; height < 300f; height += verticalSpacing)
        {
            // Spawn in horizontal chunks to cover left, center, and right
            for (float offsetX = -horizontalSpawnRange * 2; offsetX <= horizontalSpawnRange * 2; offsetX += horizontalSpawnRange)
            {
                float chunkCenterX = startX + offsetX;
                SpawnEntitiesInChunk(chunkCenterX, height);
            }
        }
        
        lastSpawnHeight = 300f;
    }

    /// <summary>
    /// Checks if we need to spawn more entities ahead of the player (vertically)
    /// </summary>
    private void CheckAndSpawnEntities()
    {
        float playerHeight = player.position.y;
        float playerX = player.position.x;
        float targetSpawnHeight = playerHeight + spawnDistanceAhead;
        
        // Spawn entities in chunks as player climbs
        while (lastSpawnHeight < targetSpawnHeight)
        {
            lastSpawnHeight += verticalSpacing;
            
            // Spawn in horizontal chunks around the player - optimized coverage
            for (float offsetX = -horizontalSpawnRange * 2; offsetX <= horizontalSpawnRange * 2; offsetX += horizontalSpawnRange)
            {
                float chunkCenterX = playerX + offsetX;
                SpawnEntitiesInChunk(chunkCenterX, lastSpawnHeight);
            }
        }
    }

    /// <summary>
    /// Calculates spawn density based on height (linear reduction)
    /// </summary>
    private float CalculateDensity(float height)
    {
        // Linear density reduction: density = base - (height * rate)
        float density = baseSpawnDensity - (height * densityReductionRate);
        
        // Clamp to minimum density
        density = Mathf.Max(density, minDensity);
        
        return density;
    }

    /// <summary>
    /// Spawns a random entity at the specified height
    /// </summary>
    private void SpawnRandomEntity(float height)
    {
        // Select entity type based on weights
        GameObject prefabToSpawn = SelectRandomEntityPrefab(height);
        
        if (prefabToSpawn == null) return;
        
        // Try to find a valid spawn position
        Vector3 spawnPosition = Vector3.zero;
        bool foundValidPosition = false;
        
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            // Random horizontal position
            float randomX = Random.Range(-horizontalSpawnRange, horizontalSpawnRange);
            spawnPosition = new Vector3(randomX, height, 0);
            
            // Check if this position is far enough from recent spawns
            if (IsPositionValid(spawnPosition))
            {
                foundValidPosition = true;
                break;
            }
        }
        
        // Only spawn if we found a valid position
        if (foundValidPosition)
        {
            // Spawn the entity
            GameObject spawnedEntity = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, transform);
            
            // FIXED: Track spawned entity for efficient culling
            spawnedEntities.Add(spawnedEntity);
            
            // Inject manager references into the spawned entity
            Entity entityComponent = spawnedEntity.GetComponent<Entity>();
            if (entityComponent != null)
            {
                entityComponent.SetReferences(gameManager, audioManager, juiceManager);
            }
            
            // Track this spawn position
            recentSpawnPositions.Add(spawnPosition);
            
            // Clean up old spawn positions (keep only recent ones)
            if (recentSpawnPositions.Count > 50)
            {
                recentSpawnPositions.RemoveAt(0);
            }
        }
    }
    
    /// <summary>
    /// Spawns a random entity with better distribution across left, center, and right
    /// </summary>
    private void SpawnRandomEntityDistributed(float height, int index, int totalEntities)
    {
        // Select entity type based on weights
        GameObject prefabToSpawn = SelectRandomEntityPrefab(height);
        
        if (prefabToSpawn == null) return;
        
        // Try to find a valid spawn position
        Vector3 spawnPosition = Vector3.zero;
        bool foundValidPosition = false;
        
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            // Get player's horizontal position to spawn around them
            float playerX = player != null ? player.position.x : 0f;
            
            // Distribute entities more evenly across the horizontal range AROUND THE PLAYER
            // Divide the range into sections and place entities in different sections
            float sectionWidth = (horizontalSpawnRange * 2f) / totalEntities;
            float sectionStart = (playerX - horizontalSpawnRange) + (index * sectionWidth);
            float sectionEnd = sectionStart + sectionWidth;
            
            // Random position within this section
            float randomX = Random.Range(sectionStart, sectionEnd);
            spawnPosition = new Vector3(randomX, height, 0);
            
            // Check if this position is far enough from recent spawns
            if (IsPositionValid(spawnPosition))
            {
                foundValidPosition = true;
                break;
            }
        }
        
        // Only spawn if we found a valid position
        if (foundValidPosition)
        {
            // Spawn the entity
            GameObject spawnedEntity = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, transform);
            
            // FIXED: Track spawned entity for efficient culling
            spawnedEntities.Add(spawnedEntity);
            
            // Inject manager references into the spawned entity
            Entity entityComponent = spawnedEntity.GetComponent<Entity>();
            if (entityComponent != null)
            {
                entityComponent.SetReferences(gameManager, audioManager, juiceManager);
            }
            
            // Track this spawn position
            recentSpawnPositions.Add(spawnPosition);
            
            // Clean up old spawn positions (keep only recent ones)
            if (recentSpawnPositions.Count > 50)
            {
                recentSpawnPositions.RemoveAt(0);
            }
        }
    }
    
    /// <summary>
    /// Checks if a spawn position is valid (not too close to other entities)
    /// OPTIMIZED: Only checks recent spawns, not all entities in scene
    /// </summary>
    private bool IsPositionValid(Vector3 position)
    {
        // Only check against recent spawn positions (much faster than checking all entities)
        foreach (Vector3 existingPos in recentSpawnPositions)
        {
            float distance = Vector3.Distance(position, existingPos);
            if (distance < minDistanceBetweenEntities)
            {
                return false; // Too close to another entity
            }
        }
        
        return true; // Position is valid
    }

    /// <summary>
    /// Selects a random entity prefab based on spawn weights and height
    /// </summary>
    private GameObject SelectRandomEntityPrefab(float height)
    {
        // Magnet balls only spawn above minimum height
        float effectiveMagnetWeight = (height >= magnetMinHeight) ? magnetWeight : 0f;
        
        // Calculate total weight
        float totalWeight = boosterWeight + spikeWeight + randomWeight + healerWeight + goldenWeight + effectiveMagnetWeight;
        
        if (totalWeight <= 0) return null;
        
        // Random value
        float randomValue = Random.Range(0f, totalWeight);
        
        // Select based on weight ranges
        if (randomValue < boosterWeight)
            return boosterPrefab;
        
        randomValue -= boosterWeight;
        if (randomValue < spikeWeight)
            return spikePrefab;
        
        randomValue -= spikeWeight;
        if (randomValue < randomWeight)
            return randomPrefab;
        
        randomValue -= randomWeight;
        if (randomValue < healerWeight)
            return healerPrefab;
        
        randomValue -= healerWeight;
        if (randomValue < goldenWeight)
            return goldenPrefab;
        
        return magnetPrefab;
    }

    /// <summary>
    /// Visualizes spawn range in editor
    /// </summary>
    private void OnDrawGizmos()
    {
        if (player == null) return;
        
        Gizmos.color = Color.cyan;
        float targetHeight = player.position.y + spawnDistanceAhead;
        
        // Draw spawn line
        Gizmos.DrawLine(
            new Vector3(-horizontalSpawnRange, targetHeight, 0),
            new Vector3(horizontalSpawnRange, targetHeight, 0)
        );
    }
}

}