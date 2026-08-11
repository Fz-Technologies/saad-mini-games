using UnityEngine;
using UnityEditor;

public class CheckPhysicsSettings
{
    [MenuItem("Tools/Check Physics2D Settings")]
    public static void Execute()
    {
        // Check if Default layer can collide with itself
        bool canCollide = !Physics2D.GetIgnoreLayerCollision(0, 0);
        Debug.Log($"Default layer can collide with itself: {canCollide}");
        
        // Ensure collision is enabled
        if (!canCollide)
        {
            Physics2D.IgnoreLayerCollision(0, 0, false);
            Debug.Log("Enabled collision between Default layers");
        }
        
        // Log bullet and zombie layers
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        
        if (bulletPrefab != null)
        {
            Debug.Log($"Bullet layer: {LayerMask.LayerToName(bulletPrefab.layer)} ({bulletPrefab.layer})");
        }
        
        if (zombiePrefab != null)
        {
            Debug.Log($"Zombie layer: {LayerMask.LayerToName(zombiePrefab.layer)} ({zombiePrefab.layer})");
        }
        
        Debug.Log("Physics2D settings check complete");
    }
}
