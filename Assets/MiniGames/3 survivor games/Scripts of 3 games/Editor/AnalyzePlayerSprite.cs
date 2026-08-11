using UnityEngine;
using UnityEditor;

public class AnalyzePlayerSprite
{
    [MenuItem("Tools/Analyze Player Sprite")]
    public static void Execute()
    {
        string spritePath = "Assets/PLAYER WALKING.png";
        
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spritePath);
        if (texture == null)
        {
            Debug.LogError("Could not load texture");
            return;
        }
        
        int width = texture.width;
        int height = texture.height;
        
        Debug.Log($"=== PLAYER WALKING SPRITE ANALYSIS ===");
        Debug.Log($"Texture dimensions: {width}x{height}");
        Debug.Log($"Aspect ratio: {(float)width / height:F2}");
        
        // Try different grid layouts
        Debug.Log("\n--- Possible layouts ---");
        
        // Horizontal strip
        int hFrames = Mathf.RoundToInt((float)width / height);
        Debug.Log($"Horizontal strip: {hFrames} frames of {height}x{height} each");
        
        // Common grids
        int[] gridSizes = { 2, 3, 4, 5, 6, 8 };
        foreach (int cols in gridSizes)
        {
            foreach (int rows in gridSizes)
            {
                int frameWidth = width / cols;
                int frameHeight = height / rows;
                int totalFrames = cols * rows;
                Debug.Log($"Grid {cols}x{rows}: {totalFrames} frames of {frameWidth}x{frameHeight} each");
            }
        }
        
        Debug.Log("\nPlease tell me the correct layout (e.g., '4x4' or '8 horizontal frames')");
    }
}
