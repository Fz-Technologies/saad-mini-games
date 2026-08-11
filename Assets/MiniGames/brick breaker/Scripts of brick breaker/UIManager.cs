namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using UnityEngine.UI;

    public class UIManager : MonoBehaviour
    {
        [Header("UI References")]
        public Text livesText;
        public Text timerText;
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
    
    void Update()
    {
        UpdateUI();
    }
    
        void UpdateUI()
        {
            if (gameManager != null)
            {
                // Update lives
                if (livesText != null)
                {
                    livesText.text = $"{gameManager.lives}";
                }
                
                // Update timer
                if (timerText != null)
                {
                    int minutes = Mathf.FloorToInt(gameManager.gameTime / 60f);
                    int seconds = Mathf.FloorToInt(gameManager.gameTime % 60f);
                    timerText.text = $"{minutes}:{seconds:00}";
                }
            }
        }
    }
}
