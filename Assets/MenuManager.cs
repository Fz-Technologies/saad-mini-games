using UnityEngine;
using UnityEngine.UI;
using BullJump;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject gameUI;
    public Slider difficultySlider;
    public Text difficultyText;
    public Button playWithFriendButton;
    public Button playWithBotButton;
    public Button playButton;
    
    private bool isPlayingWithBot = false;
    private int difficulty = 1; // 0=Easy, 1=Normal, 2=Hard
    
    void Start()
    {
        // Show menu, hide game UI
        if (menuPanel != null) menuPanel.SetActive(true);
        if (gameUI != null) gameUI.SetActive(false);
        
        // Pause the game
        Time.timeScale = 0f;
        
        // Setup slider
        if (difficultySlider != null)
        {
            difficultySlider.minValue = 0;
            difficultySlider.maxValue = 2;
            difficultySlider.value = 1;
            difficultySlider.wholeNumbers = true;
            difficultySlider.gameObject.SetActive(false);
            difficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
        }
        
        if (playButton != null)
        {
            playButton.gameObject.SetActive(false);
        }
        
        UpdateDifficultyText();
    }
    
    public void OnPlayWithFriend()
    {
        // Play button click sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        
        isPlayingWithBot = false;
        
        // Hide difficulty slider
        if (difficultySlider != null)
            difficultySlider.gameObject.SetActive(false);
        if (difficultyText != null)
            difficultyText.gameObject.SetActive(false);
        
        // Show play button
        if (playButton != null)
            playButton.gameObject.SetActive(true);
    }
    
    public void OnPlayWithBot()
    {
        // Play button click sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        
        isPlayingWithBot = true;
        
        // Show difficulty slider
        if (difficultySlider != null)
            difficultySlider.gameObject.SetActive(true);
        if (difficultyText != null)
            difficultyText.gameObject.SetActive(true);
        
        // Show play button
        if (playButton != null)
            playButton.gameObject.SetActive(true);
    }
    
    void OnDifficultyChanged(float value)
    {
        difficulty = (int)value;
        UpdateDifficultyText();
    }
    
    void UpdateDifficultyText()
    {
        if (difficultyText == null) return;
        
        string[] difficultyNames = { "Easy", "Normal", "Hard" };
        difficultyText.text = "Difficulty: " + difficultyNames[difficulty];
    }
    
    public void OnPlayButtonPressed()
    {
        // Play button click sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        
        // Hide menu, show game UI
        if (menuPanel != null) menuPanel.SetActive(false);
        if (gameUI != null) gameUI.SetActive(true);
        
        // Setup game mode
        BullJump.GameManager.Instance.SetGameMode(isPlayingWithBot, difficulty);
        
        // Start the game
        Time.timeScale = 1f;
    }
}
