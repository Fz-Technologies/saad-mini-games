using UnityEngine;
using UnityEditor;

public class FixBulletCollision
{
    [MenuItem("Tools/Fix Bullet Collision Detection")]
    public static void Execute()
    {
        // Load the bullet prefab
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        
        if (bulletPrefab != null)
        {
            Rigidbody2D rb = bulletPrefab.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                EditorUtility.SetDirty(bulletPrefab);
                AssetDatabase.SaveAssets();
                Debug.Log("Bullet collision detection set to Continuous");
            }
        }
        else
        {
            Debug.LogError("Bullet prefab not found");
        }
    }
}
