using UnityEngine;
using UnityEditor;

public class CreateWhiteSprite
{
    [MenuItem("Tools/Create White Sprite")]
    public static void Create()
    {
        // Create a 32x32 white texture
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Save as PNG
        byte[] bytes = texture.EncodeToPNG();
        string path = "Assets/Sprites/WhiteSquare.png";
        System.IO.File.WriteAllBytes(path, bytes);
        
        AssetDatabase.Refresh();
        
        // Import as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }
        
        Debug.Log("White sprite created at: " + path);
    }
}
