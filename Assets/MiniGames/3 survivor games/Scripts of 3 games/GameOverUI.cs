using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI restartButtonText;
    [SerializeField] private Button restartButton;
    
    private void Start()
    {
        // Hide this game over panel at start
        gameObject.SetActive(false);
        
        // Setup restart button
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
    }
    
    public void ShowGameOver()
    {
        gameObject.SetActive(true);
        Debug.Log("Game Over panel shown");
        
        GameManager.GameOver();
    }
    
    private void OnRestartClicked()
    {
        Debug.Log("Restart button clicked!");
        GameManager.RestartGame();
    }
}
