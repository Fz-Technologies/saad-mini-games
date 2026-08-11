using UnityEngine;
using UnityEditor;

public class CenterBackgroundSprite
{
    public static void Execute()
    {
        // Load the sprite asset
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Infinite background.png");
        
        if (sprite != null)
        {
            Debug.Log($"Current sprite pivot: {sprite.pivot}");
            Debug.Log($"Sprite rect: {sprite.rect}");
            Debug.Log($"Sprite texture size: {sprite.texture.width}x{sprite.texture.height}");
        }
        
        // Get the texture importer
        TextureImporter importer = AssetImporter.GetAtPath("Assets/Infinite background.png") as TextureImporter;
        
        if (importer != null)
        {
            Debug.Log($"Current sprite mode: {importer.spriteImportMode}");
            Debug.Log($"Current pivot: {importer.spritePivot}");
            
            // Set to center pivot
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            
            // Save and reimport
            AssetDatabase.ImportAsset("Assets/Infinite background.png", ImportAssetOptions.ForceUpdate);
            
            Debug.Log("Background sprite pivot updated to center (0.5, 0.5)");
        }
        else
        {
            Debug.LogError("TextureImporter not found");
        }
    }
}
