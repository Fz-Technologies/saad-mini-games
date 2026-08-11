using UnityEngine;
using UnityEditor;

public class FixZombieDieSprite
{
    [MenuItem("Tools/Fix Zombie Die Sprite")]
    public static void Execute()
    {
        string path = "Assets/Resources/zombie die.png";
        
        // Get the texture importer
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        
        if (importer == null)
        {
            Debug.LogError($"Could not find texture importer at: {path}");
            return;
        }
        
        Debug.Log($"Current texture type: {importer.textureType}");
        Debug.Log($"Current sprite mode: {importer.spriteImportMode}");
        
        // Set to Sprite texture type
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.spritePivot = new Vector2(0.5f, 0.5f);
        
        // Save and reimport
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
        
        Debug.Log("Zombie die sprite import settings fixed!");
        
        // Test loading
        Sprite testSprite = Resources.Load<Sprite>("zombie die");
        if (testSprite != null)
        {
            Debug.Log($"Successfully loaded sprite: {testSprite.name}");
        }
        else
        {
            Debug.LogError("Still failed to load sprite!");
        }
    }
}
