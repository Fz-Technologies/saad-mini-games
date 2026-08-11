using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class CreateGameOverUI
{
    [MenuItem("Tools/Create Game Over UI")]
    public static void Execute()
    {
        Debug.Log("=== Creating Game Over UI ===");
        
        // Find main canvas
        Canvas mainCanvas = Object.FindFirstObjectByType<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("No Canvas found in scene!");
            return;
        }
        
        // Check if GameOverPanel already exists
        Transform existing = mainCanvas.transform.Find("GameOverPanel");
        if (existing != null)
        {
            Debug.Log("GameOverPanel already exists, deleting old one");
            Object.DestroyImmediate(existing.gameObject);
        }
        
        // Create Game Over Panel
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(mainCanvas.transform, false);
        
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.85f);
        
        // Create "GAME OVER" text
        GameObject gameOverTextObj = new GameObject("GameOverText");
        gameOverTextObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform gameOverTextRect = gameOverTextObj.AddComponent<RectTransform>();
        gameOverTextRect.anchorMin = new Vector2(0.5f, 0.5f);
        gameOverTextRect.anchorMax = new Vector2(0.5f, 0.5f);
        gameOverTextRect.sizeDelta = new Vector2(800, 150);
        gameOverTextRect.anchoredPosition = new Vector2(0, 150);
        
        TextMeshProUGUI gameOverText = gameOverTextObj.AddComponent<TextMeshProUGUI>();
        gameOverText.text = "GAME OVER";
        gameOverText.fontSize = 80;
        gameOverText.fontStyle = FontStyles.Bold;
        gameOverText.alignment = TextAlignmentOptions.Center;
        gameOverText.color = Color.red;
        
        // Create Restart Button
        GameObject buttonObj = new GameObject("RestartButton");
        buttonObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(400, 100);
        buttonRect.anchoredPosition = new Vector2(0, -50);
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
        
        Button button = buttonObj.AddComponent<Button>();
        
        // Create button text
        GameObject buttonTextObj = new GameObject("Text");
        buttonTextObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform buttonTextRect = buttonTextObj.AddComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = "RESTART";
        buttonText.fontSize = 48;
        buttonText.fontStyle = FontStyles.Bold;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;
        
        // Add GameOverUI component to panel
        GameOverUI gameOverUI = panelObj.AddComponent<GameOverUI>();
        
        // Use reflection to set private fields
        var gameOverPanelField = typeof(GameOverUI).GetField("gameOverPanel", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var gameOverTextField = typeof(GameOverUI).GetField("gameOverText", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var restartButtonTextField = typeof(GameOverUI).GetField("restartButtonText", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var restartButtonField = typeof(GameOverUI).GetField("restartButton", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (gameOverPanelField != null) gameOverPanelField.SetValue(gameOverUI, panelObj);
        if (gameOverTextField != null) gameOverTextField.SetValue(gameOverUI, gameOverText);
        if (restartButtonTextField != null) restartButtonTextField.SetValue(gameOverUI, buttonText);
        if (restartButtonField != null) restartButtonField.SetValue(gameOverUI, button);
        
        // Hide panel initially
        panelObj.SetActive(false);
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Game Over UI Created ===");
        Debug.Log("Panel will be hidden at start and shown when player dies");
    }
}
