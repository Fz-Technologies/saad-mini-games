namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using System.Collections;

    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public BallController ball;
        public GameObject ballPrefab;
        public WaveManager waveManager;
        public JuiceEffects juiceEffects;
        public GameObject gameOverPanel;
        public WaveCompletePanel waveCompletePanel;
        [SerializeField] private GameObject revivePanel;
        [SerializeField] private CircularCountdownTimer circularCountdownTimer;
        [SerializeField] private UnityEngine.UI.Text countdownText; // For 3-2-1-GO countdown
    
    [Header("Game State")]
        public int score = 0;
        public int currentWave = 1;
        public int lives = 3;
        public float gameTime = 0f;
        private int activeBallCount = 0;
        private bool isSpawningBall = false;
        private bool isGameOver = false;
        private int savedLives;
        private bool isReviving = false;
    
    void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Hide revive panel initially
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        // Hide countdown text initially
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
        
        StartGame();
    }
    
    void Update()
    {
        // Update game timer
        gameTime += Time.deltaTime;
    }
    
    public void StartGame()
    {
        score = 0;
        currentWave = 1;
        lives = 3;
        gameTime = 0f;
        isSpawningBall = false;
        isGameOver = false;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Spawn first wave
        waveManager.SpawnWave(currentWave);
        
        // Launch ball after a short delay
        StartCoroutine(LaunchBallDelayed(1f));
    }
    
        IEnumerator LaunchBallDelayed(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (ball != null)
            {
                ball.SetReferences(this, juiceEffects);
                ball.Launch();
            }
            isSpawningBall = false; // Reset flag after ball is launched
        }
    
    public void OnBrickDestroyed(int points)
    {
        score += points;
        
        // Notify wave manager that a brick was destroyed
        if (points > 0) // Only count breakable bricks
        {
            waveManager.OnBreakableBrickDestroyed();
        }
        
        Debug.Log($"Score: {score}");
    }
    
    public void OnWaveComplete()
    {
        Debug.Log($"Wave {currentWave} Complete!");
        
        // Destroy all balls immediately
        BallController[] allBalls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
        foreach (BallController ballCtrl in allBalls)
        {
            Destroy(ballCtrl.gameObject);
        }
        Debug.Log($"Destroyed {allBalls.Length} ball(s)");
        
        // Increment wave
        currentWave++;
        
        // Reset lives to 3 for new wave
        lives = 3;
        Debug.Log("Lives reset to 3 for new wave");
        
        // Show wave complete panel by activating it
        if (waveCompletePanel != null)
        {
            Debug.Log("Activating WaveCompletePanel GameObject");
            waveCompletePanel.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("waveCompletePanel reference is null! Starting next wave immediately.");
            // If no panel, start next wave immediately (fallback)
            StartCoroutine(StartNextWave());
        }
    }
    
    public void StartNextWaveFromPanel()
    {
        // Called from WaveCompletePanel when Next button is pressed
        StartCoroutine(StartNextWave());
    }
    
    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(1f);
        
        // Spawn next wave
        waveManager.SpawnWave(currentWave);
        
        // Spawn and launch new ball
        yield return new WaitForSeconds(0.5f);
        
        if (ballPrefab != null)
        {
            Vector3 spawnPos = new Vector3(0, -6, 0);
            GameObject newBallObj = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
            ball = newBallObj.GetComponent<BallController>();
            
            if (ball != null)
            {
                ball.SetReferences(this, juiceEffects);
                yield return new WaitForSeconds(0.5f);
                ball.Launch();
                Debug.Log("New ball spawned for next wave");
            }
        }
        
        isSpawningBall = false;
    }
    
    public void OnBallLost()
    {
        if (isGameOver) return;
        
        // Play ball lost sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBallLost();
        }
        
        // Decrease life for each ball that falls
        lives--;
        Debug.Log($"Ball fell! Lives decreased to: {lives}");
        
        // Count remaining balls (subtract 1 for the ball that's about to be destroyed)
        activeBallCount = FindObjectsByType<BallController>(FindObjectsSortMode.None).Length - 1;
        Debug.Log($"Remaining balls after this one: {activeBallCount}");
        
        // If no balls left and lives > 0, spawn a new ball
        if (activeBallCount <= 0 && lives > 0 && !isSpawningBall)
        {
            Debug.Log("No balls remaining. Spawning new ball...");
            isSpawningBall = true;
            StartCoroutine(SpawnNewBall());
        }
        // If no balls left and lives <= 0, game over
        else if (activeBallCount <= 0 && lives <= 0)
        {
            Debug.Log("Game Over! No lives remaining!");
            isSpawningBall = false;
            isGameOver = true;
            StartCoroutine(ShowGameOverDelayed(1f));
        }
        // If other balls are still active, continue playing
        else if (activeBallCount > 0)
        {
            Debug.Log($"{activeBallCount} ball(s) still active, continuing...");
        }
    }
    
    IEnumerator SpawnNewBall()
    {
        yield return new WaitForSeconds(1f);
        
        // Always instantiate a new ball from prefab
        if (ballPrefab != null)
        {
            Vector3 spawnPos = new Vector3(0, -6, 0);
            GameObject newBallObj = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
            BallController newBall = newBallObj.GetComponent<BallController>();
            
            if (newBall != null)
            {
                // Update the ball reference
                ball = newBall;
                
                // Set references for the new ball
                newBall.SetReferences(this, juiceEffects);
                
                // Launch the new ball
                yield return new WaitForSeconds(0.5f);
                newBall.Launch();
                Debug.Log("New ball spawned and launched from prefab");
            }
            else
            {
                Debug.LogError("Ball prefab doesn't have BallController component!");
            }
        }
        else
        {
            Debug.LogError("Cannot spawn ball - ballPrefab is not assigned!");
        }
        
        isSpawningBall = false;
    }
    
        public void OnBallDuplicated()
        {
            lives++;
            Debug.Log($"Ball duplicated! Lives increased to: {lives}");
            
            if (juiceEffects != null)
            {
                juiceEffects.OnBallDuplicated();
            }
        }
    
    IEnumerator RestartGameDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        RestartGame();
    }
    
    IEnumerator ShowGameOverDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // Save current state for revive
        savedLives = lives;
        
        // Play game over sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
        
        // Show revive panel with circular countdown
        if (revivePanel != null)
        {
            revivePanel.SetActive(true);
            
            // Start circular countdown timer
            if (circularCountdownTimer != null)
            {
                circularCountdownTimer.StartCountdown(OnReviveCountdownComplete);
            }
            else
            {
                // Fallback: show game over after 5 seconds
                StartCoroutine(ShowGameOverAfterCountdown(5f));
            }
        }
        else
        {
            // Fallback: show game over panel immediately
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }
    }
    
    private IEnumerator ShowGameOverAfterCountdown(float delay)
    {
        yield return new WaitForSeconds(delay);
        OnReviveCountdownComplete();
    }
    
    /// <summary>
    /// Called when the revive countdown reaches 0
    /// </summary>
    private void OnReviveCountdownComplete()
    {
        // Hide revive panel
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        // Show game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Revive button clicked - show rewarded ad
    /// </summary>
    public void OnReviveButtonClicked()
    {
        Debug.Log("[BrickBreaker] ===== REVIVE BUTTON CLICKED =====");

        if (isReviving)
        {
            Debug.LogWarning("[BrickBreaker] Already reviving!");
            return;
        }

        // Try to find AdManager
        AdManager adManager = AdManager.Instance;
        if (adManager == null)
        {
            Debug.LogWarning("[BrickBreaker] AdManager.Instance is null, searching...");
            adManager = FindFirstObjectByType<AdManager>();
        }

        if (adManager != null)
        {
            bool isAdReady = adManager.IsRewardedAdReady();
            Debug.Log($"[BrickBreaker] Rewarded ad ready: {isAdReady}");
            
            if (!isAdReady)
            {
                Debug.LogWarning("[BrickBreaker] ⚠️ Rewarded ad not ready, loading...");
                adManager.LoadRewardedAd();
                return;
            }

            Debug.Log("[BrickBreaker] Showing rewarded ad...");
            adManager.ShowRewardedAd(
                onRewarded: () =>
                {
                    Debug.Log("[BrickBreaker] ✅ Revive ad watched - starting countdown");
                    
                    // Stop circular countdown timer
                    if (circularCountdownTimer != null)
                    {
                        circularCountdownTimer.StopCountdown();
                    }
                    
                    // Hide revive panel
                    if (revivePanel != null)
                    {
                        revivePanel.SetActive(false);
                    }
                    
                    StartCoroutine(ReviveWithCountdown());
                },
                onFailed: () =>
                {
                    Debug.Log("[BrickBreaker] ❌ Revive ad failed or skipped");
                }
            );
        }
        else
        {
            Debug.LogError("[BrickBreaker] ❌ AdManager not found!");
            // Fallback for testing
            Debug.LogWarning("[BrickBreaker] FALLBACK: Reviving without ad");
            
            // Stop circular countdown timer
            if (circularCountdownTimer != null)
            {
                circularCountdownTimer.StopCountdown();
            }
            
            // Hide revive panel
            if (revivePanel != null)
            {
                revivePanel.SetActive(false);
            }
            
            StartCoroutine(ReviveWithCountdown());
        }
    }

    /// <summary>
    /// Revive player with 3-second countdown
    /// </summary>
    private IEnumerator ReviveWithCountdown()
    {
        isReviving = true;
        
        // Stop the game during countdown
        Time.timeScale = 0f;
        
        // Hide game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Show countdown text
        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        // 3-second countdown (using unscaled time since timeScale is 0)
        for (int i = 3; i > 0; i--)
        {
            if (countdownText != null)
            {
                countdownText.text = i.ToString();
                countdownText.fontSize = 150; // Big text
            }
            
            yield return new WaitForSecondsRealtime(1f);
        }

        // GO!
        if (countdownText != null)
        {
            countdownText.text = "GO!";
        }

        yield return new WaitForSecondsRealtime(0.5f);

        // Hide countdown
        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        // Resume the game
        Time.timeScale = 1f;

        // Restore player
        RevivePlayer();
        
        isReviving = false;
    }

    /// <summary>
    /// Restore lives and spawn new ball
    /// </summary>
    private void RevivePlayer()
    {
        // Restore 2 lives
        lives = 2;
        isGameOver = false;
        isSpawningBall = true;
        
        Debug.Log($"[BrickBreaker] ✅ Player revived with {lives} lives. Spawning ball...");
        
        // Spawn a new ball
        StartCoroutine(SpawnNewBall());
    }
    
        public void RestartGame()
        {
            // Show ad before restarting
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void LoadMainMenu()
        {
            Screen.orientation = ScreenOrientation.Portrait;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
