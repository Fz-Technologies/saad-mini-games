using UnityEngine;
using UnityEngine.UI;


namespace NumberConnectGame
{
public class UIManager : MonoBehaviour
{
    [Header("Score UI")]
    public Text scoreText;
    public Text bestScoreText;
    public Text nextTileText; // No longer used in Candy Crush style
    public GameObject nextTileContainer; // Optional container to hide

    [Header("Buttons")]
    public Button undoButton; // Disabled for Candy Crush style
    public Button mainMenuButton;

    private int currentScore = 0;

    private void Start()
    {
        // Hide next tile display (not used in Candy Crush style)
        if (nextTileText != null)
            nextTileText.gameObject.SetActive(false);
        
        if (nextTileContainer != null)
            nextTileContainer.SetActive(false);
        
        // Enable undo button for Candy Crush style
        if (undoButton != null)
        {
            undoButton.onClick.AddListener(OnUndoClicked);
        }

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    public void UpdateScore(int score)
    {
        currentScore = score;
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void SetScore(int score)
    {
        currentScore = score;
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void UpdateBestScore(int bestScore)
    {
        if (bestScoreText != null)
            bestScoreText.text = bestScore.ToString();
    }

    public void UpdateNextTile(int value)
    {
        if (nextTileText != null)
            nextTileText.text = value.ToString();
    }

    private void OnUndoClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.ButtonPress();
        
        if (GameManager.Instance != null && GameManager.Instance.gridManager != null)
        {
            GameManager.Instance.gridManager.Undo();
        }
    }

    private void OnMainMenuClicked()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClick();
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.ButtonPress();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.MainMenu();
        }
    }

    private void Update()
    {
        // Update undo button state based on availability
        if (undoButton != null && GameManager.Instance != null && GameManager.Instance.gridManager != null)
        {
            undoButton.interactable = GameManager.Instance.gridManager.CanUndo();
        }
    }
}
}
