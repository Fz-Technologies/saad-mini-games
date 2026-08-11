using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class CreateSquareSprite : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Create Square Sprite")]
    static void CreateSprite()
    {
        // Create a 64x64 white texture
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Save as PNG
        byte[] bytes = texture.EncodeToPNG();
        string path = "Assets/Sprites/Square.png";
        System.IO.Directory.CreateDirectory("Assets/Sprites");
        System.IO.File.WriteAllBytes(path, bytes);
        
        AssetDatabase.Refresh();
        
        // Import as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }
        
        Debug.Log("Square sprite created at: " + path);
    }
#endif
}
