namespace MiniGame_FlappyDragon
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    /// <summary>
    /// Controls game state, scoring, and difficulty for Flappy Dragon mini-game
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private UIManager uiManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private GameObject revivePanel;
        [SerializeField] private CircularCountdownTimer circularCountdownTimer;
        [SerializeField] private UnityEngine.UI.Text countdownText; // For revive countdown (legacy)

    [Header("Game State")]
    public GameState currentState = GameState.MainMenu;

    [Header("Score Settings")]
    [SerializeField] private float scoreMultiplier = 10f;
    [SerializeField] private int coinValue = 10;
    private float score = 0f;
    private int coins = 0;
    private float highScore = 0f;

    [Header("Game Speed Settings")]
    [SerializeField] private float startGameSpeed = 4f;
    [SerializeField] private float maxGameSpeed = 8f;
    [SerializeField] private float speedIncreaseRate = 0.2f;
    private float currentGameSpeed;

    [Header("Difficulty Settings")]
    [SerializeField] private float startSpawnRate = 2f;
    [SerializeField] private float minSpawnRate = 1.5f;
    [SerializeField] private float spawnRateDecreaseSpeed = 0.005f;
    private float currentSpawnRate;

    private float gameTime = 0f;

    // Revive system
    private PlayerController playerController;
    private Vector3 savedPlayerPosition;
    private bool wasRevived = false;

    public float CurrentGameSpeed => currentGameSpeed;
    public float CurrentSpawnRate => currentSpawnRate;
    public float Score => score;
    public int Coins => coins;
    public float HighScore => highScore;

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    private void Awake()
    {
        LoadHighScore();
    }

    private void Start()
    {
        // Find references if not assigned
        if (uiManager == null)
        {
            uiManager = FindFirstObjectByType<UIManager>();
        }
        if (audioManager == null)
        {
            audioManager = FindFirstObjectByType<AudioManager>();
        }

        // Find player
        playerController = FindFirstObjectByType<PlayerController>();

        // Hide countdown text initially
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
        
        // Hide revive panel initially
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }

        InitializeGame();
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            UpdateGameplay();
        }
    }

    private void InitializeGame()
    {
        currentGameSpeed = startGameSpeed;
        currentSpawnRate = startSpawnRate;
        score = 0f;
        coins = 0;
        gameTime = 0f;
    }

    private void UpdateGameplay()
    {
        gameTime += Time.deltaTime;
        score += scoreMultiplier * Time.deltaTime;

        if (currentGameSpeed < maxGameSpeed)
        {
            currentGameSpeed += speedIncreaseRate * Time.deltaTime;
            currentGameSpeed = Mathf.Min(currentGameSpeed, maxGameSpeed);
        }

        if (currentSpawnRate > minSpawnRate)
        {
            currentSpawnRate -= spawnRateDecreaseSpeed * Time.deltaTime;
            currentSpawnRate = Mathf.Max(currentSpawnRate, minSpawnRate);
        }

        if (uiManager != null)
        {
            uiManager.UpdateScore(Mathf.FloorToInt(score));
            uiManager.UpdateTimer(gameTime);
        }
    }

    public void StartGame()
    {
        InitializeGame();
        currentState = GameState.Playing;
        Time.timeScale = 1f;

        if (uiManager != null)
        {
            uiManager.ShowGameplayUI();
        }
    }

    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
        }
    }

    public void GameOver()
    {
        if (currentState != GameState.Playing) return;

        // Save player position for potential revive
        if (playerController != null)
        {
            savedPlayerPosition = playerController.transform.position;
        }

        currentState = GameState.GameOver;
        // Keep time scale at 1 for coroutines to work
        Time.timeScale = 1f;

        if (score > highScore)
        {
            highScore = score;
            SaveHighScore();
        }

        if (audioManager != null)
        {
            audioManager.PlayDeathSound();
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
                StartCoroutine(ShowGameOverAfterDelay(5f));
            }
        }
        else
        {
            // Fallback: show game over UI immediately
            if (uiManager != null)
            {
                uiManager.ShowGameOverUI();
            }
        }
    }
    
    private System.Collections.IEnumerator ShowGameOverAfterDelay(float delay)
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
        
        // Show game over UI
        if (uiManager != null)
        {
            uiManager.ShowGameOverUI();
        }
    }

    public void RestartGame()
    {
        // Show ad before restarting
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitial();
        }
        
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        // Don't call StartGame() here - let the player press Start button
        currentState = GameState.MainMenu;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        Screen.orientation = ScreenOrientation.Portrait;
        SceneManager.LoadScene("MainMenu");
    }

    public void AddCoin()
    {
        coins++;
        score += coinValue;

        if (audioManager != null)
        {
            audioManager.PlayCoinSound();
        }
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetFloat("FlappyDragon_HighScore", highScore);
        PlayerPrefs.Save();
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetFloat("FlappyDragon_HighScore", 0f);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Revive button clicked - show rewarded ad
    /// </summary>
    public void OnReviveButtonClicked()
    {
        Debug.Log("[EndlessRunner] ===== REVIVE BUTTON CLICKED =====");

        // Try to find AdManager
        AdManager adManager = AdManager.Instance;
        if (adManager == null)
        {
            Debug.LogWarning("[EndlessRunner] AdManager.Instance is null, searching...");
            adManager = FindFirstObjectByType<AdManager>();
        }

        if (adManager != null)
        {
            bool isAdReady = adManager.IsRewardedAdReady();
            Debug.Log($"[EndlessRunner] Rewarded ad ready: {isAdReady}");
            
            if (!isAdReady)
            {
                Debug.LogWarning("[EndlessRunner] ⚠️ Rewarded ad not ready, loading...");
                adManager.LoadRewardedAd();
                return;
            }

            Debug.Log("[EndlessRunner] Showing rewarded ad...");
            adManager.ShowRewardedAd(
                onRewarded: () =>
                {
                    Debug.Log("[EndlessRunner] ✅ Revive ad watched - starting countdown");
                    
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
                    Debug.Log("[EndlessRunner] ❌ Revive ad failed or skipped");
                }
            );
        }
        else
        {
            Debug.LogError("[EndlessRunner] ❌ AdManager not found!");
            // Fallback for testing
            Debug.LogWarning("[EndlessRunner] FALLBACK: Reviving without ad");
            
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
    private System.Collections.IEnumerator ReviveWithCountdown()
    {
        // Stop the game during countdown
        Time.timeScale = 0f;
        
        // Hide game over UI (find it in Canvas)
        GameObject gameOverUI = GameObject.Find("Canvas/GameOverUI");
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        // Make sure player is visible and keep at SAME position
        if (playerController != null)
        {
            playerController.transform.localScale = Vector3.one;
            
            // Keep player at the EXACT saved position (no movement)
            playerController.transform.position = savedPlayerPosition;
            
            // Keep player frozen during countdown
            playerController.FreezeForRevive();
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

        // NOW restore player state and allow movement
        RevivePlayer();
    }

    /// <summary>
    /// Restore player to safe position and re-enable gameplay
    /// </summary>
    private void RevivePlayer()
    {
        if (playerController == null) return;

        // Unfreeze player and grant invincibility
        playerController.UnfreezeAndRevive();

        // Reset game state to playing
        currentState = GameState.Playing;
        wasRevived = true;

        // Show gameplay UI
        if (uiManager != null)
        {
            uiManager.ShowGameplayUI();
        }

        Debug.Log($"[EndlessRunner] ✅ Player revived with invincibility. Unlimited revives available.");
    }
    }
}
