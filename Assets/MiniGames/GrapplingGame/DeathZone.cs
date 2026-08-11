namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using System.Collections;

    public class DeathZone : MonoBehaviour
    {
        public float deathYLevel = -4f;
        public GameObject gameOverPanel;
        public GameObject revivePanel;
        public CircularCountdownTimer circularCountdownTimer;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private UnityEngine.UI.Text countdownText; // For revive countdown (legacy)
        
        // Revive system
        private Vector3 savedPlayerPosition;
        private Vector2 savedPlayerVelocity;
        private Rigidbody2D rb;
        private GrapplingHook grapplingHook;
        private bool isGameOver = false;
        private bool isInvincible = false;
        private float invincibilityDuration = 0f;
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            grapplingHook = GetComponent<GrapplingHook>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
            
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
        }
        
        void Update()
        {
            // Handle invincibility flashing
            if (isInvincible)
            {
                invincibilityDuration -= Time.deltaTime;
                
                if (invincibilityDuration <= 0f)
                {
                    isInvincible = false;
                    if (spriteRenderer != null)
                    {
                        spriteRenderer.color = originalColor;
                    }
                }
                else
                {
                    // Flash white
                    if (spriteRenderer != null)
                    {
                        float flash = Mathf.PingPong(Time.time * 10f, 1f);
                        spriteRenderer.color = Color.Lerp(originalColor, Color.white, flash);
                    }
                }
            }
            
            // Check death only if not invincible and not already game over
            if (!isInvincible && !isGameOver && transform.position.y < deathYLevel)
            {
                Die();
            }
        }
        
        void Die()
        {
            if (isGameOver) return;
            
            // Save player state for potential revive
            savedPlayerPosition = transform.position;
            savedPlayerVelocity = rb != null ? rb.linearVelocity : Vector2.zero;
            
            // Stop player completely
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
            
            // Disable grappling
            if (grapplingHook != null)
            {
                grapplingHook.enabled = false;
            }
            
            isGameOver = true;
            
            // Play game over sound
            if (audioManager != null)
            {
                audioManager.PlayGameOver();
            }
            
            // Don't pause time - keep game running
            Time.timeScale = 1f;
            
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
                {
                    gameOverPanel.SetActive(true);
                }
            }
        }
        
        private IEnumerator ShowGameOverAfterDelay(float delay)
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
        
        public void RestartGame()
        {
            // Show ad before restarting
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
            
            // Reset time scale before loading scene
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        /// <summary>
        /// Revive button clicked - show rewarded ad
        /// </summary>
        public void OnReviveButtonClicked()
        {
            Debug.Log("[GrapplingGame] ===== REVIVE BUTTON CLICKED =====");

            // Try to find AdManager
            AdManager adManager = AdManager.Instance;
            if (adManager == null)
            {
                Debug.LogWarning("[GrapplingGame] AdManager.Instance is null, searching...");
                adManager = FindFirstObjectByType<AdManager>();
            }

            if (adManager != null)
            {
                bool isAdReady = adManager.IsRewardedAdReady();
                Debug.Log($"[GrapplingGame] Rewarded ad ready: {isAdReady}");
                
                if (!isAdReady)
                {
                    Debug.LogWarning("[GrapplingGame] ⚠️ Rewarded ad not ready, loading...");
                    adManager.LoadRewardedAd();
                    return;
                }

                Debug.Log("[GrapplingGame] Showing rewarded ad...");
                adManager.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        Debug.Log("[GrapplingGame] ✅ Revive ad watched - starting countdown");
                        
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
                        Debug.Log("[GrapplingGame] ❌ Revive ad failed or skipped");
                    }
                );
            }
            else
            {
                Debug.LogError("[GrapplingGame] ❌ AdManager not found!");
                // Fallback for testing
                Debug.LogWarning("[GrapplingGame] FALLBACK: Reviving without ad");
                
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
            // Hide game over panel
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            // Make sure player GameObject is active
            gameObject.SetActive(true);
            transform.localScale = Vector3.one;
            
            // Move player to safe position immediately
            Vector3 safePosition = savedPlayerPosition + Vector3.up * 8f;
            transform.position = safePosition;
            
            // Keep physics disabled and player frozen during countdown
            if (rb != null)
            {
                rb.simulated = false;
                rb.linearVelocity = Vector2.zero;
            }
            
            // Keep grappling disabled during countdown
            if (grapplingHook != null)
            {
                grapplingHook.enabled = false;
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
                
                yield return new WaitForSeconds(1f);
            }

            // GO!
            if (countdownText != null)
            {
                countdownText.text = "GO!";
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
            // Re-enable physics with upward boost
            if (rb != null)
            {
                rb.simulated = true;
                // Give upward boost instead of restoring old velocity
                rb.linearVelocity = Vector2.up * 12f; // Strong boost upward
            }

            // Re-enable grappling
            if (grapplingHook != null)
            {
                grapplingHook.enabled = true;
            }

            // Grant 3 seconds of invincibility
            GrantInvincibility(3f);

            // Reset game over state
            isGameOver = false;

            Debug.Log($"[GrapplingGame] ✅ Player revived with invincibility. Unlimited revives available.");
        }

        /// <summary>
        /// Grant temporary invincibility to player
        /// </summary>
        private void GrantInvincibility(float duration)
        {
            isInvincible = true;
            invincibilityDuration = duration;
            Debug.Log($"[GrapplingGame] Player is invincible for {duration} seconds");
        }
        
        void OnDestroy()
        {
            // Ensure time scale is reset when object is destroyed
            Time.timeScale = 1f;
        }
    }
}
