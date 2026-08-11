namespace MiniGame_BallJumper
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    /// <summary>
    /// Manages the overall game state, score, and UI updates
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Game State")]
        public bool isGameOver = false;
        
        [Header("Score")]
        public float currentScore = 0f;
        public float maxHeight = 0f;
        public int bonusPoints = 0;
        
        [Header("UI References")]
        public UnityEngine.UI.Text scoreText;
        public UnityEngine.UI.Text gameOverText;
        public GameObject gameOverPanel;
        public GameObject revivePanel;
        public CircularCountdownTimer circularCountdownTimer;
        public UnityEngine.UI.Text countdownText; // For revive countdown (legacy)
        
        [Header("Manager References")]
        [SerializeField] private AudioManager audioManager;

        // Revive system
        private Vector3 savedPlayerPosition;
        private Vector2 savedPlayerVelocity;
        private PlayerController playerController;

        private void Start()
        {
            Time.timeScale = 1f;
            isGameOver = false;
            
            // Find player
            playerController = FindFirstObjectByType<PlayerController>();
            
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            
            if (revivePanel != null)
                revivePanel.SetActive(false);
            
            // Hide countdown text initially
            if (countdownText != null)
                countdownText.gameObject.SetActive(false);
        }

        private void Update()
        {
            // Update score display
            if (scoreText != null)
            {
                scoreText.text = Mathf.FloorToInt(currentScore).ToString();
            }
        }

        /// <summary>
        /// Updates the player's score based on height and bonus points
        /// </summary>
        public void UpdateScore(float playerHeight)
        {
            // Track max height
            if (playerHeight > maxHeight)
            {
                maxHeight = playerHeight;
            }
            
            // Score = max height + bonus points
            currentScore = maxHeight + bonusPoints;
        }

        /// <summary>
        /// Adds bonus points (from golden entities, etc.)
        /// </summary>
        public void AddBonusPoints(int points)
        {
            bonusPoints += points;
        }

        /// <summary>
        /// Triggers game over state
        /// </summary>
        public void GameOver()
        {
            if (isGameOver) return;
            
            // Save player state for potential revive
            if (playerController != null)
            {
                savedPlayerPosition = playerController.transform.position;
                savedPlayerVelocity = playerController.rb != null ? playerController.rb.linearVelocity : Vector2.zero;
                
                // Stop player completely but keep physics active
                if (playerController.rb != null)
                {
                    playerController.rb.linearVelocity = Vector2.zero;
                    playerController.rb.simulated = false;
                }
                
                // Disable launching
                playerController.canLaunch = false;
            }
            
            isGameOver = true;
            // Keep time scale at 1 for coroutines to work
            Time.timeScale = 1f;
            
            // Play game over sound
            if (audioManager == null)
            {
                audioManager = FindFirstObjectByType<AudioManager>();
            }
            
            if (audioManager != null)
            {
                audioManager.PlayGameOver();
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
                // Fallback: show game over panel immediately
                if (gameOverPanel != null)
                    gameOverPanel.SetActive(true);
            }
            
            if (gameOverText != null)
                gameOverText.text = "Game Over!\nFinal Score: " + Mathf.FloorToInt(currentScore);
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
            
            // Show game over panel
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }

        /// <summary>
        /// Restarts the current scene
        /// </summary>
        public void RestartGame()
        {
            Debug.Log("RestartGame called!");
            
            // Show ad before restarting
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
            
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// Loads the main menu scene
        /// </summary>
        public void LoadMainMenu()
        {
            Debug.Log("LoadMainMenu called!");
            Time.timeScale = 1f;
            Screen.orientation = ScreenOrientation.Portrait;
            SceneManager.LoadScene("MainMenu");
        }

        /// <summary>
        /// Revive button clicked - show rewarded ad
        /// </summary>
        public void OnReviveButtonClicked()
        {
            Debug.Log("[OffTheBalls] ===== REVIVE BUTTON CLICKED =====");

            // Try to find AdManager
            AdManager adManager = AdManager.Instance;
            if (adManager == null)
            {
                Debug.LogWarning("[OffTheBalls] AdManager.Instance is null, searching...");
                adManager = FindFirstObjectByType<AdManager>();
            }

            if (adManager != null)
            {
                bool isAdReady = adManager.IsRewardedAdReady();
                Debug.Log($"[OffTheBalls] Rewarded ad ready: {isAdReady}");
                
                if (!isAdReady)
                {
                    Debug.LogWarning("[OffTheBalls] ⚠️ Rewarded ad not ready, loading...");
                    adManager.LoadRewardedAd();
                    return;
                }

                Debug.Log("[OffTheBalls] Showing rewarded ad...");
                adManager.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        Debug.Log("[OffTheBalls] ✅ Revive ad watched - starting countdown");
                        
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
                        Debug.Log("[OffTheBalls] ❌ Revive ad failed or skipped");
                    }
                );
            }
            else
            {
                Debug.LogError("[OffTheBalls] ❌ AdManager not found!");
                // Fallback for testing
                Debug.LogWarning("[OffTheBalls] FALLBACK: Reviving without ad");
                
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
            // Hide game over panel
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            // Make sure player is visible and positioned
            if (playerController != null)
            {
                playerController.transform.localScale = Vector3.one;
                
                // Move player to safe position immediately
                Vector3 safePosition = savedPlayerPosition + Vector3.up * 5f;
                playerController.transform.position = safePosition;
                
                // Keep physics disabled and player frozen during countdown
                if (playerController.rb != null)
                {
                    playerController.rb.simulated = false;
                    playerController.rb.linearVelocity = Vector2.zero;
                }
                
                // Keep launching disabled during countdown
                playerController.canLaunch = false;
            }

            // Show countdown text
            if (countdownText != null)
                countdownText.gameObject.SetActive(true);

            // 3-second countdown - player is frozen during this time
            for (int i = 3; i > 0; i--)
            {
                if (countdownText != null)
                {
                    countdownText.text = i.ToString();
                    countdownText.fontSize = 150; // Big text
                }
                
                // Play countdown sound
                if (audioManager != null)
                {
                    audioManager.PlayUIClick();
                }
                
                yield return new WaitForSeconds(1f);
            }

            // GO!
            if (countdownText != null)
            {
                countdownText.text = "GO!";
            }
            
            if (audioManager != null)
            {
                audioManager.PlayPlayerLaunch();
            }

            yield return new WaitForSeconds(0.5f);

            // Hide countdown
            if (countdownText != null)
                countdownText.gameObject.SetActive(false);

            // NOW restore player state and allow movement
            RevivePlayer();
        }

        /// <summary>
        /// Restore player to saved position and re-enable gameplay
        /// </summary>
        private void RevivePlayer()
        {
            if (playerController == null) return;

            // Player is already at safe position from countdown
            // Now re-enable physics with upward boost
            if (playerController.rb != null)
            {
                playerController.rb.simulated = true;
                // Give upward boost instead of restoring old velocity
                playerController.rb.linearVelocity = Vector2.up * 10f; // Boost upward
            }

            // Grant 3 seconds of invincibility
            playerController.GrantInvincibility(3f);

            // Re-enable controls
            playerController.canLaunch = true;
            
            // Reset game over state
            isGameOver = false;
            Time.timeScale = 1f;

            Debug.Log($"[OffTheBalls] ✅ Player revived with invincibility. Unlimited revives available.");
        }
    }
}
