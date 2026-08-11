using UnityEngine;
using UnityEditor;
using TMPro;

public class AddOutlineToDamageNumber
{
    [MenuItem("Tools/Fix Damage Number Outline")]
    public static void FixOutline()
    {
        // Load the prefab
        string prefabPath = "Assets/Prefabs/DamageNumber.prefab";
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
        
        if (prefabInstance == null)
        {
            Debug.LogError("DamageNumber prefab not found!");
            return;
        }
        
        TextMeshProUGUI text = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
        
        if (text != null)
        {
            // Set outline properties
            text.fontStyle = FontStyles.Bold;
            text.outlineWidth = 0.2f;
            text.outlineColor = Color.black;
            
            // Also enable outline in material
            if (text.fontMaterial != null)
            {
                text.fontMaterial.EnableKeyword("OUTLINE_ON");
                text.fontMaterial.SetColor("_OutlineColor", Color.black);
                text.fontMaterial.SetFloat("_OutlineWidth", 0.2f);
            }
            
            Debug.Log("Set outline width to 0.2 and color to black");
            
            // Save the prefab
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabInstance);
            
            Debug.Log("Damage number outline fixed successfully!");
        }
        else
        {
            Debug.LogError("TextMeshProUGUI component not found in prefab!");
            PrefabUtility.UnloadPrefabContents(prefabInstance);
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
