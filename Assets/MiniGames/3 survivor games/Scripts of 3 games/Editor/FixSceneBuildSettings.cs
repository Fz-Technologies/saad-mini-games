using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

public class FixSceneBuildSettings : EditorWindow
{
    [MenuItem("Tools/Fix Scene Build Settings")]
    public static void FixBuildSettings()
    {
        Debug.Log("=== Fixing Scene Build Settings ===");
        
        // Get current active scene path
        string currentScenePath = EditorSceneManager.GetActiveScene().path;
        Debug.Log($"Current active scene: {currentScenePath}");
        
        // Clear all scenes from build settings
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[0];
        Debug.Log("Cleared all scenes from build settings");
        
        // Add ONLY the current active scene
        EditorBuildSettingsScene[] newScenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(currentScenePath, true)
        };
        
        EditorBuildSettings.scenes = newScenes;
        Debug.Log($"Added scene to build settings: {currentScenePath}");
        
        // Verify
        var buildScenes = EditorBuildSettings.scenes;
        Debug.Log($"Total scenes in build settings: {buildScenes.Length}");
        for (int i = 0; i < buildScenes.Length; i++)
        {
            Debug.Log($"  [{i}] {buildScenes[i].path} (enabled: {buildScenes[i].enabled})");
        }
        
        // Save the scene
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Scene saved!");
        
        Debug.Log("=== Build settings fixed! ===");
    }
}
