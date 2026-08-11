using UnityEngine;
using UnityEngine.UI;

namespace FindItGame
{
    public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject menuPanel;
    public GameObject difficultyPanel;
    public Slider difficultySlider;
    public Text difficultyText;
    
    [Header("Game References")]
    public GameManager gameManager;
    public PlayerController player2Controller;
    public AIPlayer aiPlayer;
    
    private bool playingWithBot = false;
    
    void Start()
    {
        // Find UI elements if not assigned
        if (menuPanel == null)
            menuPanel = GameObject.Find("MenuPanel_Main");
        if (difficultyPanel == null)
            difficultyPanel = GameObject.Find("DifficultyPanel_Main");
        
        // Show menu, hide difficulty panel and game over panel
        if (menuPanel != null)
            menuPanel.SetActive(true);
        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);
        
        // Disable game manager at start
        if (gameManager != null)
            gameManager.enabled = false;
        
        // Setup slider if exists
        if (difficultySlider != null)
        {
            difficultySlider.minValue = 0;
            difficultySlider.maxValue = 2;
            difficultySlider.wholeNumbers = true;
            difficultySlider.value = 1;
            difficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
            UpdateDifficultyText(1);
        }
    }
    
    public void OnPlayWithFriend()
    {
        playingWithBot = false;
        
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);
        
        StartGame();
    }
    
    public void OnPlayWithBot()
    {
        playingWithBot = true;
        
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (difficultyPanel != null)
            difficultyPanel.SetActive(true);
    }
    
    void OnDifficultyChanged(float value)
    {
        UpdateDifficultyText((int)value);
    }
    
    void UpdateDifficultyText(int value)
    {
        if (difficultyText == null) return;
        
        switch (value)
        {
            case 0:
                difficultyText.text = "Easy";
                break;
            case 1:
                difficultyText.text = "Normal";
                break;
            case 2:
                difficultyText.text = "Hard";
                break;
        }
    }
    
    public void OnStartGame()
    {
        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);
        
        StartGame();
    }
    
    void StartGame()
    {
        if (playingWithBot)
        {
            if (player2Controller != null)
                player2Controller.enabled = false;
            if (aiPlayer != null)
            {
                aiPlayer.enabled = true;
                aiPlayer.isActive = true;
                
                int diffValue = difficultySlider != null ? (int)difficultySlider.value : 1;
                switch (diffValue)
                {
                    case 0:
                        aiPlayer.SetDifficulty(AIPlayer.Difficulty.Easy);
                        break;
                    case 1:
                        aiPlayer.SetDifficulty(AIPlayer.Difficulty.Normal);
                        break;
                    case 2:
                        aiPlayer.SetDifficulty(AIPlayer.Difficulty.Hard);
                        break;
                }
            }
        }
        else
        {
            if (player2Controller != null)
                player2Controller.enabled = true;
            if (aiPlayer != null)
            {
                aiPlayer.enabled = false;
                aiPlayer.isActive = false;
            }
        }
        
        if (gameManager != null)
        {
            gameManager.enabled = true;
            gameManager.playingWithAI = playingWithBot;
        }
    }
    }
}
