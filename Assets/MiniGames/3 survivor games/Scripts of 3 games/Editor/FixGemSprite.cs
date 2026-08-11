using UnityEngine;
using UnityEditor;

public class FixGemSprite
{
    [MenuItem("Tools/Fix Gem Sprite")]
    public static void Execute()
    {
        string path = "Assets/SAAD SURVIVO/JEM.png";
        
        // Get the texture importer
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        
        if (importer == null)
        {
            Debug.LogError($"Could not find texture importer at: {path}");
            return;
        }
        
        // Load the texture to get its dimensions
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture != null)
        {
            Debug.Log($"Gem texture dimensions: {texture.width}x{texture.height}");
        }
        
        Debug.Log($"Current texture type: {importer.textureType}");
        Debug.Log($"Current sprite mode: {importer.spriteImportMode}");
        Debug.Log($"Current pixels per unit: {importer.spritePixelsPerUnit}");
        
        // Set to Sprite texture type with proper settings
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100; // Standard pixels per unit
        importer.spritePivot = new Vector2(0.5f, 0.5f); // Center pivot
        
        // Save and reimport
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
        
        Debug.Log("Gem sprite import settings fixed!");
        
        // Check the sprite after reimport
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
        {
            Debug.Log($"Gem sprite rect: {sprite.rect}");
            Debug.Log($"Gem sprite pivot: {sprite.pivot}");
            Debug.Log($"Gem sprite bounds: {sprite.bounds.size}");
        }
    }
}
