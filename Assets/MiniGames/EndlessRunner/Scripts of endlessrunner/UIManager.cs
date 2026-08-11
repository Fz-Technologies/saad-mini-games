namespace MiniGame_FlappyDragon
{
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;

    /// <summary>
    /// Manages all UI elements and updates for Flappy Dragon mini-game
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI timerText;
    
    // Fallback to old UI Text if TextMeshPro not assigned
    private Text scoreTextLegacy;
    private Text coinsTextLegacy;
    private Text timerTextLegacy;

    [Header("Main Menu UI")]
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private Button startButton;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        // No singleton pattern
    }

    private void Start()
    {
        // Find references if not assigned
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        
        // Auto-find UI text elements if not assigned
        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                scoreText = scoreObj.GetComponent<TextMeshProUGUI>();
                if (scoreText == null) scoreTextLegacy = scoreObj.GetComponent<Text>();
            }
        }
        
        if (coinsText == null)
        {
            GameObject coinsObj = GameObject.Find("CoinsText");
            if (coinsObj != null)
            {
                coinsText = coinsObj.GetComponent<TextMeshProUGUI>();
                if (coinsText == null) coinsTextLegacy = coinsObj.GetComponent<Text>();
            }
        }
        
        if (timerText == null)
        {
            GameObject timerObj = GameObject.Find("TimerText");
            if (timerObj != null)
            {
                timerText = timerObj.GetComponent<TextMeshProUGUI>();
                if (timerText == null) timerTextLegacy = timerObj.GetComponent<Text>();
            }
        }

        SetupButtons();
        ShowMainMenu();
    }

    private void SetupButtons()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        }
    }

    public void ShowMainMenu()
    {
        if (mainMenuUI != null) mainMenuUI.SetActive(true);
        if (gameplayUI != null) gameplayUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        if (mainMenuUI != null) mainMenuUI.SetActive(false);
        if (gameplayUI != null) gameplayUI.SetActive(true);
        if (gameOverUI != null) gameOverUI.SetActive(false);

        UpdateScore(0);
    }

    public void ShowGameOverUI()
    {
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);

            // Try to find the text components if not assigned (using correct nested paths)
            if (finalScoreText == null)
            {
                Transform finalScoreTransform = gameOverUI.transform.Find("final highscore/FinalScoreText");
                if (finalScoreTransform != null)
                {
                    finalScoreText = finalScoreTransform.GetComponent<TextMeshProUGUI>();
                    if (finalScoreText == null)
                    {
                        // Try legacy Text component
                        Text legacyText = finalScoreTransform.GetComponent<Text>();
                        if (legacyText != null && gameManager != null)
                        {
                            legacyText.text = Mathf.FloorToInt(gameManager.Score).ToString();
                        }
                    }
                }
            }
            
            if (highScoreText == null)
            {
                Transform highScoreTransform = gameOverUI.transform.Find("highscore/HighScoreText");
                if (highScoreTransform != null)
                {
                    highScoreText = highScoreTransform.GetComponent<TextMeshProUGUI>();
                    if (highScoreText == null)
                    {
                        // Try legacy Text component
                        Text legacyText = highScoreTransform.GetComponent<Text>();
                        if (legacyText != null && gameManager != null)
                        {
                            legacyText.text = Mathf.FloorToInt(gameManager.HighScore).ToString();
                        }
                    }
                }
            }

            // Update the text with current scores
            if (finalScoreText != null && gameManager != null)
            {
                finalScoreText.text = Mathf.FloorToInt(gameManager.Score).ToString();
            }
            else if (gameManager != null)
            {
                // Fallback: try to find and update legacy Text component directly
                Transform finalScoreTransform = gameOverUI.transform.Find("final highscore/FinalScoreText");
                if (finalScoreTransform != null)
                {
                    Text legacyText = finalScoreTransform.GetComponent<Text>();
                    if (legacyText != null)
                    {
                        legacyText.text = Mathf.FloorToInt(gameManager.Score).ToString();
                    }
                }
            }

            if (highScoreText != null && gameManager != null)
            {
                highScoreText.text = Mathf.FloorToInt(gameManager.HighScore).ToString();
            }
            else if (gameManager != null)
            {
                // Fallback: try to find and update legacy Text component directly
                Transform highScoreTransform = gameOverUI.transform.Find("highscore/HighScoreText");
                if (highScoreTransform != null)
                {
                    Text legacyText = highScoreTransform.GetComponent<Text>();
                    if (legacyText != null)
                    {
                        legacyText.text = Mathf.FloorToInt(gameManager.HighScore).ToString();
                    }
                }
            }
            
            // Update existing coins display (using correct nested path)
            Transform coinsDisplayTransform = gameOverUI.transform.Find("Coins/CoinsDisplay");
            if (coinsDisplayTransform != null && gameManager != null)
            {
                // Update existing coins display
                TextMeshProUGUI tmpText = coinsDisplayTransform.GetComponent<TextMeshProUGUI>();
                if (tmpText != null)
                {
                    tmpText.text = gameManager.Coins.ToString();
                }
                else
                {
                    Text legacyText = coinsDisplayTransform.GetComponent<Text>();
                    if (legacyText != null)
                    {
                        legacyText.text = gameManager.Coins.ToString();
                    }
                }
            }
            else if (coinsDisplayTransform == null)
            {
                Debug.LogWarning("CoinsDisplay not found at Coins/CoinsDisplay in GameOverUI!");
            }
            
            // Add Main Menu button if it doesn't exist
            Transform mainMenuButtonTransform = gameOverUI.transform.Find("MainMenuButton");
            if (mainMenuButtonTransform == null)
            {
                CreateMainMenuButton();
            }
        }
    }
    
    private void CreateMainMenuButton()
    {
        if (gameOverUI == null) return;
        
        // Find the RestartButton to position below it
        Transform restartButton = gameOverUI.transform.Find("RestartButton");
        if (restartButton == null)
        {
            Debug.LogWarning("RestartButton not found, cannot position Main Menu button");
            return;
        }
        
        // Create MainMenuButton
        GameObject mainMenuButton = new GameObject("MainMenuButton");
        mainMenuButton.transform.SetParent(gameOverUI.transform, false);
        
        // Add RectTransform
        RectTransform rectTransform = mainMenuButton.AddComponent<RectTransform>();
        RectTransform restartRect = restartButton.GetComponent<RectTransform>();
        
        // Copy size from restart button
        rectTransform.sizeDelta = restartRect.sizeDelta;
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        
        // Position below restart button
        rectTransform.anchoredPosition = restartRect.anchoredPosition + new Vector2(0, -120);
        
        // Add Image component
        Image image = mainMenuButton.AddComponent<Image>();
        image.color = new Color(0.9f, 0.5f, 0.2f, 1f); // Orange color
        
        // Add Button component
        Button button = mainMenuButton.AddComponent<Button>();
        button.targetGraphic = image;
        
        // Add onClick listener
        button.onClick.AddListener(() => {
            if (gameManager != null)
            {
                gameManager.LoadMainMenu();
            }
        });
        
        // Create Text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(mainMenuButton.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        Text text = textObj.AddComponent<Text>();
        text.text = "Main Menu";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        
        Debug.Log("Main Menu button created successfully!");
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        else if (scoreTextLegacy != null)
        {
            scoreTextLegacy.text = score.ToString();
        }

        if (coinsText != null && gameManager != null)
        {
            coinsText.text = gameManager.Coins.ToString();
        }
        else if (coinsTextLegacy != null && gameManager != null)
        {
            coinsTextLegacy.text = gameManager.Coins.ToString();
        }
    }

    public void UpdateTimer(float time)
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
        else if (timerTextLegacy != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerTextLegacy.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void OnStartButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.StartGame();
        }
    }

    private void OnRestartButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
    }
}
