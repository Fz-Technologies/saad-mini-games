using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class FixPlayerWalkAnimation
{
    // User needs to specify the correct layout here
    // Common options: 
    // - 8x2 = 16 frames (8 columns, 2 rows)
    // - 5x4 = 20 frames (5 columns, 4 rows)
    // - 6x4 = 24 frames (6 columns, 4 rows)
    
    private static int COLUMNS = 8;  // Change this based on actual sprite sheet
    private static int ROWS = 2;     // Change this based on actual sprite sheet
    
    [MenuItem("Tools/Fix Player Walk Animation (6x6)")]
    public static void Execute_6x6()
    {
        COLUMNS = 6;
        ROWS = 6;
        Execute();
    }
    
    [MenuItem("Tools/Fix Player Walk Animation (8x2)")]
    public static void Execute_8x2()
    {
        COLUMNS = 8;
        ROWS = 2;
        Execute();
    }
    
    [MenuItem("Tools/Fix Player Walk Animation (5x4)")]
    public static void Execute_5x4()
    {
        COLUMNS = 5;
        ROWS = 4;
        Execute();
    }
    
    [MenuItem("Tools/Fix Player Walk Animation (6x4)")]
    public static void Execute_6x4()
    {
        COLUMNS = 6;
        ROWS = 4;
        Execute();
    }
    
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
        
        Debug.Log($"Slicing player sprite sheet with {COLUMNS}x{ROWS} layout...");
        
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
        
        int spriteWidth = width / COLUMNS;
        int spriteHeight = height / ROWS;
        
        Debug.Log($"Sprite size: {spriteWidth}x{spriteHeight} ({COLUMNS * ROWS} total frames)");
        
        // Create sprite metadata for slicing
        List<SpriteMetaData> spriteSheet = new List<SpriteMetaData>();
        int spriteIndex = 0;
        
        // Slice from top-left to bottom-right
        for (int row = ROWS - 1; row >= 0; row--) // Start from top
        {
            for (int col = 0; col < COLUMNS; col++)
            {
                SpriteMetaData sprite = new SpriteMetaData();
                sprite.name = $"player_walk_{spriteIndex:D2}";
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
        
        // Wait for import to complete
        AssetDatabase.Refresh();
        
        // Step 2: Load or create animation clip
        string animPath = "Assets/Animations/PlayerWalk.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath);
        
        bool isNewClip = (clip == null);
        
        if (clip == null)
        {
            clip = new AnimationClip();
        }
        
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
        
        Debug.Log($"Found {spriteList.Count} sprites for animation");
        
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
        if (isNewClip)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            {
                AssetDatabase.CreateFolder("Assets", "Animations");
            }
            AssetDatabase.CreateAsset(clip, animPath);
        }
        else
        {
            EditorUtility.SetDirty(clip);
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"Created animation clip at: {animPath} with {COLUMNS}x{ROWS} layout");
        Debug.Log("Player walk animation fixed successfully!");
    }
}
