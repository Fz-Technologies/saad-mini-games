namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using UnityEngine.UI;

    public class WaveCompletePanel : MonoBehaviour
    {
        public Button nextButton;
        
        private GameManager gameManager;
        
        void Start()
        {
            // Find GameManager
            gameManager = FindAnyObjectByType<GameManager>();
            
            // Setup next button
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextButtonClicked);
            }
        }
        
        void OnNextButtonClicked()
        {
            Debug.Log("Next button clicked!");
            gameObject.SetActive(false);
            
            // Show ad before starting next wave
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
            
            // Tell GameManager to start next wave
            if (gameManager != null)
            {
                gameManager.StartNextWaveFromPanel();
            }
        }
    }
}

