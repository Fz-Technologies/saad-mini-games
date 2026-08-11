using UnityEngine;
using UnityEditor;
using System.Reflection;

public class FixSpriteRect
{
    [MenuItem("Tools/Fix Background Sprite Rect")]
    public static void Execute()
    {
        string path = "Assets/Infinite background.png";
        
        // Get the texture importer
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        
        if (importer == null)
        {
            Debug.LogError("Could not find texture importer");
            return;
        }
        
        // Load the texture to get its dimensions
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
        {
            Debug.LogError("Could not load texture");
            return;
        }
        
        int width = texture.width;
        int height = texture.height;
        
        Debug.Log($"Texture dimensions: {width}x{height}");
        
        // Set sprite mode to Single
        importer.spriteImportMode = SpriteImportMode.Single;
        
        // Set the sprite rect to cover the entire texture
        importer.spritePixelsPerUnit = 100;
        importer.spritePivot = new Vector2(0.5f, 0.5f);
        
        // For single sprite mode, we need to set the sprite rect
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        importer.SetTextureSettings(settings);
        
        // Save and reimport
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
        
        Debug.Log($"Sprite rect set to full texture: 0,0,{width},{height} with center pivot");
        
        // Verify the change
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
        {
            Debug.Log($"New sprite rect: {sprite.rect}");
            Debug.Log($"New sprite pivot: {sprite.pivot}");
        }
    }
}
