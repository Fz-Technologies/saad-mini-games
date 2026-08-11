using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class SetupGameOverPanel
{
    [MenuItem("Tools/Setup Game Over Panel")]
    public static void Execute()
    {
        Debug.Log("=== Setting up Game Over Panel ===");
        
        // Find the panel
        GameObject panel = GameObject.Find("Canvas/GameOverPanel");
        if (panel == null)
        {
            Debug.LogError("GameOverPanel not found!");
            return;
        }
        
        // Hide it initially
        panel.SetActive(false);
        Debug.Log("Panel hidden");
        
        // Find button
        GameObject button = GameObject.Find("Canvas/GameOverPanel/RestartButton");
        if (button != null)
        {
            Button btn = button.GetComponent<Button>();
            if (btn != null)
            {
                // Clear existing listeners
                btn.onClick.RemoveAllListeners();
                
                // Add restart listener
                btn.onClick.AddListener(() => {
                    Debug.Log("Restart clicked from button!");
                    GameManager.RestartGame();
                });
                
                Debug.Log("Button listener added");
            }
        }
        
        // Find GameOverUI component
        GameOverUI ui = panel.GetComponent<GameOverUI>();
        if (ui == null)
        {
            ui = panel.AddComponent<GameOverUI>();
            Debug.Log("Added GameOverUI component");
        }
        
        // Set references using reflection
        var panelField = typeof(GameOverUI).GetField("gameOverPanel", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (panelField != null)
        {
            panelField.SetValue(ui, panel);
            Debug.Log("Set gameOverPanel reference");
        }
        
        GameObject restartBtn = GameObject.Find("Canvas/GameOverPanel/RestartButton");
        if (restartBtn != null)
        {
            var buttonField = typeof(GameOverUI).GetField("restartButton", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (buttonField != null)
            {
                buttonField.SetValue(ui, restartBtn.GetComponent<Button>());
                Debug.Log("Set restartButton reference");
            }
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Game Over Panel Setup Complete ===");
    }
}
