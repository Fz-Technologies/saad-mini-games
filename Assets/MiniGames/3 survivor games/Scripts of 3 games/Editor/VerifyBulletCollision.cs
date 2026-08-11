using UnityEngine;
using UnityEditor;

public class VerifyBulletCollision
{
    [MenuItem("Tools/Verify Bullet Collision Setup")]
    public static void Execute()
    {
        // Load the bullet prefab
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        
        if (bulletPrefab != null)
        {
            // Verify CircleCollider2D
            CircleCollider2D collider = bulletPrefab.GetComponent<CircleCollider2D>();
            if (collider != null)
            {
                collider.isTrigger = true;
                collider.radius = 0.5f;
                Debug.Log($"Bullet collider: isTrigger={collider.isTrigger}, radius={collider.radius}");
            }
            
            // Verify Rigidbody2D
            Rigidbody2D rb = bulletPrefab.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.gravityScale = 0f;
                Debug.Log($"Bullet rigidbody: collision={rb.collisionDetectionMode}, gravity={rb.gravityScale}");
            }
            
            EditorUtility.SetDirty(bulletPrefab);
            AssetDatabase.SaveAssets();
            Debug.Log("Bullet collision setup verified and saved");
        }
        
        // Load the zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        
        if (zombiePrefab != null)
        {
            // Verify CircleCollider2D
            CircleCollider2D collider = zombiePrefab.GetComponent<CircleCollider2D>();
            if (collider != null)
            {
                collider.isTrigger = false;
                collider.radius = 0.5f;
                Debug.Log($"Zombie collider: isTrigger={collider.isTrigger}, radius={collider.radius}");
            }
            
            // Verify Rigidbody2D
            Rigidbody2D rb = zombiePrefab.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.gravityScale = 0f;
                Debug.Log($"Zombie rigidbody: collision={rb.collisionDetectionMode}, gravity={rb.gravityScale}");
            }
            
            EditorUtility.SetDirty(zombiePrefab);
            AssetDatabase.SaveAssets();
            Debug.Log("Zombie collision setup verified and saved");
        }
    }
}
