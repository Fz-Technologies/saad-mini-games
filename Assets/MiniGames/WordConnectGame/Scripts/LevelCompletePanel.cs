using UnityEngine;
using UnityEngine.UI;

namespace MiniGame_WordConnect
{
    public class LevelCompletePanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button nextButton;
        
        private GameManager gameManager;
        
        public void Initialize(GameManager gm)
        {
            gameManager = gm;
            
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextButtonClicked);
            }
            
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
        
        public void ShowPanel()
        {
            Debug.Log("[LevelCompletePanel] ShowPanel called, panel: " + (panel != null ? panel.name : "null"));
            
            if (panel != null)
            {
                // Check if we have animation component
                LevelCompletePanelAnimations animations = GetComponent<LevelCompletePanelAnimations>();
                if (animations != null)
                {
                    Debug.Log("[LevelCompletePanel] Animation component found, calling ShowPanelAnimated");
                    animations.ShowPanelAnimated();
                }
                else
                {
                    // Fallback: show without animation
                    Debug.Log("[LevelCompletePanel] No animation component, showing panel directly");
                    panel.SetActive(true);
                }
            }
            else
            {
                Debug.LogError("[LevelCompletePanel] Panel GameObject is null!");
            }
        }
        
        public void HidePanel()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
        
        private void OnNextButtonClicked()
        {
           
            
            // Show ad before loading next level
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
             HidePanel();
            if (gameManager != null)
            {
                gameManager.LoadNextLevel();
            }
        }
    }
}
