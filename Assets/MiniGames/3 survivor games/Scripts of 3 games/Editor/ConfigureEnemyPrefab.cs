using UnityEngine;
using UnityEditor;

public class ConfigureEnemyPrefab
{
    [InitializeOnLoadMethod]
    static void OnLoad()
    {
        ConfigurePrefabs();
    }
    
    static void ConfigurePrefabs()
    {
        // Load the Zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab == null) return;

        // Load the Gem prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        if (gemPrefab == null) return;

        // Get the Enemy component and set the gem prefab
        Enemy enemy = zombiePrefab.GetComponent<Enemy>();
        if (enemy != null)
        {
            // Use reflection to set the private field
            var field = typeof(Enemy).GetField("gemPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(enemy, gemPrefab);
                Debug.Log("Configured Zombie prefab with Gem prefab!");
                
                // Save the prefab
                PrefabUtility.SavePrefabAsset(zombiePrefab);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
