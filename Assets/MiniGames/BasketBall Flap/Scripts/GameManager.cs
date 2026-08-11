using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace BasketBallFlap
{
    public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game Settings")]
    [SerializeField] private int maxJumps = 6;
    
    [Header("UI References")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Text jumpsText;
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private CircularCountdownTimer countdownTimer;
    
    [Header("References")]
    [SerializeField] private GoalSpawner goalSpawner;
    [SerializeField] private BackgroundScroller backgroundScroller;
    [SerializeField] private GameObject ballObject; // Reference to the Ball player object
    
    private int currentScore = 0;
    private int bestScore = 0;
    private int currentJumps = 6;
    private bool isGameActive = false;
    private bool hasUsedRevive = false;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        LoadBestScore();
        currentJumps = maxJumps;
        UpdateUI();
        
        // Hide panels at start
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    public void StartGame()
    {
        isGameActive = true;
        currentScore = 0;
        currentJumps = maxJumps;
        hasUsedRevive = false;
        UpdateUI();
        
        if (goalSpawner != null)
        {
            goalSpawner.StartSpawning();
        }
    }
    
    public bool UseJump()
    {
        if (currentJumps > 0)
        {
            currentJumps--;
            UpdateUI();
            return true;
        }
        return false;
    }
    
    public void ScorePoint()
    {
        if (!isGameActive) return;
        
        currentScore++;
        currentJumps = maxJumps; // Restore jumps to 6
        
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            SaveBestScore();
        }
        
        UpdateUI();
    }
    
    public void GameOver()
    {
        isGameActive = false;
        
        // Disable the ball/player
        if (ballObject != null)
        {
            ballObject.SetActive(false);
        }
        
        if (goalSpawner != null)
        {
            goalSpawner.StopSpawning();
        }
        
        // Check if player can revive (hasn't used revive yet)
        if (!hasUsedRevive && revivePanel != null)
        {
            revivePanel.SetActive(true);
            
            // Start countdown timer
            if (countdownTimer != null)
            {
                countdownTimer.StartCountdown(() => {
                    // When countdown reaches 0, skip to game over
                    SkipRevive();
                });
            }
        }
        else
        {
            // Show game over panel directly if already used revive
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }
        
        Debug.Log("Game Over! Score: " + currentScore);
    }
    
    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString();
        }
        
        if (bestScoreText != null)
        {
            bestScoreText.text = bestScore.ToString();
        }
        
        if (jumpsText != null)
        {
            jumpsText.text = "Jumps: " + currentJumps;
        }
    }
    
    private void SaveBestScore()
    {
        PlayerPrefs.SetInt("BasketBallFlap_BestScore", bestScore);
        PlayerPrefs.Save();
    }
    
    private void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt("BasketBallFlap_BestScore", 0);
    }
    
    // Call this to reset best score (for testing)
    public void ResetBestScore()
    {
        bestScore = 0;
        PlayerPrefs.SetInt("BasketBallFlap_BestScore", 0);
        PlayerPrefs.Save();
        UpdateUI();
    }
    
    public void RestartGame()
    {
        // Hide panels
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        // Enable the ball/player
        if (ballObject != null)
        {
            ballObject.SetActive(true);
        }
        
        // Reset ball
        GameObject ball = GameObject.FindGameObjectWithTag("Player");
        if (ball != null)
        {
            BallController controller = ball.GetComponent<BallController>();
            if (controller != null)
            {
                controller.ResetBall();
            }
        }
        
        // Reset game state
        currentScore = 0;
        currentJumps = maxJumps;
        hasUsedRevive = false;
        UpdateUI();
    }
    
    public void RevivePlayer()
    {
        hasUsedRevive = true;
        
        // Hide revive panel
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }
        
        // Enable the ball/player
        if (ballObject != null)
        {
            ballObject.SetActive(true);
        }
        
        // Reset ball to safe position
        GameObject ball = GameObject.FindGameObjectWithTag("Player");
        if (ball != null)
        {
            BallController controller = ball.GetComponent<BallController>();
            if (controller != null)
            {
                // Revive the ball (this handles position, rotation, and physics reset)
                controller.ReviveBall();
            }
        }
        
        // Restore jumps to full
        currentJumps = maxJumps;
        
        // Keep current score intact
        UpdateUI();
        
        // Resume game
        isGameActive = true;
        
        // Resume spawning goals
        if (goalSpawner != null)
        {
            goalSpawner.StartSpawning();
        }
        
        Debug.Log("Player revived! Score maintained: " + currentScore);
    }
    
    public void SkipRevive()
    {
        // Mark revive as used so it doesn't show again
        hasUsedRevive = true;
        
        // Stop countdown timer if running
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }
        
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
    
    public bool IsGameActive()
    {
        return isGameActive;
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
        // Stop countdown timer immediately when button is clicked
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }
        
        StartCoroutine(PlayRewardedAdThenRevive());
    }
    
    private IEnumerator PlayRewardedAdThenRevive()
    {
        bool adFinished = false;
        bool rewarded = false;
        
        Debug.Log("[GameManager] RevivePlayerWithAd called");
        
        if (AdManager.Instance != null)
        {
            Debug.Log("[GameManager] AdManager found, attempting to show rewarded ad");
            
            // Try to show the ad regardless of ready state - let AdManager handle it
            System.Action onRewarded = () => {
                Debug.Log("[GameManager] onRewarded callback invoked");
                rewarded = true;
                adFinished = true;
            };
            
            System.Action onFailed = () => {
                Debug.Log("[GameManager] onFailed callback invoked");
                adFinished = true;
            };
            
            AdManager.Instance.ShowRewardedAd(onRewarded, onFailed);
            
            float timeout = 60f; // Longer timeout for rewarded ads
            float elapsed = 0f;
            
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            Debug.Log($"[GameManager] Ad finished. Rewarded: {rewarded}, Elapsed: {elapsed}s");
            
            if (rewarded)
            {
                Debug.Log("[GameManager] User watched ad - reviving player");
                RevivePlayer();
            }
            else
            {
                Debug.Log("[GameManager] User did not watch ad or ad failed - showing game over");
                // Ad failed or not watched, skip to game over
                SkipRevive();
            }
        }
        else
        {
            Debug.LogWarning("[GameManager] AdManager.Instance is NULL - skipping to game over");
            // No ad manager, skip to game over
            yield return new WaitForSecondsRealtime(0.3f);
            SkipRevive();
        }
    }
    }
}
