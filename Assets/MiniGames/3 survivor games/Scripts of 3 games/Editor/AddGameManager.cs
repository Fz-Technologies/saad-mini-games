using UnityEngine;
using UnityEditor;

public class AddGameManager
{
    [MenuItem("Tools/Add Game Manager")]
    public static void Execute()
    {
        Debug.Log("=== Adding Game Manager ===");
        
        // Check if GameManager already exists
        GameManager existing = Object.FindFirstObjectByType<GameManager>();
        if (existing != null)
        {
            Debug.Log("GameManager already exists in scene");
            return;
        }
        
        // Create GameManager GameObject
        GameObject gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();
        
        Debug.Log("GameManager added to scene");
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );
    }
}
