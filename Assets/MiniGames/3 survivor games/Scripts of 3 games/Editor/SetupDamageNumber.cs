using UnityEngine;
using UnityEditor;
using TMPro;

public class SetupDamageNumber
{
    [MenuItem("Tools/Setup Damage Number Material")]
    public static void SetupMaterial()
    {
        // Load the default TMP font material
        Material sourceMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        
        if (sourceMaterial == null)
        {
            Debug.LogError("Source material not found!");
            return;
        }
        
        // Create a new material instance with outline enabled
        Material newMaterial = new Material(sourceMaterial);
        newMaterial.name = "DamageNumber Material";
        
        // Enable outline
        newMaterial.EnableKeyword("OUTLINE_ON");
        newMaterial.SetColor("_OutlineColor", Color.black);
        newMaterial.SetFloat("_OutlineWidth", 0.3f);
        
        // Save the material
        string materialPath = "Assets/Materials/DamageNumberMaterial.mat";
        AssetDatabase.CreateAsset(newMaterial, materialPath);
        
        Debug.Log($"Created material at {materialPath}");
        
        // Now assign it to the prefab
        string prefabPath = "Assets/Prefabs/DamageNumber.prefab";
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
        
        if (prefabInstance != null)
        {
            TextMeshProUGUI text = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
            
            if (text != null)
            {
                // Assign the new material
                text.fontMaterial = newMaterial;
                text.outlineWidth = 0.3f;
                text.outlineColor = Color.black;
                
                Debug.Log("Assigned material to damage number prefab");
                
                // Save the prefab
                PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
                PrefabUtility.UnloadPrefabContents(prefabInstance);
                
                Debug.Log("Damage number setup complete!");
            }
            else
            {
                Debug.LogError("TextMeshProUGUI not found in prefab!");
                PrefabUtility.UnloadPrefabContents(prefabInstance);
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
