using UnityEngine;
using UnityEditor;
using System.IO;

public class SpriteCreator
{
    public static void CreateSquareSprite()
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
        Directory.CreateDirectory("Assets/Sprites");
        File.WriteAllBytes(path, bytes);
        
        AssetDatabase.Refresh();
        
        // Import as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64;
            importer.SaveAndReimport();
        }
        
        Debug.Log("Square sprite created at: " + path);
    }
    
    public static void CreateCircleSprite()
    {
        // Create a 128x128 circle texture
        int size = 128;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 pos = new Vector2(x, y);
                float distance = Vector2.Distance(pos, center);
                
                // Create smooth circle with anti-aliasing
                if (distance < radius - 1)
                {
                    pixels[y * size + x] = Color.white;
                }
                else if (distance < radius)
                {
                    float alpha = radius - distance;
                    pixels[y * size + x] = new Color(1, 1, 1, alpha);
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Save as PNG
        byte[] bytes = texture.EncodeToPNG();
        string path = "Assets/Sprites/Circle.png";
        Directory.CreateDirectory("Assets/Sprites");
        File.WriteAllBytes(path, bytes);
        
        AssetDatabase.Refresh();
        
        // Import as sprite
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 128;
            importer.SaveAndReimport();
        }
        
        Debug.Log("Circle sprite created at: " + path);
    }
}
