using UnityEngine;
using UnityEditor;

public class AddMarkerComponents : MonoBehaviour
{
    [MenuItem("Tools/Add Marker Components to Scene")]
    public static void AddComponents()
    {
        // Add PlayerController to player
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        
        foreach (GameObject obj in allObjects)
        {
            // Add PlayerController to objects with PlayerHealth or PlayerMovement
            if (obj.GetComponent<PlayerHealth>() != null || obj.GetComponent<PlayerMovement>() != null)
            {
                if (obj.GetComponent<PlayerController>() == null)
                {
                    obj.AddComponent<PlayerController>();
                    Debug.Log($"✓ Added PlayerController to {obj.name}");
                }
            }
            
            // Add EnemyController to objects with Enemy component
            if (obj.GetComponent<Enemy>() != null)
            {
                if (obj.GetComponent<EnemyController>() == null)
                {
                    obj.AddComponent<EnemyController>();
                    Debug.Log($"✓ Added EnemyController to {obj.name}");
                }
            }
        }
        
        // Update prefabs
        UpdatePrefab("Assets/Prefabs/Zombie.prefab");
        UpdatePrefab("Assets/Prefabs/Tank/TankEnemy.prefab");
        
        Debug.Log("========================================");
        Debug.Log("✅ MARKER COMPONENTS ADDED!");
        Debug.Log("========================================");
    }
    
    private static void UpdatePrefab(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null)
        {
            Enemy enemy = prefab.GetComponent<Enemy>();
            if (enemy != null && prefab.GetComponent<EnemyController>() == null)
            {
                GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                instance.AddComponent<EnemyController>();
                PrefabUtility.ApplyPrefabInstance(instance, InteractionMode.AutomatedAction);
                DestroyImmediate(instance);
                Debug.Log($"✓ Added EnemyController to prefab: {path}");
            }
        }
    }
}
