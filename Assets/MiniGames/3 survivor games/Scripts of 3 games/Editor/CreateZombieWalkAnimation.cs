using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class CreateZombieWalkAnimation
{
    [MenuItem("Tools/Create Zombie Walk Animation")]
    public static void Execute()
    {
        string spritePath = "Assets/ZOMBIE WALK.png";
        
        // Step 1: Configure the sprite sheet
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find zombie walk sprite sheet");
            return;
        }
        
        Debug.Log("Configuring sprite sheet...");
        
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
        
        // Calculate sprite size (5x5 grid = 25 frames)
        int columns = 5;
        int rows = 5;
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
                sprite.name = $"zombie_walk_{spriteIndex}";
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
        string animPath = "Assets/Animations/ZombieWalk.anim";
        
        // Create Animations folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }
        
        AssetDatabase.CreateAsset(clip, animPath);
        AssetDatabase.SaveAssets();
        
        Debug.Log($"Created animation clip at: {animPath}");
        Debug.Log("Zombie walk animation created successfully!");
    }
}
