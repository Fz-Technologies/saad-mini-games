using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

namespace BullJump
{
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public int bluePlayerHearts = 3;
    public int redPlayerHearts = 3;
    
    public List<GameObject> blueHeartObjects;
    public List<GameObject> redHeartObjects;
    
    public GameObject winPanel;
    
    public GameObject gameOverPanel;
    
    public PlayerController bluePlayer;
    public PlayerController redPlayer;
    public AIController blueAI;
    
    public GameObject cowAnimal;
    public GameObject eagleAnimal;
    
    private bool isPlayingWithBot = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Force landscape orientation
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        
        // Force game to unpause immediately in Awake (before MenuManager's Start)
        Time.timeScale = 1f;
    }
    
    public void SetGameMode(bool playWithBot, int difficulty)
    {
        isPlayingWithBot = playWithBot;
        
        if (bluePlayer != null)
        {
            bluePlayer.isControlledByAI = playWithBot;
        }
        
        if (blueAI != null)
        {
            blueAI.enabled = playWithBot;
            if (playWithBot)
            {
                // Always use HARD difficulty (2) - Perfect AI
                blueAI.SetDifficulty(2);
            }
        }
    }
    
    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        
        bluePlayerHearts = 3;
        redPlayerHearts = 3;
        UpdateHearts();
        
        // Always start in AI vs Player mode with HARD difficulty
        SetGameMode(true, 2); // true = with AI, 2 = Hard
        
        // Ensure game is not paused
        Time.timeScale = 1f;
        
        // Hide menu if it exists and show game UI
        GameObject menuManager = GameObject.Find("MenuManager");
        if (menuManager != null)
        {
            MenuManager menu = menuManager.GetComponent<MenuManager>();
            if (menu != null)
            {
                if (menu.menuPanel != null) menu.menuPanel.SetActive(false);
                if (menu.gameUI != null) menu.gameUI.SetActive(true);
            }
        }
        
        // Force start after a frame to override MenuManager
        Invoke("ForceStartGame", 0.1f);
    }
    
    void ForceStartGame()
    {
        // Ensure everything is active and running
        Time.timeScale = 1f;
        
        // Make sure players are active
        if (bluePlayer != null) bluePlayer.gameObject.SetActive(true);
        if (redPlayer != null) redPlayer.gameObject.SetActive(true);
        
        // Reinitialize game mode to ensure AI is active with HARD difficulty
        SetGameMode(true, 2);
    }
    
    public void RemoveHeart(bool isBluePlayer)
    {
        if (isBluePlayer)
        {
            bluePlayerHearts--;
            if (bluePlayerHearts < 0) bluePlayerHearts = 0;
        }
        else
        {
            redPlayerHearts--;
            if (redPlayerHearts < 0) redPlayerHearts = 0;
        }
        
        UpdateHearts();
        CheckWinCondition();
    }
    
    void UpdateHearts()
    {
        for (int i = 0; i < blueHeartObjects.Count; i++)
        {
            if (blueHeartObjects[i] != null)
            {
                blueHeartObjects[i].SetActive(i < bluePlayerHearts);
            }
        }
        
        for (int i = 0; i < redHeartObjects.Count; i++)
        {
            if (redHeartObjects[i] != null)
            {
                redHeartObjects[i].SetActive(i < redPlayerHearts);
            }
        }
    }
    
    void CheckWinCondition()
    {
        if (bluePlayerHearts <= 0)
        {
            ShowWinner("Red Player Wins!", true); // true = show win panel (Red/Human wins)
        }
        else if (redPlayerHearts <= 0)
        {
            ShowWinner("Blue Player Wins!", false); // false = show game over panel (Blue/AI wins)
        }
    }
    
    void ShowWinner(string message, bool playerWon)
    {
        // Deactivate both players instantly
        if (bluePlayer != null && bluePlayer.gameObject != null)
        {
            bluePlayer.gameObject.SetActive(false);
        }
        if (redPlayer != null && redPlayer.gameObject != null)
        {
            redPlayer.gameObject.SetActive(false);
        }
        
        // Deactivate both animals instantly
        if (cowAnimal != null)
        {
            cowAnimal.SetActive(false);
        }
        if (eagleAnimal != null)
        {
            eagleAnimal.SetActive(false);
        }
        
        // Show appropriate panel
        if (playerWon && winPanel != null)
        {
            winPanel.SetActive(true);
        }
        else if (!playerWon && gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // Play win or lose sound
        if (AudioManager.Instance != null)
        {
            if (playerWon)
            {
                AudioManager.Instance.PlayWin();
            }
            else
            {
                AudioManager.Instance.PlayLose();
            }
        }
        
        Time.timeScale = 0f;
    }
    
    public AIController GetBlueAI()
    {
        return blueAI;
    }
    
    public void RestartGame()
    {
        // Reset time scale before loading scene
        Time.timeScale = 1f;
        
        // Stop all audio before scene reload
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBackgroundMusic();
            AudioManager.Instance.StopAnimalSound();
        }
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    // Called from Restart Button - plays ad then restarts
    public void RestartGameWithAd()
    {
        StartCoroutine(PlayAdThenRestart());
    }
    
    private IEnumerator PlayAdThenRestart()
    {
        bool adFinished = false;
        
        if (AdManager.Instance != null)
        {
            System.Action onAdClosed = () => {
                adFinished = true;
            };
            
            AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
            
            float timeout = 10f;
            float elapsed = 0f;
            
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(0.3f);
        }
        
        RestartGame();
    }
    
    public int GetPlayerHearts(bool isBluePlayer)
    {
        return isBluePlayer ? bluePlayerHearts : redPlayerHearts;
    }
}
}
