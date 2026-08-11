using UnityEngine;
using UnityEngine.SceneManagement;


namespace NumberConnectGame
{
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public int[] possibleTileValues = { 2, 4, 8 }; // Starting tile values
    
    [Header("References")]
    public GridManager gridManager;
    public UIManager uiManager;
    public InputManager inputManager;

    private int currentScore = 0;
    private int bestScore = 0;
    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        LoadBestScore();
    }

    private void Start()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        currentScore = 0;
        isGameOver = false;
        
        uiManager.UpdateScore(currentScore);
        uiManager.UpdateBestScore(bestScore);
        
        gridManager.ClearGrid();
        gridManager.FillGrid(); // NEW: Fill entire grid
        
        inputManager.EnableInput();
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();
    }

    public void AddScore(int points)
    {
        currentScore += points;
        uiManager.UpdateScore(currentScore);

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            uiManager.UpdateBestScore(bestScore);
            SaveBestScore();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        inputManager.DisableInput();
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();
        
        Debug.Log("Game Over! Final Score: " + currentScore);
        // You can add a game over UI panel here
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public int GetRandomTileValue()
    {
        // Get highest tile value on board to scale spawn difficulty
        int highestValue = gridManager.GetHighestTileValue();
        
        // Spawn appropriate values based on game progression - More exciting!
        float random = Random.value;
        
        // Early game (highest < 512): spawn 2-128
        if (highestValue < 512)
        {
            if (random < 0.25f) return 2;
            else if (random < 0.40f) return 4;
            else if (random < 0.55f) return 8;
            else if (random < 0.68f) return 16;
            else if (random < 0.80f) return 32;
            else if (random < 0.90f) return 64;
            else return 128;
        }
        // Mid game (highest < 2048): spawn 128-256
        else if (highestValue < 2048)
        {
            if (random < 0.50f) return 128;
            else return 256;
        }
        // Late game (highest < 8192): spawn 256-1024
        else if (highestValue < 8192)
        {
            if (random < 0.40f) return 256;
            else if (random < 0.70f) return 512;
            else return 1024;
        }
        // End game (highest >= 8192): spawn 1024-16384
        else
        {
            if (random < 0.35f) return 1024;
            else if (random < 0.60f) return 2048;
            else if (random < 0.78f) return 4096;
            else if (random < 0.90f) return 8192;
            else return 16384;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        // Load main menu scene if you have one
        Debug.Log("Return to Main Menu");
    }

    private void SaveBestScore()
    {
        PlayerPrefs.SetInt("NumberConnect_BestScore", bestScore);
        PlayerPrefs.Save();
    }

    private void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt("NumberConnect_BestScore", 0);
    }
}
}
