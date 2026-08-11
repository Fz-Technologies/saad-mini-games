using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI gemCountText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    
    private int currentGems = 0;
    private int highScore = 0;
    private string highScoreKey;
    
    private void Awake()
    {
        // Singleton pattern - but DON'T persist across scenes for multi-game support
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        // Removed DontDestroyOnLoad to allow each scene to have its own ScoreManager
        
        // Use scene-specific key for high score to avoid conflicts between games
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        highScoreKey = $"HighScore_{sceneName}";
        
        // Load high score from PlayerPrefs
        highScore = PlayerPrefs.GetInt(highScoreKey, 0);
    }
    
    private void Start()
    {
        UpdateUI();
    }
    
    public void AddGems(int amount)
    {
        currentGems += amount;
        
        // Update high score if current gems exceed it
        if (currentGems > highScore)
        {
            highScore = currentGems;
            PlayerPrefs.SetInt(highScoreKey, highScore);
            PlayerPrefs.Save();
        }
        
        UpdateUI();
    }
    
    public void ResetScore()
    {
        currentGems = 0;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        if (gemCountText != null)
        {
            gemCountText.text = currentGems.ToString();
        }
        
        if (highScoreText != null)
        {
            highScoreText.text = highScore.ToString();
        }
    }
    
    public int GetCurrentGems()
    {
        return currentGems;
    }
    
    public int GetHighScore()
    {
        return highScore;
    }
}
