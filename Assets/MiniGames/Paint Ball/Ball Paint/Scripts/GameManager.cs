using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace BallPaintGame
{
    /// <summary>
    /// Main game manager for Ball Paint - handles level progression and UI
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public GridManager gridManager;
        public HintSystem hintSystem;
        public BallController ballController;
        
        [Header("UI References")]
        public Text levelText;
        public Text difficultyText;
        public Button hintButton;
        public Text hintCountText;
        public Button backButton;
        public GameObject winPanel;
        public Button nextLevelButton;
        public Button restartButton;
        public LevelCompletePanel levelCompletePanel;
        
        [Header("Level Settings")]
        public int currentLevelIndex = 0;
        
        private void Start()
        {
            // Setup UI
            SetupUI();
            
            // Load first level (procedurally generated)
            LoadLevel(1); // Start at level 1
        }
        
        /// <summary>
        /// Setup UI button listeners
        /// </summary>
        private void SetupUI()
        {
            if (hintButton != null)
                hintButton.onClick.AddListener(OnHintButtonClicked);
            
            if (backButton != null)
                backButton.onClick.AddListener(OnBackButtonClicked);
            
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
            
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartButtonClicked);
            
            // Hide win panel (not used for now - auto-loads next level)
            if (winPanel != null)
                winPanel.SetActive(false);
        }
        
        /// <summary>
        /// Load level by level number (procedurally generated)
        /// </summary>
        public void LoadLevel(int levelNumber)
        {
            if (levelNumber <= 0)
            {
                return;
            }
            
            currentLevelIndex = levelNumber;
            
            // Generate procedural level
            LevelData level = LevelGenerator.GenerateProceduralLevel(levelNumber);
            
            // Validate level
            if (!level.IsValid())
            {
                return;
            }
            
            // Initialize grid
            if (gridManager != null)
                gridManager.Initialize(level, this);
            
            // Reset hint system
            if (hintSystem != null)
                hintSystem.ResetHints();
            
            // Update UI
            UpdateLevelUI(level);
            UpdateHintUI();
            
            // Keep win panel hidden (auto-progression)
            if (winPanel != null)
                winPanel.SetActive(false);
            
            // Also hide level complete panel
            if (levelCompletePanel != null)
                levelCompletePanel.Hide();
        }
        
        /// <summary>
        /// Update level UI display
        /// </summary>
        private void UpdateLevelUI(LevelData level)
        {
            if (levelText != null)
                levelText.text = $"Level {level.levelNumber}";
            
            if (difficultyText != null)
                difficultyText.text = level.difficulty;
        }
        
        /// <summary>
        /// Update hint button UI
        /// </summary>
        private void UpdateHintUI()
        {
            if (hintSystem != null && hintCountText != null)
            {
                int remaining = hintSystem.GetRemainingHints();
                hintCountText.text = remaining.ToString();
                
                // Disable button if no hints left
                if (hintButton != null)
                    hintButton.interactable = (remaining > 0);
            }
        }
        
        /// <summary>
        /// Called when level is complete
        /// </summary>
        public void OnLevelComplete()
        {
            // Show level complete panel
            if (levelCompletePanel != null)
            {
                levelCompletePanel.Show();
            }
            else
            {
                // Fallback: Auto-load next level if panel not assigned
                StartCoroutine(LoadNextLevelAfterDelay(1f));
            }
        }
        
        /// <summary>
        /// Load next level after delay
        /// </summary>
        private System.Collections.IEnumerator LoadNextLevelAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            
            int nextLevel = currentLevelIndex + 1;
            
            // Load next procedural level (unlimited levels!)
            LoadLevel(nextLevel);
        }
        
        /// <summary>
        /// Hint button clicked - Show rewarded ad then move to unpainted tile
        /// </summary>
        private void OnHintButtonClicked()
        {
            // Show rewarded ad
            AdManager adManager = FindObjectOfType<AdManager>();
            if (adManager != null)
            {
                adManager.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        // Ad watched successfully - give hint
                        if (hintSystem != null)
                        {
                            hintSystem.ShowHint();
                            UpdateHintUI();
                        }
                    },
                    onFailed: () =>
                    {
                        // User cancelled ad
                    }
                );
            }
            else
            {
                // No ad manager - give hint for free (testing)
                if (hintSystem != null)
                {
                    hintSystem.ShowHint();
                    UpdateHintUI();
                }
            }
        }
        
        /// <summary>
        /// Restart button clicked - Show rewarded ad then reset level
        /// </summary>
        private void OnRestartButtonClicked()
        {
            // Show rewarded ad
            AdManager adManager = FindObjectOfType<AdManager>();
            if (adManager != null)
            {
                adManager.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        // Ad watched successfully - restart level
                        ResetCurrentLevel();
                    },
                    onFailed: () =>
                    {
                        // User cancelled ad
                    }
                );
            }
            else
            {
                // No ad manager - restart for free (testing)
                ResetCurrentLevel();
            }
        }
        
        /// <summary>
        /// Reset the current level (unpaint all tiles, move ball back to start)
        /// </summary>
        private void ResetCurrentLevel()
        {
            if (gridManager != null)
            {
                gridManager.ResetLevel();
            }
            
            if (hintSystem != null)
            {
                hintSystem.ResetHints();
                UpdateHintUI();
            }
            
            if (winPanel != null)
                winPanel.SetActive(false);
            
            if (levelCompletePanel != null)
                levelCompletePanel.Hide();
        }
        
        /// <summary>
        /// Back button clicked
        /// </summary>
        private void OnBackButtonClicked()
        {
            // Stop background music
            if (BallPaintAudioManager.Instance != null)
            {
                BallPaintAudioManager.Instance.StopBackgroundMusic();
            }
            
            // Go back to main menu
            SceneManager.LoadScene("MainMenu");
        }
        
        /// <summary>
        /// Next level button clicked
        /// </summary>
        private void OnNextLevelButtonClicked()
        {
            int nextLevel = currentLevelIndex + 1;
            LoadLevel(nextLevel);
        }
    }
}
