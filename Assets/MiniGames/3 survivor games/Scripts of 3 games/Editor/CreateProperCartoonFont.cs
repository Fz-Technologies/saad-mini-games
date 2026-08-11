using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;

public class CreateProperCartoonFont
{
    [MenuItem("Tools/Create Proper Cartoon Font")]
    public static void CreateFont()
    {
        // Load the TTF font
        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LilitaOne-Regular.ttf");
        
        if (sourceFont == null)
        {
            Debug.LogError("LilitaOne-Regular.ttf not found!");
            return;
        }
        
        Debug.Log("Found font: " + sourceFont.name);
        
        // Create font asset using the simple method
        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(sourceFont);
        
        if (fontAsset == null)
        {
            Debug.LogError("Failed to create font asset!");
            return;
        }
        
        fontAsset.name = "LilitaOne SDF";
        
        // Manually populate the atlas with numbers
        fontAsset.atlasPopulationMode = TMPro.AtlasPopulationMode.Dynamic;
        
        // Try to add common characters
        string characters = "0123456789";
        fontAsset.TryAddCharacters(characters);
        
        // Save the font asset
        string fontAssetPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LilitaOne SDF.asset";
        
        // Delete old asset if it exists
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath) != null)
        {
            AssetDatabase.DeleteAsset(fontAssetPath);
        }
        
        AssetDatabase.CreateAsset(fontAsset, fontAssetPath);
        
        // Save the atlas texture as a sub-asset
        if (fontAsset.atlasTexture != null)
        {
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
        }
        
        // Save the material as a sub-asset
        if (fontAsset.material != null)
        {
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"Created TMP font asset at {fontAssetPath}");
        
        // Now update the damage number prefab
        string prefabPath = "Assets/Prefabs/DamageNumber.prefab";
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
        
        if (prefabInstance != null)
        {
            TextMeshProUGUI text = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
            
            if (text != null)
            {
                text.font = fontAsset;
                text.outlineWidth = 0.4f;
                text.outlineColor = Color.black;
                
                Debug.Log("Assigned Lilita One font to damage number prefab");
                
                PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
                PrefabUtility.UnloadPrefabContents(prefabInstance);
                
                Debug.Log("Font setup complete!");
            }
            else
            {
                Debug.LogError("TextMeshProUGUI not found!");
                PrefabUtility.UnloadPrefabContents(prefabInstance);
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
