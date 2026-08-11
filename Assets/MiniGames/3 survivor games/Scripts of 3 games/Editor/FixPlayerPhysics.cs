using UnityEngine;
using UnityEditor;

public class FixPlayerPhysics
{
    [MenuItem("Tools/Fix Player Physics for Collision")]
    public static void FixPhysics()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }
        
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Keep player dynamic but prevent bouncing
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Prevent rotation
            rb.gravityScale = 0f; // No gravity
            
            // Reduce bounciness
            PhysicsMaterial2D material = new PhysicsMaterial2D("PlayerMaterial");
            material.friction = 0f;
            material.bounciness = 0f;
            
            string materialPath = "Assets/Materials/PlayerPhysicsMaterial.physicsMaterial2D";
            AssetDatabase.CreateAsset(material, materialPath);
            
            CircleCollider2D collider = player.GetComponent<CircleCollider2D>();
            if (collider != null)
            {
                collider.sharedMaterial = material;
            }
            
            Debug.Log("Player physics fixed - no bounce, continuous collision");
        }
        
        // Also fix zombie physics
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            string prefabPath = AssetDatabase.GetAssetPath(zombiePrefab);
            GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
            
            Rigidbody2D zombieRb = prefabInstance.GetComponent<Rigidbody2D>();
            if (zombieRb != null)
            {
                zombieRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                
                // Create physics material for zombie
                PhysicsMaterial2D zombieMaterial = new PhysicsMaterial2D("ZombieMaterial");
                zombieMaterial.friction = 0f;
                zombieMaterial.bounciness = 0f;
                
                string zombieMatPath = "Assets/Materials/ZombiePhysicsMaterial.physicsMaterial2D";
                AssetDatabase.CreateAsset(zombieMaterial, zombieMatPath);
                
                CircleCollider2D zombieCollider = prefabInstance.GetComponent<CircleCollider2D>();
                if (zombieCollider != null)
                {
                    zombieCollider.sharedMaterial = zombieMaterial;
                }
            }
            
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabInstance);
            
            Debug.Log("Zombie physics fixed - no bounce");
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        
        Debug.Log("Physics setup complete!");
    }
}
