using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class CreatePlayerWalkAnimation
{
    [MenuItem("Tools/Create Player Walk Animation")]
    public static void Execute()
    {
        string spritePath = "Assets/PLAYER WALKING.png";
        
        // Step 1: Configure the sprite sheet
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find player walk sprite sheet");
            return;
        }
        
        Debug.Log("Configuring player sprite sheet...");
        
        // Set texture type to sprite
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Point; // Pixel perfect
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        
        // Get texture dimensions
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(spritePath);
        int width = texture.width;
        int height = texture.height;
        
        Debug.Log($"Texture size: {width}x{height}");
        
        // Calculate sprite size - need to determine grid layout
        // Let's check if it's a horizontal strip or grid
        // Assuming it's similar to zombie (5x5 or horizontal strip)
        // For now, let's assume it's a horizontal strip of frames
        
        // Try to detect the layout by checking common patterns
        int columns = 0;
        int rows = 1;
        
        // Common sprite sheet layouts
        if (width > height * 2) // Likely horizontal strip
        {
            // Estimate number of frames based on aspect ratio
            columns = Mathf.RoundToInt((float)width / height);
            rows = 1;
        }
        else if (height > width * 2) // Likely vertical strip
        {
            columns = 1;
            rows = Mathf.RoundToInt((float)height / width);
        }
        else // Likely a grid
        {
            // Assume square grid
            float aspectRatio = (float)width / height;
            if (aspectRatio > 1.5f)
            {
                columns = 5;
                rows = Mathf.CeilToInt(25f / columns);
            }
            else
            {
                columns = 4;
                rows = 4;
            }
        }
        
        Debug.Log($"Detected layout: {columns}x{rows}");
        
        int spriteWidth = width / columns;
        int spriteHeight = height / rows;
        
        Debug.Log($"Sprite size: {spriteWidth}x{spriteHeight}");
        
        // Create sprite metadata for slicing
        List<SpriteMetaData> spriteSheet = new List<SpriteMetaData>();
        int spriteIndex = 0;
        
        // Slice from top-left to bottom-right
        for (int row = rows - 1; row >= 0; row--) // Start from top
        {
            for (int col = 0; col < columns; col++)
            {
                SpriteMetaData sprite = new SpriteMetaData();
                sprite.name = $"player_walk_{spriteIndex}";
                sprite.rect = new Rect(
                    col * spriteWidth,
                    row * spriteHeight,
                    spriteWidth,
                    spriteHeight
                );
                sprite.pivot = new Vector2(0.5f, 0.5f);
                sprite.alignment = (int)SpriteAlignment.Center;
                
                spriteSheet.Add(sprite);
                spriteIndex++;
            }
        }
        
        importer.spritesheet = spriteSheet.ToArray();
        
        // Save and reimport
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
        
        Debug.Log($"Sliced sprite sheet into {spriteSheet.Count} sprites");
        
        // Step 2: Create animation clip
        AnimationClip clip = new AnimationClip();
        clip.frameRate = 12; // 12 FPS for smooth animation
        
        // Load all sprites
        Object[] sprites = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        List<Sprite> spriteList = new List<Sprite>();
        
        foreach (Object obj in sprites)
        {
            if (obj is Sprite)
            {
                spriteList.Add(obj as Sprite);
            }
        }
        
        // Sort sprites by name
        spriteList.Sort((a, b) => a.name.CompareTo(b.name));
        
        Debug.Log($"Found {spriteList.Count} sprites");
        
        // Create animation curve
        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";
        
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[spriteList.Count];
        
        for (int i = 0; i < spriteList.Count; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe();
            keyframes[i].time = i / clip.frameRate;
            keyframes[i].value = spriteList[i];
        }
        
        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);
        
        // Set loop
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        
        // Save animation clip
        string animPath = "Assets/Animations/PlayerWalk.anim";
        
        // Create Animations folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }
        
        AssetDatabase.CreateAsset(clip, animPath);
        AssetDatabase.SaveAssets();
        
        Debug.Log($"Created animation clip at: {animPath}");
        Debug.Log("Player walk animation created successfully!");
    }
}
