using UnityEngine;
using UnityEditor;

public class FixBackgroundCenter
{
    public static void Execute()
    {
        // Find the background sprite
        string spritePath = "Assets/Infinite background.png";
        
        // Load the texture
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        
        if (importer != null)
        {
            // Get current settings
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            
            // Set sprite pivot to center
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            
            // Apply and reimport
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            
            Debug.Log("Background sprite pivot set to center (0.5, 0.5)");
        }
        else
        {
            Debug.LogError("Could not find texture importer for: " + spritePath);
        }
        
        // Also reset the background GameObject position to ensure it's at origin
        GameObject background = GameObject.Find("Background");
        if (background != null)
        {
            background.transform.position = new Vector3(0, 0, 1);
            Debug.Log("Background position reset to (0, 0, 1)");
        }
        
        Debug.Log("Background centering complete");
    }
}
