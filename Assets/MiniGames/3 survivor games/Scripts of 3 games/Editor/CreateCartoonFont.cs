using UnityEngine;
using UnityEditor;
using TMPro;
using TMPro.EditorUtilities;

public class CreateCartoonFont
{
    [MenuItem("Tools/Create Cartoon Font for Damage Numbers")]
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
        
        // Create TMP font asset
        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(sourceFont);
        fontAsset.name = "LilitaOne SDF";
        
        // Save the font asset
        string fontAssetPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LilitaOne SDF.asset";
        AssetDatabase.CreateAsset(fontAsset, fontAssetPath);
        
        Debug.Log($"Created TMP font asset at {fontAssetPath}");
        
        // Now update the damage number prefab to use this font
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
