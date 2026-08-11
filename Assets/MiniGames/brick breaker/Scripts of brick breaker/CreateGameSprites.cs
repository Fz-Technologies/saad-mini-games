#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class CreateGameSprites : MonoBehaviour
{
    [MenuItem("Tools/Create Game Sprites")]
    static void CreateSprites()
    {
        // Create Sprites folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
        {
            AssetDatabase.CreateFolder("Assets", "Sprites");
        }

        // Create paddle sprite
        CreatePaddleSprite();
        
        // Create brick sprites for each type
        CreateBrickSprite("NormalBrick", new Color(0f, 0.8f, 0.27f, 1f)); // Green
        CreateBrickSprite("MediumBrick", new Color(1f, 0.87f, 0f, 1f)); // Yellow
        CreateBrickSprite("HardBrick", new Color(1f, 0.4f, 0f, 1f)); // Orange
        CreateBrickSprite("UnbreakableBrick", new Color(0.33f, 0.33f, 0.33f, 1f)); // Dark Grey
        CreateBrickSprite("ExplosiveBrick", new Color(1f, 0f, 0f, 1f)); // Red
        CreateBrickSprite("DuplicateBallBrick", new Color(0f, 0.5f, 1f, 1f)); // Blue

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Game sprites created successfully!");
    }

    static void CreatePaddleSprite()
    {
        int width = 256;
        int height = 64;
        Texture2D texture = new Texture2D(width, height);
        
        Color paddleColor = new Color(0f, 0.9f, 0.9f, 1f); // Cyan
        Color highlightColor = new Color(0.5f, 1f, 1f, 1f); // Light cyan
        Color shadowColor = new Color(0f, 0.6f, 0.6f, 1f); // Dark cyan
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Create rounded rectangle with gradient
                float normalizedY = y / (float)height;
                float normalizedX = x / (float)width;
                
                // Rounded corners
                float cornerRadius = 0.15f;
                bool isInCorner = false;
                
                if (normalizedX < cornerRadius && normalizedY < cornerRadius)
                {
                    float dist = Vector2.Distance(new Vector2(normalizedX, normalizedY), new Vector2(cornerRadius, cornerRadius));
                    isInCorner = dist > cornerRadius;
                }
                else if (normalizedX > 1f - cornerRadius && normalizedY < cornerRadius)
                {
                    float dist = Vector2.Distance(new Vector2(normalizedX, normalizedY), new Vector2(1f - cornerRadius, cornerRadius));
                    isInCorner = dist > cornerRadius;
                }
                else if (normalizedX < cornerRadius && normalizedY > 1f - cornerRadius)
                {
                    float dist = Vector2.Distance(new Vector2(normalizedX, normalizedY), new Vector2(cornerRadius, 1f - cornerRadius));
                    isInCorner = dist > cornerRadius;
                }
                else if (normalizedX > 1f - cornerRadius && normalizedY > 1f - cornerRadius)
                {
                    float dist = Vector2.Distance(new Vector2(normalizedX, normalizedY), new Vector2(1f - cornerRadius, 1f - cornerRadius));
                    isInCorner = dist > cornerRadius;
                }
                
                if (isInCorner)
                {
                    texture.SetPixel(x, y, Color.clear);
                }
                else
                {
                    // Gradient effect
                    Color pixelColor;
                    if (normalizedY > 0.7f)
                    {
                        pixelColor = Color.Lerp(paddleColor, highlightColor, (normalizedY - 0.7f) / 0.3f);
                    }
                    else if (normalizedY < 0.3f)
                    {
                        pixelColor = Color.Lerp(shadowColor, paddleColor, normalizedY / 0.3f);
                    }
                    else
                    {
                        pixelColor = paddleColor;
                    }
                    
                    texture.SetPixel(x, y, pixelColor);
                }
            }
        }
        
        texture.Apply();
        SaveTexture(texture, "Assets/Sprites/Paddle.png");
    }

    static void CreateBrickSprite(string name, Color baseColor)
    {
        int width = 147;
        int height = 107;
        Texture2D texture = new Texture2D(width, height);
        
        Color highlightColor = Color.Lerp(baseColor, Color.white, 0.4f);
        Color shadowColor = Color.Lerp(baseColor, Color.black, 0.3f);
        Color borderColor = Color.Lerp(baseColor, Color.black, 0.5f);
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float normalizedY = y / (float)height;
                float normalizedX = x / (float)width;
                
                // Border
                if (x < 2 || x >= width - 2 || y < 2 || y >= height - 2)
                {
                    texture.SetPixel(x, y, borderColor);
                }
                // Highlight at top
                else if (normalizedY > 0.8f)
                {
                    Color pixelColor = Color.Lerp(baseColor, highlightColor, (normalizedY - 0.8f) / 0.2f);
                    texture.SetPixel(x, y, pixelColor);
                }
                // Shadow at bottom
                else if (normalizedY < 0.2f)
                {
                    Color pixelColor = Color.Lerp(shadowColor, baseColor, normalizedY / 0.2f);
                    texture.SetPixel(x, y, pixelColor);
                }
                // Main color
                else
                {
                    texture.SetPixel(x, y, baseColor);
                }
            }
        }
        
        texture.Apply();
        SaveTexture(texture, $"Assets/Sprites/{name}.png");
    }

    static void SaveTexture(Texture2D texture, string path)
    {
        byte[] bytes = texture.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, bytes);
        
        AssetDatabase.ImportAsset(path);
        
        // Set texture import settings
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            AssetDatabase.WriteImportSettingsIfDirty(path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }
}
#endif
