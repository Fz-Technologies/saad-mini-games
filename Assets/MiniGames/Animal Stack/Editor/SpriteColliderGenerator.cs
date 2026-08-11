using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SpriteColliderGenerator : EditorWindow
{
    [MenuItem("Tools/Generate Sprite Colliders")]
    public static void ShowWindow()
    {
        GetWindow<SpriteColliderGenerator>("Sprite Collider Generator");
    }
    
    private string spriteFolderPath = "Assets/Animal Stack/Sprites";
    private float alphaTolerance = 0.1f;
    private float detail = 0.05f;
    
    void OnGUI()
    {
        GUILayout.Label("Automatic Sprite Collider Generator", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        spriteFolderPath = EditorGUILayout.TextField("Sprite Folder Path:", spriteFolderPath);
        
        GUILayout.Space(5);
        alphaTolerance = EditorGUILayout.Slider("Alpha Tolerance:", alphaTolerance, 0f, 1f);
        detail = EditorGUILayout.Slider("Detail Level:", detail, 0.01f, 0.5f);
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Generate Colliders for All Sprites", GUILayout.Height(40)))
        {
            GenerateCollidersForFolder();
        }
        
        GUILayout.Space(20);
        GUILayout.Label("Instructions:", EditorStyles.boldLabel);
        GUILayout.Label("1. Set the folder path to your sprites");
        GUILayout.Label("2. Adjust tolerance and detail if needed");
        GUILayout.Label("3. Click the button to auto-generate!");
        GUILayout.Label("4. All sprites will get custom physics shapes");
    }
    
    void GenerateCollidersForFolder()
    {
        // Find all textures in the folder
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { spriteFolderPath });
        
        if (guids.Length == 0)
        {
            EditorUtility.DisplayDialog("No Sprites Found", 
                $"No sprites found in folder: {spriteFolderPath}\n\nMake sure the path is correct!", "OK");
            return;
        }
        
        int processed = 0;
        int failed = 0;
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            
            // Get the texture importer
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            
            if (importer == null || importer.textureType != TextureImporterType.Sprite)
                continue;
            
            try
            {
                // Make texture readable if it isn't
                if (!importer.isReadable)
                {
                    importer.isReadable = true;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
                
                // Load the texture
                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                
                if (texture != null)
                {
                    // Generate custom physics shape
                    Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    
                    if (sprite != null)
                    {
                        // Get sprite's pixel data
                        List<Vector2[]> physicsShapes = GeneratePhysicsShape(texture, sprite);
                        
                        if (physicsShapes.Count > 0)
                        {
                            // Set the custom physics shape
                            sprite.OverridePhysicsShape(physicsShapes);
                            
                            processed++;
                            Debug.Log($"✓ Generated collider for: {sprite.name}");
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"✗ Failed to process {path}: {e.Message}");
                failed++;
            }
        }
        
        EditorUtility.DisplayDialog("Collider Generation Complete!", 
            $"Successfully processed: {processed} sprites\nFailed: {failed} sprites\n\nCheck Console for details.", "OK");
    }
    
    List<Vector2[]> GeneratePhysicsShape(Texture2D texture, Sprite sprite)
    {
        List<Vector2[]> shapes = new List<Vector2[]>();
        
        // Simple outline generation
        // This creates a simplified polygon around the sprite
        int width = texture.width;
        int height = texture.height;
        
        // Sample points around the edge
        List<Vector2> points = new List<Vector2>();
        
        // Top edge
        for (float x = 0; x < width; x += width * detail)
        {
            points.Add(new Vector2(x / sprite.pixelsPerUnit, height / sprite.pixelsPerUnit));
        }
        
        // Right edge
        for (float y = height; y >= 0; y -= height * detail)
        {
            points.Add(new Vector2(width / sprite.pixelsPerUnit, y / sprite.pixelsPerUnit));
        }
        
        // Bottom edge
        for (float x = width; x >= 0; x -= width * detail)
        {
            points.Add(new Vector2(x / sprite.pixelsPerUnit, 0));
        }
        
        // Left edge
        for (float y = 0; y < height; y += height * detail)
        {
            points.Add(new Vector2(0, y / sprite.pixelsPerUnit));
        }
        
        // Offset to center (Unity sprites are centered)
        Vector2 offset = new Vector2(-width / (2f * sprite.pixelsPerUnit), -height / (2f * sprite.pixelsPerUnit));
        for (int i = 0; i < points.Count; i++)
        {
            points[i] += offset;
        }
        
        shapes.Add(points.ToArray());
        return shapes;
    }
}
