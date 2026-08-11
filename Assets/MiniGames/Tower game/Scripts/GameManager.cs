using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

namespace TowerGame
{
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float blockMoveSpeed = 2f;
    public float blockSpeedIncrease = 0.05f;
    public float blockHeight = 0.5f;
    public float blockDepth = 4f;
    public float minBlockWidth = 0.5f;
    public float cameraFollowSpeed = 5f;
    public float perfectPlacementThreshold = 0.05f;

    [Header("Color Settings")]
    // Bright, saturated colors - ALL with same luminosity for consistency
    public Color[] colorPalette = new Color[]
    {
        new Color(255f/255f, 20f/255f, 147f/255f),   // Hot Pink
        new Color(255f/255f, 0f/255f, 255f/255f),    // Magenta
        new Color(180f/255f, 60f/255f, 255f/255f),   // Purple
        new Color(50f/255f, 150f/255f, 255f/255f),   // Blue
        new Color(0f/255f, 230f/255f, 255f/255f),    // Cyan
        new Color(64f/255f, 224f/255f, 208f/255f),   // Turquoise
        new Color(60f/255f, 255f/255f, 180f/255f),   // Mint
        new Color(50f/255f, 255f/255f, 50f/255f),    // Green
        new Color(200f/255f, 255f/255f, 50f/255f),   // Lime
        new Color(255f/255f, 240f/255f, 0f/255f),    // Yellow
        new Color(255f/255f, 140f/255f, 0f/255f),    // Orange
        new Color(255f/255f, 127f/255f, 80f/255f)    // Coral
    };
    public float colorChangeSpeed = 0.15f;
    private float colorTimer = 0f;
    private Color currentBlockColor;
    public float emissionIntensity = 0.2f;
    public float metallic = 0.3f;
    public float smoothness = 0.75f;

    [Header("References")]
    public GameObject blockPrefab;
    public Material blockMaterial;
    public Material fallingPieceMaterial;
    public Text scoreText;
    public Text hardModeText;
    public Text allTimeText;
    public Camera mainCamera;
    public GameObject glowPlane;
    public GameObject gameOverPanel;
    public GameObject revivePanel;
    public Text finalScoreText;
    public CircularCountdownTimer countdownTimer;
    public GameObject baseBlock; // Reference to BaseBlock GameObject
    private GameObject towerParent; // Parent object to hold all blocks

    [Header("Game State")]
    private GameObject currentBlock;
    private GameObject lastBlock;
    private Vector3 currentBlockSize;
    private Vector3 spawnPosition;
    private bool movingOnX = true;
    private bool gameStarted = false;
    private bool gameOver = false;
    private bool isZoomingOut = false;
    private bool hasRevived = false;
    private bool isReviving = false;
    private bool justRevived = false;
    private float zoomOutTimer = 0f;
    private float zoomOutDuration = 2f;
    private int score = 0;
    private int highScore = 0;
    private float currentMoveSpeed;
    private float moveDirection = 1f;
    private float colorProgress = 0f;
    private Vector3 initialCameraPos;
    private Vector3 gameOverCameraPos;
    private Vector3 beforeReviveCameraPos;
    private float initialCameraSize;
    private float beforeReviveCameraSize;

    void Start()
    {
        LoadHighScore();
        currentMoveSpeed = blockMoveSpeed;
        currentBlockSize = new Vector3(4f, blockHeight, blockDepth);
        
        // Create tower parent object to hold all blocks
        towerParent = new GameObject("TowerBlocks");
        towerParent.transform.position = Vector3.zero;
        
        // Find the base block
        lastBlock = baseBlock != null ? baseBlock : GameObject.Find("BaseBlock");
        
        // Parent BaseBlock to towerParent
        if (lastBlock != null)
        {
            lastBlock.transform.SetParent(towerParent.transform);
        }
        
        // Set base block to starting color
        if (lastBlock != null)
        {
            Renderer baseRenderer = lastBlock.GetComponent<Renderer>();
            if (baseRenderer != null && blockMaterial != null)
            {
                Material baseMat = new Material(blockMaterial);
                Color startColor = GetCurrentColor();
                baseMat.color = startColor;
                
                // Smooth glossy finish
                baseMat.SetFloat("_Metallic", metallic);
                baseMat.SetFloat("_Glossiness", smoothness);
                
                if (emissionIntensity > 0)
                {
                    baseMat.EnableKeyword("_EMISSION");
                    baseMat.SetColor("_EmissionColor", startColor * emissionIntensity);
                }
                
                baseRenderer.material = baseMat;
                baseRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                baseRenderer.receiveShadows = true;
            }
        }
        
        // Base block is at Y=-1, first block should be at Y=-0.52 to sit perfectly on top (no gap)
        spawnPosition = new Vector3(0, -0.52f, 0);
        
        // Store initial camera position
        if (mainCamera != null)
        {
            initialCameraPos = mainCamera.transform.position;
            initialCameraSize = mainCamera.orthographicSize;
        }
        
        // Initialize glow plane
        UpdateGlowPlane(GetCurrentColor());
        
        UpdateUI();
        SpawnNewBlock();
        gameStarted = true;
    }

    void Update()
    {
        if (gameOver)
        {
            // Handle zoom out animation
            if (isZoomingOut)
            {
                zoomOutTimer += Time.deltaTime;
                float t = Mathf.Clamp01(zoomOutTimer / zoomOutDuration);
                
                // Smooth zoom out
                if (mainCamera != null)
                {
                    mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, gameOverCameraPos, t);
                    // Zoom out less - only 1.5x
                    mainCamera.orthographicSize = Mathf.Lerp(initialCameraSize, initialCameraSize * 1.5f, t);
                }
                
                // Show revive or game over after zoom completes
                if (t >= 1f)
                {
                    isZoomingOut = false;
                    
                    // Show revive panel if hasn't revived yet
                    if (!hasRevived)
                    {
                        ShowRevivePanel();
                    }
                    else
                    {
                        ShowGameOver();
                    }
                }
            }
            // Handle zoom in during revive
            else if (isReviving)
            {
                zoomOutTimer += Time.deltaTime;
                float t = Mathf.Clamp01(zoomOutTimer / zoomOutDuration);
                
                // Smooth zoom back in
                if (mainCamera != null)
                {
                    mainCamera.transform.position = Vector3.Lerp(beforeReviveCameraPos, mainCamera.transform.position, t);
                    mainCamera.orthographicSize = Mathf.Lerp(beforeReviveCameraSize, initialCameraSize, t);
                }
                
                // Resume game after zoom completes
                if (t >= 1f)
                {
                    isReviving = false;
                    gameOver = false;
                    SpawnNewBlock();
                }
            }
            return;
        }

        // Update color timer continuously for smooth glow transitions
        colorTimer += Time.deltaTime * colorChangeSpeed;
        
        // Only update glow plane, not the current block
        if (!gameOver)
        {
            Color currentColor = GetCurrentColor();
            UpdateGlowPlane(currentColor);
        }

        if (currentBlock != null)
        {
            MoveBlock();
        }

        // Detect tap/click - Using new Input System compatible code
        bool inputDetected = false;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            inputDetected = true;
        }
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            inputDetected = true;
        }

        if (inputDetected)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayTap();
            PlaceBlock();
        }

        // Smooth camera follow
        UpdateCameraPosition();
    }

    void MoveBlock()
    {
        Vector3 movement = movingOnX ? Vector3.right : Vector3.forward;
        currentBlock.transform.Translate(movement * currentMoveSpeed * moveDirection * Time.deltaTime);

        float boundary = 6f;
        if (movingOnX)
        {
            float xPos = currentBlock.transform.position.x;
            if (xPos > boundary || xPos < -boundary)
            {
                moveDirection *= -1;
                // Clamp position to prevent getting stuck outside boundary
                Vector3 pos = currentBlock.transform.position;
                pos.x = Mathf.Clamp(pos.x, -boundary, boundary);
                currentBlock.transform.position = pos;
            }
        }
        else
        {
            float zPos = currentBlock.transform.position.z;
            if (zPos > boundary || zPos < -boundary)
            {
                moveDirection *= -1;
                // Clamp position to prevent getting stuck outside boundary
                Vector3 pos = currentBlock.transform.position;
                pos.z = Mathf.Clamp(pos.z, -boundary, boundary);
                currentBlock.transform.position = pos;
            }
        }
    }

    void SpawnNewBlock()
    {
        movingOnX = !movingOnX;
        moveDirection = 1f;

        // Only add blockHeight if:
        // 1. This is NOT the first block (score > 0)
        // 2. AND we're not just coming back from a revive
        if (score > 0 && !justRevived)
        {
            spawnPosition.y += blockHeight;
        }
        
        // Reset the justRevived flag after using it
        justRevived = false;

        // Create new block
        currentBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        currentBlock.name = "Block_" + score;
        currentBlock.transform.localScale = currentBlockSize;
        currentBlock.transform.SetParent(towerParent.transform); // Parent to tower
        
        // Remove collider from moving block to prevent physics collisions
        Collider col = currentBlock.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }

        if (movingOnX)
        {
            currentBlock.transform.position = new Vector3(-6f, spawnPosition.y, spawnPosition.z);
        }
        else
        {
            currentBlock.transform.position = new Vector3(spawnPosition.x, spawnPosition.y, -6f);
        }

        // Get the next color when spawning - this color will stay fixed for this block
        currentBlockColor = GetCurrentColor();
        
        // Advance the color timer so next block gets a different color
        colorTimer += 1f;

        // Assign material with the fixed color
        Renderer renderer = currentBlock.GetComponent<Renderer>();
        if (renderer != null && blockMaterial != null)
        {
            Material newMat = new Material(blockMaterial);
            newMat.color = currentBlockColor;
            
            // Vibrant glossy finish for poppy colors
            newMat.SetFloat("_Metallic", metallic);
            newMat.SetFloat("_Glossiness", smoothness);
            
            // Slight emission for extra pop
            if (emissionIntensity > 0)
            {
                newMat.EnableKeyword("_EMISSION");
                newMat.SetColor("_EmissionColor", currentBlockColor * emissionIntensity);
            }
            
            renderer.material = newMat;
            
            // Enable shadow casting and receiving
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }

        // Update glow plane color to match
        UpdateGlowPlane(currentBlockColor);
    }

    void UpdateCameraPosition()
    {
        if (mainCamera != null && spawnPosition.y > 0f && !isZoomingOut)
        {
            Vector3 targetPos = initialCameraPos;
            targetPos.y = initialCameraPos.y + spawnPosition.y + 1f;
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, targetPos, Time.deltaTime * cameraFollowSpeed);
        }
    }

    void PlaceBlock()
    {
        if (currentBlock == null || gameOver) return;

        float overlap;
        float hangover;
        Vector3 newSize = currentBlockSize;
        Vector3 newPosition = currentBlock.transform.position;
        bool isPerfectPlacement = false;

        if (movingOnX)
        {
            float lastX = lastBlock.transform.position.x;
            float currentX = currentBlock.transform.position.x;
            float lastWidth = lastBlock.transform.localScale.x;

            overlap = lastWidth - Mathf.Abs(currentX - lastX);
            hangover = currentBlockSize.x - overlap;
            
            // Check for perfect placement
            if (Mathf.Abs(currentX - lastX) < perfectPlacementThreshold)
            {
                isPerfectPlacement = true;
                overlap = lastWidth; // Perfect alignment
                hangover = 0;
            }

            // Game over only if there's absolutely no overlap
            if (overlap <= minBlockWidth * 0.1f)
            {
                GameOver();
                return;
            }

            newSize.x = overlap;
            newPosition.x = isPerfectPlacement ? lastX : (lastX + currentX) / 2f;

            // Create falling piece
            if (hangover > 0.1f && !isPerfectPlacement)
            {
                CreateFallingPiece(new Vector3(hangover, blockHeight, currentBlockSize.z),
                    new Vector3(currentX > lastX ? currentX + overlap / 2f : currentX - overlap / 2f, 
                    currentBlock.transform.position.y, currentBlock.transform.position.z));
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPieceFall();
            }
        }
        else
        {
            float lastZ = lastBlock.transform.position.z;
            float currentZ = currentBlock.transform.position.z;
            float lastDepth = lastBlock.transform.localScale.z;

            overlap = lastDepth - Mathf.Abs(currentZ - lastZ);
            hangover = currentBlockSize.z - overlap;
            
            // Check for perfect placement
            if (Mathf.Abs(currentZ - lastZ) < perfectPlacementThreshold)
            {
                isPerfectPlacement = true;
                overlap = lastDepth; // Perfect alignment
                hangover = 0;
            }

            // Game over only if there's absolutely no overlap
            if (overlap <= minBlockWidth * 0.1f)
            {
                GameOver();
                return;
            }

            newSize.z = overlap;
            newPosition.z = isPerfectPlacement ? lastZ : (lastZ + currentZ) / 2f;

            // Create falling piece
            if (hangover > 0.1f && !isPerfectPlacement)
            {
                CreateFallingPiece(new Vector3(currentBlockSize.x, blockHeight, hangover),
                    new Vector3(currentBlock.transform.position.x, currentBlock.transform.position.y,
                    currentZ > lastZ ? currentZ + overlap / 2f : currentZ - overlap / 2f));
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPieceFall();
            }
        }

        // Check minimum size - only fail if block is impossibly small
        if (newSize.x < minBlockWidth * 0.2f || newSize.z < minBlockWidth * 0.2f)
        {
            GameOver();
            return;
        }

        // Update block
        currentBlock.transform.localScale = newSize;
        currentBlock.transform.position = newPosition;
        currentBlockSize = newSize;
        spawnPosition = newPosition;

        lastBlock = currentBlock;
        
        // Award points
        if (isPerfectPlacement)
        {
            score += 2;
            CreatePerfectPlacementEffect(newPosition);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayPerfectPlace();
        }
        else
        {
            score++;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBlockPlace();
        }
        
        currentMoveSpeed += blockSpeedIncrease;

        UpdateUI();
        SpawnNewBlock();
    }

    void CreateFallingPiece(Vector3 size, Vector3 position)
    {
        GameObject fallingPiece = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fallingPiece.name = "FallingPiece";
        fallingPiece.transform.localScale = size;
        fallingPiece.transform.position = position;
        
        // Set to FallingPiece layer to avoid collisions with moving blocks
        fallingPiece.layer = LayerMask.NameToLayer("Default");

        // Use the same color as the current block that was just placed
        Renderer renderer = fallingPiece.GetComponent<Renderer>();
        if (renderer != null && fallingPieceMaterial != null)
        {
            Material newMat = new Material(fallingPieceMaterial);
            newMat.color = currentBlockColor;
            
            // Smooth glossy finish
            newMat.SetFloat("_Metallic", metallic);
            newMat.SetFloat("_Glossiness", smoothness);
            
            if (emissionIntensity > 0)
            {
                newMat.EnableKeyword("_EMISSION");
                newMat.SetColor("_EmissionColor", currentBlockColor * emissionIntensity);
            }
            
            renderer.material = newMat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
        }

        Rigidbody rb = fallingPiece.AddComponent<Rigidbody>();
        rb.useGravity = true;
        
        // Remove collider from falling piece so it doesn't interfere with moving blocks
        Collider col = fallingPiece.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }

        Destroy(fallingPiece, 3f);
    }

    void GameOver()
    {
        gameOver = true;
        isZoomingOut = true;
        zoomOutTimer = 0f;
        
        // Deactivate base block and tower
        if (towerParent != null)
        {
            towerParent.SetActive(false);
        }

        // Play sounds
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
            AudioManager.Instance.PlayCameraZoom();
        }

        // Calculate camera position to view entire tower - biased more towards the top
        if (mainCamera != null)
        {
            float towerHeight = spawnPosition.y;
            // Position camera at 70% height to show more of the top
            gameOverCameraPos = new Vector3(initialCameraPos.x, towerHeight * 0.7f, initialCameraPos.z);
        }

        // Make the current block fall
        if (currentBlock != null)
        {
            Collider col = currentBlock.AddComponent<BoxCollider>();
            Rigidbody rb = currentBlock.AddComponent<Rigidbody>();
            rb.useGravity = true;
            Destroy(currentBlock, 3f);
        }

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }
    }

    void ShowGameOver()
    {
        UpdateUI();
        
        // Show game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // Update final score
        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + score.ToString();
        }
        
        Debug.Log("GAME OVER! Score: " + score);
    }

    void ShowRevivePanel()
    {
        if (revivePanel != null)
        {
            revivePanel.SetActive(true);
            
            // Start countdown timer
            if (countdownTimer != null)
            {
                countdownTimer.StartCountdown(() => {
                    // When countdown reaches 0, decline revive
                    OnDeclineRevive();
                });
            }
        }
    }

    public void OnRevive()
    {
        // Stop countdown timer
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }
        
        // Hide revive panel
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        // Reactivate base block and tower
        if (towerParent != null)
        {
            towerParent.SetActive(true);
        }
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayRevive();
        
        hasRevived = true;
        isReviving = true;
        isZoomingOut = false;
        zoomOutTimer = 0f;
        justRevived = true; // Mark that we just revived
        
        // Store current camera position before zooming back
        beforeReviveCameraPos = mainCamera.transform.position;
        beforeReviveCameraSize = mainCamera.orthographicSize;
        
        // Calculate target camera position (back to following tower)
        Vector3 targetPos = initialCameraPos;
        targetPos.y = initialCameraPos.y + spawnPosition.y + 1f;
        mainCamera.transform.position = targetPos;
        
        // The spawnPosition is already at the correct Y position from the last placed block
        // justRevived flag will prevent SpawnNewBlock from adding blockHeight
    }

    public void OnDeclineRevive()
    {
        // Stop countdown timer
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }
        
        // Hide revive panel
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        hasRevived = true;
        ShowGameOver();
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    // Called from Restart Button - plays ad then restarts
    public void RestartGameWithAd()
    {
        StartCoroutine(PlayAdThenRestart());
    }
    
    private IEnumerator PlayAdThenRestart()
    {
        bool adFinished = false;
        
        if (AdManager.Instance != null)
        {
            System.Action onAdClosed = () => {
                adFinished = true;
            };
            
            AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
            
            float timeout = 10f;
            float elapsed = 0f;
            
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(0.3f);
        }
        
        RestartGame();
    }
    
    // Called from Revive Button - plays rewarded ad then revives
    public void RevivePlayerWithAd()
    {
        StartCoroutine(PlayRewardedAdThenRevive());
    }
    
    private IEnumerator PlayRewardedAdThenRevive()
    {
        bool adFinished = false;
        bool rewarded = false;
        
        // Stop countdown timer when player clicks revive button
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }
        
        if (AdManager.Instance != null)
        {
            System.Action onRewarded = () => {
                rewarded = true;
                adFinished = true;
            };
            
            System.Action onFailed = () => {
                adFinished = true;
            };
            
            AdManager.Instance.ShowRewardedAd(onRewarded, onFailed);
            
            float timeout = 30f;
            float elapsed = 0f;
            
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            if (rewarded)
            {
                OnRevive();
            }
            else
            {
                // Ad failed or not watched, decline revive
                OnDeclineRevive();
            }
        }
        else
        {
            // No ad manager, just revive
            yield return new WaitForSecondsRealtime(0.3f);
            OnRevive();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();

        if (hardModeText != null)
            hardModeText.text = "HARD MODE\n" + score.ToString();

        if (allTimeText != null)
            allTimeText.text = "ALL TIME ★\n" + highScore.ToString();
    }

    void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("TowerGame_HighScore", 0);
    }

    void SaveHighScore()
    {
        PlayerPrefs.SetInt("TowerGame_HighScore", highScore);
        PlayerPrefs.Save();
    }

    public Color GetCurrentColor()
    {
        if (colorPalette.Length == 0) return Color.white;
        
        // Use the continuously updating colorTimer for smooth transitions
        int colorCount = colorPalette.Length;
        
        // Calculate which two colors to lerp between
        float scaledProgress = colorTimer * colorCount;
        int colorIndex = Mathf.FloorToInt(scaledProgress) % colorCount;
        int nextColorIndex = (colorIndex + 1) % colorCount;
        float lerpAmount = scaledProgress - Mathf.Floor(scaledProgress);
        
        // Smooth lerp between two adjacent colors
        return Color.Lerp(colorPalette[colorIndex], colorPalette[nextColorIndex], lerpAmount);
    }

    void UpdateGlowPlane(Color color)
    {
        if (glowPlane != null)
        {
            Renderer renderer = glowPlane.GetComponent<Renderer>();
            if (renderer != null && renderer.material != null)
            {
                renderer.material.color = color;
                renderer.material.EnableKeyword("_EMISSION");
                // Much less emission for the plane
                renderer.material.SetColor("_EmissionColor", color * emissionIntensity * 0.5f);
            }
        }
    }

    void CreatePerfectPlacementEffect(Vector3 position)
    {
        // Create small glowing white square particles that fall down
        GameObject particleObj = new GameObject("PerfectEffect");
        particleObj.transform.position = position + Vector3.up * 2f; // Start above the block
        
        ParticleSystem ps = particleObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1.5f;
        main.startSpeed = 1f;
        main.startSize = 0.15f; // Small squares
        main.startColor = Color.white;
        main.maxParticles = 25;
        main.loop = false;
        main.gravityModifier = 0.3f; // Fall down gently
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 25) });
        
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(currentBlockSize.x * 1.2f, 0.5f, currentBlockSize.z * 1.2f);
        
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.y = -2f; // Fall downward
        
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
        
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        
        // Create glowing material
        Material glowMat = new Material(Shader.Find("Sprites/Default"));
        glowMat.color = Color.white;
        glowMat.EnableKeyword("_EMISSION");
        glowMat.SetColor("_EmissionColor", Color.white * 2f); // Glowing white
        renderer.material = glowMat;
        
        Destroy(particleObj, 3f);
    }
}
}
