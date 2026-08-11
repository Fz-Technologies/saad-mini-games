using UnityEngine;
using UnityEngine.UI;

namespace ColorFill2
{
    /// <summary>
    /// Main game manager - handles game flow, level progression, and state
    /// </summary>
    public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game State")]
    public int currentLevel = 1;
    public string currentDifficulty = "MEDIUM";
    private int hintsRemaining = 3;
    
    [Header("UI References")]
    public Text levelText;
    public Text difficultyText;
    public Text hintCountText;
    public GameObject levelCompletePanel;
    
    [Header("Buttons")]
    public GameObject backButton;
    public GameObject restartButton;
    public GameObject hintButton;
    
    private LevelData currentLevelData;
    private bool isLevelComplete = false;
    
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
    }
    
    private void Start()
    {
        SetupCamera();
        
        // Load difficulty from PlayerPrefs (set by DifficultyPanelManager in main menu)
        string savedDifficulty = PlayerPrefs.GetString("GameDifficulty", "MEDIUM");
        if (!string.IsNullOrEmpty(savedDifficulty))
        {
            currentDifficulty = savedDifficulty.ToUpper();
            Debug.Log($"[ColorFill2 GameManager] Loaded difficulty: {currentDifficulty}");
        }
        
        LoadLevel();
        UpdateUI();
    }
    
    private void SetupCamera()
    {
        Camera.main.orthographicSize = 8.5f; // Adjusted for portrait mode
        Camera.main.backgroundColor = new Color(0.15f, 0.18f, 0.22f);
    }
    
    public void LoadLevel()
    {
        isLevelComplete = false;
        
        // Hide level complete panel if visible
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
        
        // Show the grid again if it was hidden
        if (GridManager.Instance != null)
        {
            GridManager.Instance.gameObject.SetActive(true);
        }
        
        // Generate level
        currentLevelData = LevelGenerator.Instance.GenerateLevel(currentLevel, currentDifficulty);
        
        // Create grid
        GridManager.Instance.GenerateGrid(currentLevelData);
        
        UpdateUI();
    }
    
    public void OnLevelComplete()
    {
        if (isLevelComplete) return;
        
        isLevelComplete = true;
        
        // Show stars briefly then show level complete panel
        ShowCompletionStars();
        
        // Show level complete panel after a short delay
        LeanTween.delayedCall(0.8f, () => {
            ShowLevelCompletePanel();
        });
    }
    
    private void ShowLevelCompletePanel()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
        
        // Hide the grid to prevent rendering on top of panel
        if (GridManager.Instance != null)
        {
            GridManager.Instance.gameObject.SetActive(false);
        }
    }
    
    public void HideLevelCompletePanel()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
        
        // Show the grid again
        if (GridManager.Instance != null)
        {
            GridManager.Instance.gameObject.SetActive(true);
        }
    }
    
    private void PlayVictoryEffects()
    {
        // Removed - no victory particles
    }
    
    private void ShowCompletionStars()
    {
        // Show stars on all tiles that are endpoints (start points or last painted tiles of each color)
        GridManager gridManager = GridManager.Instance;
        if (gridManager == null) return;
        
        // Get all color tiles and show stars on start and end points
        for (int colorID = 0; colorID < currentLevelData.startPoints.Count; colorID++)
        {
            var tiles = gridManager.GetColorTiles(colorID);
            
            // Find start point tile
            var startPoint = currentLevelData.startPoints[colorID];
            GridTile startTile = gridManager.GetTile(startPoint.x, startPoint.y);
            if (startTile != null)
            {
                startTile.ShowStar(true);
            }
            
            // Find end point tile (tile with only one connection)
            foreach (var tile in tiles)
            {
                if (IsEndpoint(tile))
                {
                    tile.ShowStar(true);
                }
            }
        }
    }
    
    private bool IsEndpoint(GridTile tile)
    {
        if (tile == null || !tile.isFilled) return false;
        
        // Count connections
        int connections = 0;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            GridTile neighbor = GridManager.Instance.GetTile(tile.gridX + dir.x, tile.gridY + dir.y);
            if (neighbor != null && neighbor.isFilled && neighbor.colorID == tile.colorID)
            {
                connections++;
            }
        }
        
        // Endpoint has only 1 connection (or is isolated start point)
        return connections <= 1;
    }
    
    private void ShowVictoryScreen()
    {
        // Removed - no victory panel or text
    }
    
    public void RestartLevel()
    {
        LoadLevel();
    }
    
    public void UseHint()
    {
        if (hintsRemaining <= 0) return;
        
        hintsRemaining--;
        UpdateUI();
        
        // Find a valid expansion and highlight it
        foreach (var startPoint in currentLevelData.startPoints)
        {
            if (GridManager.Instance.CanExpand(startPoint.colorID))
            {
                var tiles = GridManager.Instance.GetColorTiles(startPoint.colorID);
                
                foreach (var tile in tiles)
                {
                    tile.Highlight(true);
                    LeanTween.delayedCall(2f, () => {
                        if (tile != null)
                            tile.Highlight(false);
                    });
                }
                
                break;
            }
        }
    }
    
    public void ChangeDifficulty(string newDifficulty)
    {
        currentDifficulty = newDifficulty.ToUpper();
        currentLevel = 1;
        LoadLevel();
    }
    
    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = $"Level {currentLevel}";
        
        if (difficultyText != null)
            difficultyText.text = currentDifficulty;
        
        if (hintCountText != null)
            hintCountText.text = hintsRemaining.ToString();
    }
    
    public void BackToMenu()
    {
        // TODO: Load main menu scene
        Debug.Log("Back to menu");
    }
    }
}
