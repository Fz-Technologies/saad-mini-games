using UnityEngine;
using UnityEditor;

public class VerifyGemPrefab
{
    [MenuItem("Tools/Verify Gem Prefab")]
    public static void Execute()
    {
        // Load the gem prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        
        if (gemPrefab == null)
        {
            Debug.LogError("Could not load Gem prefab");
            return;
        }
        
        Debug.Log($"Gem prefab scale: {gemPrefab.transform.localScale}");
        Debug.Log($"Gem prefab position: {gemPrefab.transform.localPosition}");
        
        SpriteRenderer sr = gemPrefab.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Debug.Log($"Gem sprite: {sr.sprite?.name}");
            Debug.Log($"Gem sorting layer: {sr.sortingLayerName}, order: {sr.sortingOrder}");
            Debug.Log($"Gem color: {sr.color}");
        }
        
        CircleCollider2D col = gemPrefab.GetComponent<CircleCollider2D>();
        if (col != null)
        {
            Debug.Log($"Gem collider radius: {col.radius}, isTrigger: {col.isTrigger}");
        }
        
        // Check zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            Enemy enemy = zombiePrefab.GetComponent<Enemy>();
            if (enemy != null)
            {
                // Use reflection to get the gemPrefab field
                var field = typeof(Enemy).GetField("gemPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    GameObject assignedGem = field.GetValue(enemy) as GameObject;
                    Debug.Log($"Zombie's gemPrefab: {(assignedGem != null ? assignedGem.name : "NULL")}");
                    if (assignedGem != null)
                    {
                        Debug.Log($"Assigned gem scale: {assignedGem.transform.localScale}");
                    }
                }
            }
        }
    }
}
