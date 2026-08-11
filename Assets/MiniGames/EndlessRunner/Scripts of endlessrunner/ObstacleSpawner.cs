namespace MiniGame_FlappyDragon
{
    using UnityEngine;
    using System.Collections;

    /// <summary>
    /// Flappy Bird style pipe spawner - spawns pipes at fixed intervals with random gap positions
    /// </summary>
    public class ObstacleSpawner : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CoinSpawner coinSpawner;

        [Header("Pipe Prefab")]
        [SerializeField] private GameObject pipePrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float pipeSpeed = 4f;

    [Header("Gap Settings")]
    [SerializeField] private float gapSize = 10f;
    [SerializeField] private float minGapY = -1.5f;
    [SerializeField] private float maxGapY = 1.5f;
    
    // Public property to get the last spawned gap center Y position
    public float LastGapCenterY { get; private set; }

    private float spawnTimer = 0f;
    private bool canSpawn = false;
    private Camera mainCamera;
    private float cameraRight;
    private float cameraTop;
    private float cameraBottom;

    private void Start()
    {
        // Find references if not assigned
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        
        if (coinSpawner == null)
        {
            coinSpawner = FindFirstObjectByType<CoinSpawner>();
        }

        mainCamera = Camera.main;
        
        if (mainCamera != null)
        {
            // Calculate camera bounds
            float cameraHeight = mainCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * mainCamera.aspect;
            
            cameraRight = mainCamera.transform.position.x + (cameraWidth / 2f);
            cameraTop = mainCamera.transform.position.y + mainCamera.orthographicSize;
            cameraBottom = mainCamera.transform.position.y - mainCamera.orthographicSize;
        }
        
        StartCoroutine(StartSpawningAfterDelay());
    }

    private IEnumerator StartSpawningAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        canSpawn = true;
        SpawnPipePair();
    }

    private void Update()
    {
        if (!canSpawn || gameManager == null || gameManager.currentState != GameManager.GameState.Playing)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnPipePair();
            spawnTimer = 0f;
        }
    }

    private void SpawnPipePair()
    {
        if (pipePrefab == null || mainCamera == null) return;

        // Calculate spawn position relative to camera's current position
        float cameraHeight = mainCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * mainCamera.aspect;
        float spawnX = mainCamera.transform.position.x + (cameraWidth / 2f) + 1f;
        
        // Random gap center position
        float gapCenterY = Random.Range(minGapY, maxGapY);
        LastGapCenterY = gapCenterY;

        // Calculate pipe positions with proper offset to create gap
        // Bottom pipe: positioned below the gap center, then offset down by half gap size
        float bottomPipeY = gapCenterY - (gapSize / 2f) - 3f; // Extra offset to ensure gap
        
        // Top pipe: positioned above the gap center, then offset up by half gap size
        float topPipeY = gapCenterY + (gapSize / 2f) + 3f; // Extra offset to ensure gap

        // Spawn bottom pipe (FLIPPED upside down)
        GameObject bottomPipe = Instantiate(pipePrefab, new Vector3(spawnX, bottomPipeY, 0f), Quaternion.identity);
        bottomPipe.transform.SetParent(transform);
        bottomPipe.name = "BottomPipe";
        
        // Flip the bottom pipe upside down
        bottomPipe.transform.localScale = new Vector3(1f, -1f, 1f);
        
        // Add identifier component for collision detection
        if (bottomPipe.GetComponent<ObstacleIdentifier>() == null)
        {
            bottomPipe.AddComponent<ObstacleIdentifier>();
        }
        
        SimplePipeMover bottomMover = bottomPipe.AddComponent<SimplePipeMover>();
        bottomMover.SetReferences(gameManager);
        bottomMover.speed = pipeSpeed;

        // Spawn top pipe (normal orientation)
        GameObject topPipe = Instantiate(pipePrefab, new Vector3(spawnX, topPipeY, 0f), Quaternion.identity);
        topPipe.transform.SetParent(transform);
        topPipe.name = "TopPipe";
        
        // Add identifier component for collision detection
        if (topPipe.GetComponent<ObstacleIdentifier>() == null)
        {
            topPipe.AddComponent<ObstacleIdentifier>();
        }
        
        SimplePipeMover topMover = topPipe.AddComponent<SimplePipeMover>();
        topMover.SetReferences(gameManager);
        topMover.speed = pipeSpeed;
        
        // Spawn coin directly in the gap at the same X position as pipes
        if (coinSpawner != null && Random.value < 0.8f) // 80% chance
        {
            coinSpawner.SpawnCoin(new Vector3(spawnX, gapCenterY, 0f));
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera == null) return;
        
        // Calculate camera bounds for gizmos
        float cameraHeight = mainCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * mainCamera.aspect;
        float spawnX = mainCamera.transform.position.x + (cameraWidth / 2f) + 1f;
        
        // Draw spawn position
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(spawnX, -10, 0), new Vector3(spawnX, 10, 0));
        
        // Draw gap range
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(new Vector3(spawnX, (minGapY + maxGapY) / 2f, 0), 
                           new Vector3(0.5f, maxGapY - minGapY + gapSize, 0.5f));
    }
    }

    /// <summary>
    /// Simple script to move pipes left
    /// </summary>
    public class SimplePipeMover : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        public float speed = 4f;

        public void SetReferences(GameManager gm)
        {
            gameManager = gm;
        }

        private void Start()
        {
            // Find references if not assigned
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();
            }
        }

        private void Update()
        {
            // Move left in WORLD space (not local, so flipped objects still move left)
            transform.position += Vector3.left * speed * Time.deltaTime;

            // Destroy when far off screen
            if (transform.position.x < -10f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Component-based detection instead of tags
            if (collision.GetComponent<Player>() != null)
            {
                if (gameManager != null)
                {
                    gameManager.GameOver();
                }
            }
        }
    }
}
