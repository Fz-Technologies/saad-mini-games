using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnDistanceMultiplier = 1.2f; // Multiplier for camera bounds
    [SerializeField] private float initialSpawnInterval = 0.5f;
    [SerializeField] private float minSpawnInterval = 0.2f;
    [SerializeField] private float spawnIntervalDecreaseRate = 0.05f; // Decrease per minute
    
    [Header("Difficulty Scaling")]
    [SerializeField] private int initialEnemiesPerSpawn = 5;
    [SerializeField] private int maxEnemiesPerSpawn = 15;
    [SerializeField] private float enemyIncreaseInterval = 20f; // Increase every 20 seconds
    
    private float spawnTimer;
    private float currentSpawnInterval;
    private int currentEnemiesPerSpawn;
    private float gameTime;
    private Camera mainCamera;
    private float cameraHalfWidth;
    private float cameraHalfHeight;
    
    private void Start()
    {
        // Find player if not assigned
        if (player == null)
        {
            // Try to find player by tag first (most reliable)
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                // Fallback: try PlayerController
                PlayerController playerController = FindFirstObjectByType<PlayerController>();
                if (playerController != null)
                {
                    player = playerController.transform;
                }
                else
                {
                    // Fallback: try PlayerMovement
                    PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
                    if (playerMovement != null)
                    {
                        player = playerMovement.transform;
                    }
                    else
                    {
                        Debug.LogError($"EnemySpawner: Player not found! Enemy will not spawn.");
                    }
                }
            }
        }
        
        // Get main camera and calculate spawn bounds
        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraHalfHeight = mainCamera.orthographicSize;
            cameraHalfWidth = cameraHalfHeight * mainCamera.aspect;
        }
        else
        {
            // Fallback values if no camera found
            cameraHalfHeight = 5f;
            cameraHalfWidth = 8f;
        }
        
        currentSpawnInterval = initialSpawnInterval;
        currentEnemiesPerSpawn = initialEnemiesPerSpawn;
        spawnTimer = currentSpawnInterval;
    }
    
    private void Update()
    {
        if (player == null || enemyPrefab == null) return;
        
        gameTime += Time.deltaTime;
        
        // Update difficulty over time
        UpdateDifficulty();
        
        // Spawn timer
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnEnemies();
            spawnTimer = currentSpawnInterval;
        }
    }
    
    private void UpdateDifficulty()
    {
        // Decrease spawn interval over time (spawn faster)
        float minutesPassed = gameTime / 60f;
        currentSpawnInterval = Mathf.Max(
            minSpawnInterval,
            initialSpawnInterval - (minutesPassed * spawnIntervalDecreaseRate)
        );
        
        // Increase enemies per spawn every interval
        int increaseSteps = Mathf.FloorToInt(gameTime / enemyIncreaseInterval);
        currentEnemiesPerSpawn = Mathf.Min(
            maxEnemiesPerSpawn,
            initialEnemiesPerSpawn + increaseSteps
        );
    }
    
    private void SpawnEnemies()
    {
        for (int i = 0; i < currentEnemiesPerSpawn; i++)
        {
            SpawnEnemy();
        }
    }
    
    private void SpawnEnemy()
    {
        if (player == null) return;
        
        // Calculate spawn distance based on camera bounds
        float spawnDistanceX = cameraHalfWidth * spawnDistanceMultiplier;
        float spawnDistanceY = cameraHalfHeight * spawnDistanceMultiplier;
        
        // Choose random side: 0=top, 1=right, 2=bottom, 3=left
        int side = Random.Range(0, 4);
        Vector2 spawnOffset = Vector2.zero;
        
        switch (side)
        {
            case 0: // Top
                spawnOffset = new Vector2(Random.Range(-spawnDistanceX, spawnDistanceX), spawnDistanceY);
                break;
            case 1: // Right
                spawnOffset = new Vector2(spawnDistanceX, Random.Range(-spawnDistanceY, spawnDistanceY));
                break;
            case 2: // Bottom
                spawnOffset = new Vector2(Random.Range(-spawnDistanceX, spawnDistanceX), -spawnDistanceY);
                break;
            case 3: // Left
                spawnOffset = new Vector2(-spawnDistanceX, Random.Range(-spawnDistanceY, spawnDistanceY));
                break;
        }
        
        // Spawn relative to player's current position
        Vector3 spawnPosition = player.position + new Vector3(spawnOffset.x, spawnOffset.y, 0);
        
        // Spawn enemy
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
