using UnityEngine;
using UnityEditor;

namespace FruitMerge
{
    /// <summary>
    /// Editor script to fix physics settings on existing fruits
    /// </summary>
    public class FixFruitPhysics : EditorWindow
    {
        [MenuItem("Fruit Merge/Fix Fruit Physics")]
        public static void FixAllFruits()
        {
            // Find all Fruit components in scene
            Fruit[] fruits = GameObject.FindObjectsOfType<Fruit>(true);
            
            foreach (Fruit fruit in fruits)
            {
                // Get components
                Rigidbody2D rb = fruit.GetComponent<Rigidbody2D>();
                CircleCollider2D collider = fruit.GetComponent<CircleCollider2D>();
                
                if (rb != null)
                {
                    rb.gravityScale = 2.5f;
                    rb.mass = 1f;
                    rb.linearDamping = 0.5f;
                    rb.angularDamping = 0.5f;
                    rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                }
                
                if (collider != null)
                {
                    // Create bouncy physics material
                    PhysicsMaterial2D bouncyMaterial = new PhysicsMaterial2D("Bouncy");
                    bouncyMaterial.bounciness = 0.3f;
                    bouncyMaterial.friction = 0.4f;
                    collider.sharedMaterial = bouncyMaterial;
                    
                    // Ensure collider radius is set
                    if (fruit.fruitData != null)
                    {
                        collider.radius = fruit.fruitData.radius;
                    }
                }
                
                EditorUtility.SetDirty(fruit.gameObject);
            }
            
            // Also update the prefab
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MiniGames/Fruit Merge/Prefabs/Fruit.prefab");
            if (prefab != null)
            {
                Rigidbody2D prefabRb = prefab.GetComponent<Rigidbody2D>();
                CircleCollider2D prefabCollider = prefab.GetComponent<CircleCollider2D>();
                
                if (prefabRb != null)
                {
                    prefabRb.gravityScale = 2.5f;
                    prefabRb.mass = 1f;
                    prefabRb.linearDamping = 0.5f;
                    prefabRb.angularDamping = 0.5f;
                    prefabRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    prefabRb.constraints = RigidbodyConstraints2D.FreezeRotation;
                }
                
                if (prefabCollider != null)
                {
                    PhysicsMaterial2D bouncyMaterial = new PhysicsMaterial2D("Bouncy");
                    bouncyMaterial.bounciness = 0.3f;
                    bouncyMaterial.friction = 0.4f;
                    prefabCollider.sharedMaterial = bouncyMaterial;
                }
                
                EditorUtility.SetDirty(prefab);
            }
            
            AssetDatabase.SaveAssets();
            
            Debug.Log($"Fixed physics on {fruits.Length} fruits and updated prefab!");
        }
    }
}
