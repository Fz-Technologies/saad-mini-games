using UnityEngine;
using UnityEditor;
using TMPro;

public class AssignDamageNumber
{
    [MenuItem("Tools/Fix Damage Number Font")]
    public static void FixFont()
    {
        // Load the original working font
        TMP_FontAsset originalFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        
        if (originalFont == null)
        {
            Debug.LogError("LiberationSans SDF not found!");
            return;
        }
        
        // Update the damage number prefab
        string prefabPath = "Assets/Prefabs/DamageNumber.prefab";
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
        
        if (prefabInstance != null)
        {
            TextMeshProUGUI text = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
            
            if (text != null)
            {
                text.font = originalFont;
                text.outlineWidth = 0.4f;
                text.outlineColor = Color.black;
                
                Debug.Log("Reverted to Liberation Sans font with bigger outline");
                
                PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
                PrefabUtility.UnloadPrefabContents(prefabInstance);
                
                Debug.Log("Font fixed!");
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
