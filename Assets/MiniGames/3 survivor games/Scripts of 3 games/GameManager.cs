using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    
    [Header("Revive System")]
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private CircularCountdownTimer circularCountdownTimer;
    [SerializeField] private UnityEngine.UI.Text countdownText; // For 3-2-1-GO countdown
    private PlayerHealth playerHealth;
    private float savedHealth;
    private bool isReviving = false;
    
    private void Awake()
    {
        // Singleton pattern - but DON'T persist across scenes for multi-game support
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        // Removed DontDestroyOnLoad to allow each scene to have its own GameManager
    }
    
    private void Start()
    {
        // Find player
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        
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
    }
    
    public static void RestartGame()
    {
        Debug.Log("GameManager: Restarting game...");
        
        // Show ad before restarting
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitial();
        }
        
        // Reset time scale FIRST before loading scene
        Time.timeScale = 1f;
        
        // Use build index instead of scene name for more reliable loading
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log($"GameManager: Reloading scene at build index {currentSceneIndex}");
        
        // Reload the scene by build index
        SceneManager.LoadScene(currentSceneIndex);
    }
    
    public static void GameOver()
    {
        Debug.Log("GameManager: Game Over!");
        // Keep time scale at 1 for coroutines to work
        Time.timeScale = 1f;
    }
    
    /// <summary>
    /// Show revive panel with circular countdown - called by PlayerHealth when player dies
    /// </summary>
    public void ShowRevivePanel()
    {
        Debug.Log("[SurvivorGame] Showing revive panel...");
        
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
            // Fallback: show game over immediately
            OnReviveCountdownComplete();
        }
    }
    
    private System.Collections.IEnumerator ShowGameOverAfterCountdown(float delay)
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
        
        // Find GameOverUI (even if inactive)
        GameOverUI[] allGameOverUIs = Resources.FindObjectsOfTypeAll<GameOverUI>();
        GameOverUI gameOverUI = null;
        
        // Find the one in the current scene (not in prefabs)
        foreach (GameOverUI ui in allGameOverUIs)
        {
            if (ui.gameObject.scene.isLoaded)
            {
                gameOverUI = ui;
                break;
            }
        }
        
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            Debug.LogError("[SurvivorGame] GameOverUI not found!");
        }
    }
    
    /// <summary>
    /// Revive button clicked - show rewarded ad
    /// </summary>
    public void OnReviveButtonClicked()
    {
        Debug.Log("[SurvivorGame] ===== REVIVE BUTTON CLICKED =====");

        if (isReviving)
        {
            Debug.LogWarning("[SurvivorGame] Already reviving!");
            return;
        }

        // Try to find AdManager
        AdManager adManager = AdManager.Instance;
        if (adManager == null)
        {
            Debug.LogWarning("[SurvivorGame] AdManager.Instance is null, searching...");
            adManager = FindFirstObjectByType<AdManager>();
        }

        if (adManager != null)
        {
            bool isAdReady = adManager.IsRewardedAdReady();
            Debug.Log($"[SurvivorGame] Rewarded ad ready: {isAdReady}");
            
            if (!isAdReady)
            {
                Debug.LogWarning("[SurvivorGame] ⚠️ Rewarded ad not ready, loading...");
                adManager.LoadRewardedAd();
                return;
            }

            Debug.Log("[SurvivorGame] Showing rewarded ad...");
            adManager.ShowRewardedAd(
                onRewarded: () =>
                {
                    Debug.Log("[SurvivorGame] ✅ Revive ad watched - starting countdown");
                    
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
                    Debug.Log("[SurvivorGame] ❌ Revive ad failed or skipped");
                }
            );
        }
        else
        {
            Debug.LogError("[SurvivorGame] ❌ AdManager not found!");
            // Fallback for testing
            Debug.LogWarning("[SurvivorGame] FALLBACK: Reviving without ad");
            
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
        isReviving = true;
        
        // Stop the game during countdown
        Time.timeScale = 0f;
        
        // Hide game over UI
        GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>();
        if (gameOverUI != null)
        {
            gameOverUI.gameObject.SetActive(false);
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
    /// Restore player health and re-enable gameplay
    /// </summary>
    private void RevivePlayer()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            // Restore 50% health
            playerHealth.RevivePlayer(0.5f);
            
            // Grant 3 seconds of invincibility
            playerHealth.GrantInvincibility(3f);
        }

        Debug.Log($"[SurvivorGame] ✅ Player revived with invincibility. Unlimited revives available.");
    }
}
