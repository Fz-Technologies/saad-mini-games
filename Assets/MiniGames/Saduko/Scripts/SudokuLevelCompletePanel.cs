using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Handles the level complete panel display and next button
    /// </summary>
    public class SudokuLevelCompletePanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button nextButton;
        [SerializeField] private GameObject panelRoot;

        private void Start()
        {
            if (panelRoot == null)
                panelRoot = gameObject;

            // Start hidden
            panelRoot.SetActive(false);

            // Setup next button
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextButtonClicked);
            }
        }

        /// <summary>
        /// Show the level complete panel
        /// </summary>
        public void ShowPanel()
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);
        }

        /// <summary>
        /// Hide the level complete panel
        /// </summary>
        public void HidePanel()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        /// <summary>
        /// Called when Next button is clicked
        /// </summary>
        private void OnNextButtonClicked()
        {
            // Play button click sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayButtonClick();

            // TODO: Show interstitial ad here
            ShowInterstitialAd();

            // After ad (or immediately if no ad), start new game
            StartNewGame();
        }

        /// <summary>
        /// Show interstitial ad
        /// </summary>
        private void ShowInterstitialAd()
        {
            // TODO: Integrate with ad system
            // For now, just a placeholder
            Debug.Log("[SudokuLevelComplete] Showing interstitial ad...");
        }

        /// <summary>
        /// Start a new game after completing level
        /// </summary>
        private void StartNewGame()
        {
            HidePanel();

            // Tell game manager to start new game with same difficulty
            if (SudokuGameManager.Instance != null)
            {
                SudokuGameManager.Instance.StartNewGame(SudokuGameManager.Instance.GetCurrentDifficulty());
            }
        }

        private void OnDestroy()
        {
            if (nextButton != null)
            {
                nextButton.onClick.RemoveListener(OnNextButtonClicked);
            }
        }
    }
}
