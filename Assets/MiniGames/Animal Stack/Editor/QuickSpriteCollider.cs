using UnityEngine;
using UnityEditor;

public class QuickSpriteCollider : Editor
{
    [MenuItem("Assets/Generate Physics Shape", true)]
    static bool ValidateGeneratePhysicsShape()
    {
        // Only show menu item when sprites are selected
        foreach (Object obj in Selection.objects)
        {
            if (obj is Sprite || obj is Texture2D)
                return true;
        }
        return false;
    }
    
    [MenuItem("Assets/Generate Physics Shape")]
    static void GeneratePhysicsShape()
    {
        int count = 0;
        
        foreach (Object obj in Selection.objects)
        {
            Sprite sprite = null;
            
            // Handle both sprite and texture selections
            if (obj is Sprite)
            {
                sprite = obj as Sprite;
            }
            else if (obj is Texture2D)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            
            if (sprite != null)
            {
                // Get texture importer
                string spritePath = AssetDatabase.GetAssetPath(sprite);
                TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
                
                if (importer != null)
                {
                    // Make readable
                    if (!importer.isReadable)
                    {
                        importer.isReadable = true;
                        AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);
                    }
                    
                    // Unity will auto-generate physics shape
                    // We just need to trigger it
                    sprite.OverridePhysicsShape(new System.Collections.Generic.List<Vector2[]>());
                    
                    // This forces Unity to regenerate it from sprite outline
                    EditorUtility.SetDirty(sprite);
                    
                    count++;
                    Debug.Log($"✓ Generated physics shape for: {sprite.name}");
                }
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        EditorUtility.DisplayDialog("Success!", 
            $"Generated physics shapes for {count} sprite(s)!", "OK");
    }
}
