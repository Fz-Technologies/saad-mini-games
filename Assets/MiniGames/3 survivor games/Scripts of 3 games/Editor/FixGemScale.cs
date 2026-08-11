using UnityEngine;
using UnityEditor;

public class FixGemScale
{
    [MenuItem("Tools/Fix Gem Scale")]
    public static void Execute()
    {
        // Load the gem prefab
        string prefabPath = "Assets/Prefabs/Gem.prefab";
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        
        if (gemPrefab == null)
        {
            Debug.LogError("Could not load Gem prefab");
            return;
        }
        
        Debug.Log($"Current gem scale: {gemPrefab.transform.localScale}");
        
        // Modify the prefab
        using (var editingScope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
        {
            GameObject prefabRoot = editingScope.prefabContentsRoot;
            prefabRoot.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            Debug.Log($"Set gem scale to: {prefabRoot.transform.localScale}");
        }
        
        // Verify the change
        gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        Debug.Log($"New gem scale: {gemPrefab.transform.localScale}");
    }
}
