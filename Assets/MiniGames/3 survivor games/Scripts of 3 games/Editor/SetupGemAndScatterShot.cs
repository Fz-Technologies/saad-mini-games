using UnityEngine;
using UnityEditor;

public class SetupGemAndScatterShot : Editor
{
    [MenuItem("Tools/Setup Gem and Scatter Shot")]
    public static void Setup()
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

        // Get the Enemy component and set the gem prefab
        Enemy enemy = zombiePrefab.GetComponent<Enemy>();
        if (enemy != null)
        {
            SerializedObject serializedEnemy = new SerializedObject(enemy);
            SerializedProperty gemPrefabProp = serializedEnemy.FindProperty("gemPrefab");
            gemPrefabProp.objectReferenceValue = gemPrefab;
            serializedEnemy.ApplyModifiedProperties();
            Debug.Log("Set Gem prefab on Zombie prefab!");
        }

        // Save the prefab changes
        PrefabUtility.SavePrefabAsset(zombiePrefab);
        AssetDatabase.SaveAssets();
        
        Debug.Log("Setup complete! Gem prefab assigned to Zombie.");
    }
}
