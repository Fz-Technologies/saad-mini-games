using UnityEngine;
using UnityEngine.UI;

namespace BallPaintGame
{
    /// <summary>
    /// Handles the level complete panel UI - shows when level is complete
    /// and handles the next level button with interstitial ad
    /// </summary>
    public class LevelCompletePanel : MonoBehaviour
    {
        [Header("References")]
        public Button nextButton;
        public GameObject panelObject;
        
        private GameManager gameManager;
        
        private void Start()
        {
            // Hide panel initially
            if (panelObject != null)
                panelObject.SetActive(false);
            else
                gameObject.SetActive(false);
            
            // Setup next button
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextButtonClicked);
            }
            
            // Find game manager
            gameManager = FindObjectOfType<GameManager>();
        }
        
        /// <summary>
        /// Show the level complete panel
        /// </summary>
        public void Show()
        {
            if (panelObject != null)
                panelObject.SetActive(true);
            else
                gameObject.SetActive(true);
        }
        
        /// <summary>
        /// Hide the level complete panel
        /// </summary>
        public void Hide()
        {
            if (panelObject != null)
                panelObject.SetActive(false);
            else
                gameObject.SetActive(false);
        }
        
        /// <summary>
        /// Called when next button is clicked - shows interstitial ad then loads next level
        /// </summary>
        private void OnNextButtonClicked()
        {
            // Show interstitial ad
            AdManager adManager = AdManager.Instance;
            
            if (adManager != null)
            {
                // Show ad with callback
                adManager.ShowInterstitialWithCallback(() =>
                {
                    // Ad closed (or not shown if VIP) - load next level
                    LoadNextLevel();
                });
            }
            else
            {
                // No ad manager - just load next level
                Debug.LogWarning("AdManager not found - loading next level without ad");
                LoadNextLevel();
            }
        }
        
        /// <summary>
        /// Load the next level
        /// </summary>
        private void LoadNextLevel()
        {
            // Hide panel
            Hide();
            
            // Tell game manager to load next level
            if (gameManager != null)
            {
                int nextLevel = gameManager.currentLevelIndex + 1;
                gameManager.LoadLevel(nextLevel);
            }
        }
    }
}
