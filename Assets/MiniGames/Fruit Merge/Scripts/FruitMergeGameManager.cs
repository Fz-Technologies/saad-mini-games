using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace FruitMerge
{
    /// <summary>
    /// Main game manager for Fruit Merge game
    /// </summary>
    public class FruitMergeGameManager : MonoBehaviour
    {
        [Header("Fruit Data")]
        public FruitData[] allFruits; // All fruit types sorted by level (0-10)
        
        [Header("Spawn Settings")]
        public Transform spawnPoint; // Where fruits spawn
        public int maxSpawnLevel = 4; // Only spawn first 5 fruit types (0-4)
        
        [Header("Drop Line")]
        public GameObject dropLine; // The dotted line indicator
        public float dropLineYPosition = 5f; // Y position of drop line in world space
        public float dropZoneWidth = 8f; // How wide the drop zone is
        
        [Header("UI")]
        public Text scoreText;
        public Image nextFruitImage;
        public GameObject gameOverPanel; // Game over panel reference
        
        [Header("Physics Container")]
        public Transform fruitContainer; // Parent for all dropped fruits
        
        private Fruit currentFruit; // Fruit being held
        private FruitData nextFruitData; // Next fruit to spawn
        private int currentScore = 0;
        private bool isHolding = false;
        private bool isGameOver = false;
        private Camera mainCamera;
        
        private void Start()
        {
            mainCamera = Camera.main;
            
            // Hide game over panel initially
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            
            // Hide drop line initially
            if (dropLine != null)
                dropLine.SetActive(false);
            
            // Spawn first fruit
            SpawnNextFruit();
            
            UpdateUI();
        }
        
        private void Update()
        {
            HandleInput();
        }
        
        /// <summary>
        /// Handle touch/mouse input
        /// </summary>
        private void HandleInput()
        {
            // Don't allow input if game is over
            if (isGameOver) return;
            
            // Press and hold
            if (Input.GetMouseButtonDown(0))
            {
                isHolding = true;
                
                // Show drop line
                if (dropLine != null)
                    dropLine.SetActive(true);
            }
            
            // While holding - move fruit horizontally
            if (Input.GetMouseButton(0) && isHolding && currentFruit != null)
            {
                Vector3 mousePos = Input.mousePosition;
                Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
                
                // Clamp X position to drop zone
                float halfWidth = dropZoneWidth / 2f;
                float clampedX = Mathf.Clamp(worldPos.x, -halfWidth, halfWidth);
                
                // Move fruit
                currentFruit.transform.position = new Vector3(clampedX, dropLineYPosition, currentFruit.transform.position.z);
                
                // Move drop line with fruit
                if (dropLine != null)
                {
                    dropLine.transform.position = new Vector3(clampedX, dropLine.transform.position.y, dropLine.transform.position.z);
                }
            }
            
            // Release - drop fruit
            if (Input.GetMouseButtonUp(0) && isHolding)
            {
                isHolding = false;
                
                // Hide drop line
                if (dropLine != null)
                    dropLine.SetActive(false);
                
                // Drop current fruit
                if (currentFruit != null)
                {
                    // Play drop sound
                    if (FruitMergeAudioManager.Instance != null)
                    {
                        FruitMergeAudioManager.Instance.PlayFruitDrop();
                    }
                    
                    currentFruit.Drop();
                    currentFruit = null;
                    
                    // Spawn next fruit after short delay
                    Invoke(nameof(SpawnNextFruit), 0.5f);
                }
            }
        }
        
        /// <summary>
        /// Spawn the next fruit at spawn point
        /// </summary>
        private void SpawnNextFruit()
        {
            // Don't spawn if game is over
            if (isGameOver) return;
            
            // Play pickup sound
            if (FruitMergeAudioManager.Instance != null)
            {
                FruitMergeAudioManager.Instance.PlayFruitPickup();
            }
            
            // Use the queued next fruit, or pick random if first spawn
            FruitData dataToSpawn = nextFruitData != null ? nextFruitData : GetRandomFruitData();
            
            // Queue next fruit
            nextFruitData = GetRandomFruitData();
            
            // Get prefab from FruitData
            GameObject prefabToSpawn = dataToSpawn.fruitPrefab;
            if (prefabToSpawn == null)
            {
                Debug.LogError($"No prefab assigned for {dataToSpawn.fruitName}!");
                return;
            }
            
            // Create fruit object
            GameObject fruitObj = Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
            fruitObj.transform.SetParent(fruitContainer);
            
            Fruit fruit = fruitObj.GetComponent<Fruit>();
            if (fruit != null)
            {
                fruit.Initialize(dataToSpawn, isKinematic: true);
            }
            
            currentFruit = fruit;
            
            // Update next fruit UI
            if (nextFruitImage != null && nextFruitData != null)
            {
                nextFruitImage.sprite = nextFruitData.fruitSprite;
            }
        }
        
        /// <summary>
        /// Get random fruit from first few types
        /// </summary>
        private FruitData GetRandomFruitData()
        {
            int randomLevel = Random.Range(0, Mathf.Min(maxSpawnLevel + 1, allFruits.Length));
            return allFruits[randomLevel];
        }
        
        /// <summary>
        /// Called when two fruits merge
        /// </summary>
        public void OnFruitsMerged(Fruit fruit1, Fruit fruit2, Vector3 mergePosition)
        {
            FruitData nextFruit = fruit1.fruitData.nextFruit;
            
            if (nextFruit == null)
            {
                // Watermelon - can't merge
                return;
            }
            
            // Play appropriate merge sound based on fruit level
            if (FruitMergeAudioManager.Instance != null)
            {
                if (nextFruit.fruitLevel >= 10) // Watermelon or highest level
                {
                    FruitMergeAudioManager.Instance.PlayWatermelonMerge();
                }
                else if (nextFruit.fruitLevel >= 7) // Combo for higher level fruits
                {
                    FruitMergeAudioManager.Instance.PlayFruitComboMerge();
                }
                else
                {
                    FruitMergeAudioManager.Instance.PlayFruitMerge();
                }
            }
            
            // Add score
            currentScore += nextFruit.scoreValue;
            UpdateUI();
            
            // Play score point sound
            if (FruitMergeAudioManager.Instance != null)
            {
                FruitMergeAudioManager.Instance.PlayScorePoint();
            }
            
            // Get prefab from next FruitData
            GameObject prefabToSpawn = nextFruit.fruitPrefab;
            if (prefabToSpawn == null)
            {
                Debug.LogError($"No prefab assigned for {nextFruit.fruitName}!");
                return;
            }
            
            // Create new merged fruit
            GameObject newFruitObj = Instantiate(prefabToSpawn, mergePosition, Quaternion.identity);
            newFruitObj.transform.SetParent(fruitContainer);
            
            Fruit newFruit = newFruitObj.GetComponent<Fruit>();
            if (newFruit != null)
            {
                newFruit.Initialize(nextFruit, isKinematic: false);
                newFruit.canMerge = true; // Allow immediate merging for chain reactions
            }
        }
        
        /// <summary>
        /// Update UI displays
        /// </summary>
        private void UpdateUI()
        {
            if (scoreText != null)
            {
                scoreText.text = currentScore.ToString();
            }
        }
        
        /// <summary>
        /// Trigger game over (called by GameOverDetector)
        /// </summary>
        public void TriggerGameOver()
        {
            if (isGameOver) return; // Already game over
            
            isGameOver = true;
            
            // Play game over sound
            if (FruitMergeAudioManager.Instance != null)
            {
                FruitMergeAudioManager.Instance.PlayGameOver();
            }
            
            // Hide drop line
            if (dropLine != null)
                dropLine.SetActive(false);
            
            // Destroy current fruit if holding
            if (currentFruit != null)
            {
                Destroy(currentFruit.gameObject);
                currentFruit = null;
            }
            
            // Show game over panel
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            Debug.Log("[FruitMerge] Game Over! Score: " + currentScore);
        }
        
        /// <summary>
        /// Restart the game (called by restart button)
        /// </summary>
        public void RestartGame()
        {
            // Play button click sound
            if (FruitMergeAudioManager.Instance != null)
            {
                FruitMergeAudioManager.Instance.PlayButtonClick();
            }
            
            // Show interstitial ad before restart
            AdManager adManager = FindObjectOfType<AdManager>();
            if (adManager != null)
            {
                adManager.ShowInterstitial();
            }
            
            // Reload scene
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}
