using UnityEngine;
using UnityEngine.SceneManagement;


namespace NumberMergeGame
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
        gridManager.SpawnNextTile();
        
        inputManager.EnableInput();
        
        // Play button click sound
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
        
        // Play game over sound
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
        // Get the highest tile value currently on the board
        int highestTileOnBoard = gridManager.GetHighestTileValue();
        
        // More aggressive spawn values for faster, more fun gameplay!
        int[] spawnValues;
        
        if (highestTileOnBoard < 16)
        {
            // Very early game: 2, 4, 8
            spawnValues = new int[] { 2, 4, 8 };
        }
        else if (highestTileOnBoard < 32)
        {
            // Early game: 4, 8, 16
            spawnValues = new int[] { 4, 8, 16 };
        }
        else if (highestTileOnBoard < 64)
        {
            // Mid-early: 8, 16, 32
            spawnValues = new int[] { 8, 16, 32 };
        }
        else if (highestTileOnBoard < 128)
        {
            // Mid game: 16, 32, 64
            spawnValues = new int[] { 16, 32, 64 };
        }
        else if (highestTileOnBoard < 256)
        {
            // Mid-late: 32, 64, 128
            spawnValues = new int[] { 32, 64, 128 };
        }
        else if (highestTileOnBoard < 512)
        {
            // Late game: 64, 128, 256
            spawnValues = new int[] { 64, 128, 256 };
        }
        else if (highestTileOnBoard < 1024)
        {
            // Very late: 128, 256, 512
            spawnValues = new int[] { 128, 256, 512 };
        }
        else if (highestTileOnBoard < 2048)
        {
            // Almost there: 256, 512, 1024
            spawnValues = new int[] { 256, 512, 1024 };
        }
        else
        {
            // End game (2048 reached): 512, 1024, 2048
            spawnValues = new int[] { 512, 1024, 2048 };
        }
        
        // More balanced spawn chances: 60% low, 30% mid, 10% high
        float random = Random.value;
        if (random < 0.6f)
            return spawnValues[0];
        else if (random < 0.9f)
            return spawnValues.Length > 1 ? spawnValues[1] : spawnValues[0];
        else
            return spawnValues.Length > 2 ? spawnValues[2] : spawnValues[0];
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
        PlayerPrefs.SetInt("NumberMerge_BestScore", bestScore);
        PlayerPrefs.Save();
    }

    private void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt("NumberMerge_BestScore", 0);
    }
}
}
