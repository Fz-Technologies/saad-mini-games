using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ForceSaveScene
{
    [MenuItem("Tools/Force Save Current Scene")]
    public static void Execute()
    {
        Debug.Log("=== Force Saving Scene ===");
        
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Debug.Log($"Scene: {scene.name}, Path: {scene.path}");
        
        // Mark scene as dirty to force save
        EditorSceneManager.MarkSceneDirty(scene);
        
        // Save the scene
        bool saved = EditorSceneManager.SaveScene(scene);
        
        if (saved)
        {
            Debug.Log("Scene saved successfully!");
        }
        else
        {
            Debug.LogError("Failed to save scene!");
        }
        
        // Also save assets
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("=== Save Complete ===");
    }
}
