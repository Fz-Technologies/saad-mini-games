using UnityEngine;

namespace AnimalStack
{
    public class AnimalSpawner : MonoBehaviour
    {
        [Header("Animal Sprites")]
        public Sprite[] animalSprites;
        
        [Header("Spawn Settings")]
        public Transform spawnPoint; // Manual spawn point
        public float moveSpeed = 8f;
        public float horizontalBounds = 2.5f;
        
        [Header("Stack Tracking")]
        public float cameraFollowOffset = 3f; // How far above highest animal camera should be
        public float cameraFollowSpeed = 2f;
        
        [Header("References")]
        public Camera mainCamera;
        
        private GameObject currentAnimal;
        private bool isHolding = false;
        private bool hasTapped = false;
        
        private float highestAnimalY = -999f; // Safe low starting value
        private float initialCameraY;
        private float initialSpawnY;
        private bool hasTrackedFirstAnimal = false; // Flag for first animal
        
        void Start()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            
            if (mainCamera != null)
            {
                initialCameraY = mainCamera.transform.position.y;
            }
            
            if (spawnPoint != null)
            {
                initialSpawnY = spawnPoint.position.y;
            }
            
            // Start with safe low value
            highestAnimalY = -999f;
            hasTrackedFirstAnimal = false;
        }
        
        void Update()
        {
            if (currentAnimal == null || GameManager.Instance.gameOver) return;
            
            // Update camera and spawn point based on stack height
            UpdateStackTracking();
            
            // Detect tap vs hold
            if (Input.GetMouseButtonDown(0))
            {
                hasTapped = true;
            }
            
            // Tap to rotate (quick tap without hold)
            if (Input.GetMouseButtonUp(0) && hasTapped && !isHolding)
            {
                currentAnimal.transform.Rotate(0, 0, -45f); // Rotate 45 degrees clockwise
                
                // Play rotation sound
                if (AnimalStackAudioManager.Instance != null)
                {
                    AnimalStackAudioManager.Instance.PlayAnimalRotate();
                }
                
                hasTapped = false;
                return;
            }
            
            // Hold to move left and right
            if (Input.GetMouseButton(0))
            {
                // If mouse moved significantly, it's a hold not a tap
                if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
                {
                    isHolding = true;
                    hasTapped = false;
                }
                
                if (isHolding)
                {
                    Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    mousePos.z = 0;
                    
                    // Keep at spawn height
                    if (spawnPoint != null)
                    {
                        mousePos.y = spawnPoint.position.y;
                    }
                    
                    // Clamp position to horizontal bounds
                    mousePos.x = Mathf.Clamp(mousePos.x, -horizontalBounds, horizontalBounds);
                    
                    currentAnimal.transform.position = Vector3.Lerp(
                        currentAnimal.transform.position, 
                        mousePos, 
                        Time.deltaTime * moveSpeed
                    );
                }
            }
            
            // Release to drop
            if (Input.GetMouseButtonUp(0) && isHolding)
            {
                isHolding = false;
                hasTapped = false;
                
                // Play drop sound
                if (AnimalStackAudioManager.Instance != null)
                {
                    AnimalStackAudioManager.Instance.PlayAnimalDrop();
                }
                
                DropAnimal();
            }
        }
        
        void UpdateStackTracking()
        {
            // Find highest LANDED animal in the scene (not the current one being held)
            GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
            
            if (animals.Length > 0)
            {
                float newHighest = -999f;
                bool foundAny = false;
                
                foreach (GameObject animal in animals)
                {
                    // Skip the current animal being held/moved
                    if (animal == currentAnimal || animal == null)
                        continue;
                    
                    // Only count animals with Rigidbody2D (i.e., dropped animals)
                    if (animal.GetComponent<Rigidbody2D>() != null)
                    {
                        foundAny = true;
                        if (animal.transform.position.y > newHighest)
                        {
                            newHighest = animal.transform.position.y;
                        }
                    }
                }
                
                // Only update if we found landed animals
                if (foundAny)
                {
                    // First animal special case - just set the baseline
                    if (!hasTrackedFirstAnimal)
                    {
                        highestAnimalY = newHighest;
                        hasTrackedFirstAnimal = true;
                        Debug.Log($"First animal landed at Y: {highestAnimalY:F2}");
                        return; // Don't move camera/spawn on first animal
                    }
                    
                    // Stack grew taller - move camera and spawn point
                    if (newHighest > highestAnimalY)
                    {
                        float growthAmount = newHighest - highestAnimalY;
                        highestAnimalY = newHighest;
                        
                        Debug.Log($"Stack grew! Growth: {growthAmount:F2}, New highest: {highestAnimalY:F2}");
                        
                        // Move spawn point up IMMEDIATELY by the growth amount
                        if (spawnPoint != null)
                        {
                            Vector3 newSpawnPos = spawnPoint.position;
                            newSpawnPos.y += growthAmount;
                            spawnPoint.position = newSpawnPos;
                            
                            Debug.Log($"Spawn point moved to Y: {spawnPoint.position.y:F2}");
                        }
                        
                        // Move camera up smoothly by the growth amount
                        if (mainCamera != null)
                        {
                            Vector3 targetCameraPos = mainCamera.transform.position;
                            targetCameraPos.y += growthAmount;
                            
                            mainCamera.transform.position = targetCameraPos; // Direct assignment for now
                            Debug.Log($"Camera moved to Y: {mainCamera.transform.position.y:F2}");
                        }
                    }
                }
            }
        }
        
        public void SpawnRandomAnimal()
        {
            if (animalSprites.Length == 0)
            {
                Debug.LogError("No animal sprites assigned!");
                return;
            }
            
            if (spawnPoint == null)
            {
                Debug.LogError("Spawn Point not assigned! Please assign a Transform in the Inspector.");
                return;
            }
            
            int randomIndex = Random.Range(0, animalSprites.Length);
            Sprite selectedSprite = animalSprites[randomIndex];
            
            currentAnimal = new GameObject("Animal_" + selectedSprite.name);
            currentAnimal.tag = "Animal"; // Tag for tracking
            currentAnimal.transform.position = spawnPoint.position;
            
            SpriteRenderer sr = currentAnimal.AddComponent<SpriteRenderer>();
            sr.sprite = selectedSprite;
            sr.sortingOrder = 10;
            
            // Scale down the animal more
            currentAnimal.transform.localScale = Vector3.one * 0.35f;
            
            isHolding = false;
            hasTapped = false;
        }
        
        void DropAnimal()
        {
            if (currentAnimal == null) return;
            
            // Add physics components with VERY stable stacking settings
            Rigidbody2D rb = currentAnimal.AddComponent<Rigidbody2D>();
            rb.gravityScale = 1.2f; // Even slower gravity for more control
            rb.mass = 1.2f; // Heavier to be more stable
            rb.linearDamping = 1.5f; // High damping to quickly stop sliding
            rb.angularDamping = 2.0f; // High angular damping to stop spinning fast
            rb.interpolation = RigidbodyInterpolation2D.Interpolate; // Smoother physics
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // Better collision detection
            
            // Create physics material with MAXIMUM friction
            PhysicsMaterial2D material = new PhysicsMaterial2D("AnimalMaterial");
            material.friction = 1.0f; // Maximum friction (no sliding!)
            material.bounciness = 0.0f; // Zero bounce for stability
            
            // Get the sprite to match collider
            SpriteRenderer sr = currentAnimal.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                // Add PolygonCollider2D for automatic shape detection
                PolygonCollider2D col = currentAnimal.AddComponent<PolygonCollider2D>();
                col.sharedMaterial = material; // Apply physics material
            }
            
            // Add fall detector
            AnimalFallDetector detector = currentAnimal.AddComponent<AnimalFallDetector>();
            
            currentAnimal = null;
        }
    }
}
