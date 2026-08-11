using UnityEngine;
using UnityEditor;
using TMPro;

public class UpdateDamageNumberStyle
{
    [MenuItem("Tools/Update Damage Number Style")]
    public static void Execute()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DamageNumber.prefab");
        if (prefab == null)
        {
            Debug.LogError("DamageNumber prefab not found!");
            return;
        }
        
        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(path);
        
        // Update RectTransform size
        RectTransform rect = prefabInstance.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(100, 50); // Smaller size
        }
        
        // Update TextMeshProUGUI
        TextMeshProUGUI tmp = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.fontSize = 36; // Smaller font size
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            
            // Add black outline
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = Color.black;
            
            Debug.Log("Updated text properties");
        }
        
        // Save the prefab
        PrefabUtility.SaveAsPrefabAsset(prefabInstance, path);
        PrefabUtility.UnloadPrefabContents(prefabInstance);
        
        AssetDatabase.SaveAssets();
        Debug.Log("Damage number style updated successfully!");
    }
}
