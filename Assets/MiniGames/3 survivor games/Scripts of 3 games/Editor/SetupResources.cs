using UnityEngine;
using UnityEditor;
using System.IO;

public class SetupResources
{
    [MenuItem("Tools/Setup Resources Folder")]
    public static void Execute()
    {
        // Create Resources folder if it doesn't exist
        string resourcesPath = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(resourcesPath))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }
        
        // Move zombie die sprite to Resources
        string sourcePath = "Assets/zombie die.png";
        string destPath = "Assets/Resources/zombie die.png";
        
        if (File.Exists(sourcePath))
        {
            string error = AssetDatabase.MoveAsset(sourcePath, destPath);
            if (string.IsNullOrEmpty(error))
            {
                Debug.Log("Successfully moved zombie die.png to Resources folder");
            }
            else
            {
                Debug.LogError($"Failed to move sprite: {error}");
            }
        }
        
        AssetDatabase.Refresh();
    }
}
