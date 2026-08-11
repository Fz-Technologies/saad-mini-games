using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class AddSceneToBuild
{
    [MenuItem("Tools/Add Current Scene To Build")]
    public static void Execute()
    {
        Debug.Log("=== Adding Scene to Build Settings ===");
        
        // Get current scene
        string currentScenePath = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
        Debug.Log($"Current scene: {currentScenePath}");
        
        if (string.IsNullOrEmpty(currentScenePath))
        {
            Debug.LogError("Current scene has no path! Save the scene first.");
            return;
        }
        
        // Get existing scenes in build
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
        
        // Check if scene already exists
        bool exists = scenes.Any(s => s.path == currentScenePath);
        if (exists)
        {
            Debug.Log("Scene already in build settings");
            return;
        }
        
        // Add scene
        scenes.Add(new EditorBuildSettingsScene(currentScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        
        Debug.Log($"Added scene to build settings: {currentScenePath}");
        Debug.Log("=== Scene Added Successfully ===");
    }
}
