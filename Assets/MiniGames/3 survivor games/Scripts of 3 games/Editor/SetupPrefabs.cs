using UnityEngine;
using UnityEditor;

public static class SetupPrefabs
{
    public static void Execute()
    {
        // Load the Zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab == null)
        {
            Debug.LogError("Zombie prefab not found!");
            return;
        }

        // Load the Gem prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        if (gemPrefab == null)
        {
            Debug.LogError("Gem prefab not found!");
            return;
        }

        // Get the Enemy component
        Enemy enemy = zombiePrefab.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogError("Enemy component not found on Zombie prefab!");
            return;
        }
        
        // Use SerializedObject to modify the prefab
        SerializedObject so = new SerializedObject(enemy);
        SerializedProperty prop = so.FindProperty("gemPrefab");
        if (prop != null)
        {
            prop.objectReferenceValue = gemPrefab;
            so.ApplyModifiedProperties();
            Debug.Log("Set gemPrefab on Zombie prefab!");
        }
        else
        {
            Debug.LogError("Could not find gemPrefab property!");
        }

        // Save changes
        EditorUtility.SetDirty(zombiePrefab);
        AssetDatabase.SaveAssets();
        
        Debug.Log("Setup complete! Gem prefab assigned to Zombie prefab.");
    }
}
