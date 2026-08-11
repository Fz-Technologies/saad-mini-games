using UnityEngine;
using UnityEditor;

public class FixZombieCollision
{
    [MenuItem("Tools/Fix Zombie Collision Detection")]
    public static void Execute()
    {
        // Load the zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        
        if (zombiePrefab != null)
        {
            Rigidbody2D rb = zombiePrefab.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                EditorUtility.SetDirty(zombiePrefab);
                AssetDatabase.SaveAssets();
                Debug.Log("Zombie collision detection set to Continuous");
            }
        }
        else
        {
            Debug.LogError("Zombie prefab not found");
        }
    }
}
