using UnityEngine;
using UnityEditor;

public class ShowPlayerSpriteInspector
{
    [MenuItem("Tools/Show Player Sprite Inspector")]
    public static void Execute()
    {
        string spritePath = "Assets/PLAYER WALKING.png";
        
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spritePath);
        if (texture == null)
        {
            Debug.LogError("Could not load texture");
            return;
        }
        
        // Select the texture in the project window
        Selection.activeObject = texture;
        
        // Focus on the inspector
        EditorApplication.ExecuteMenuItem("Window/General/Inspector");
        
        Debug.Log($"Selected PLAYER WALKING.png in inspector. Texture size: {texture.width}x{texture.height}");
        Debug.Log("Please look at the sprite sheet and tell me the correct grid layout.");
        Debug.Log("Common layouts: 4x4 (16 frames), 5x4 (20 frames), 6x4 (24 frames), 8x2 (16 frames)");
    }
}
