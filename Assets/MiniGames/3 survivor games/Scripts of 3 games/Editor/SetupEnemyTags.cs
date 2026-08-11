using UnityEngine;
using UnityEditor;

public class SetupEnemyTags
{
    [MenuItem("Tools/Setup Enemy Tags and Collisions")]
    public static void SetupTags()
    {
        // Create Enemy tag if it doesn't exist
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        bool enemyTagExists = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals("Enemy"))
            {
                enemyTagExists = true;
                break;
            }
        }
        
        if (!enemyTagExists)
        {
            tagsProp.InsertArrayElementAtIndex(0);
            SerializedProperty n = tagsProp.GetArrayElementAtIndex(0);
            n.stringValue = "Enemy";
            tagManager.ApplyModifiedProperties();
            Debug.Log("Created 'Enemy' tag");
        }
        
        // Setup zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            string prefabPath = AssetDatabase.GetAssetPath(zombiePrefab);
            GameObject prefabInstance = PrefabUtility.LoadPrefabContents(prefabPath);
            
            // Set tag
            prefabInstance.tag = "Enemy";
            
            // Ensure it has a CircleCollider2D (not trigger)
            CircleCollider2D collider = prefabInstance.GetComponent<CircleCollider2D>();
            if (collider == null)
            {
                collider = prefabInstance.AddComponent<CircleCollider2D>();
            }
            collider.isTrigger = false; // Must be false for OnCollisionEnter2D
            collider.radius = 0.15f;
            
            // Ensure Rigidbody2D is set correctly
            Rigidbody2D rb = prefabInstance.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }
            
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
            PrefabUtility.UnloadPrefabContents(prefabInstance);
            
            Debug.Log("Zombie prefab configured with Enemy tag and collision");
        }
        
        // Setup player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Ensure player has a collider (not trigger)
            CircleCollider2D playerCollider = player.GetComponent<CircleCollider2D>();
            if (playerCollider == null)
            {
                playerCollider = player.AddComponent<CircleCollider2D>();
            }
            playerCollider.isTrigger = false;
            playerCollider.radius = 0.15f;
            
            Debug.Log("Player collision configured");
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Enemy tags and collisions setup complete!");
    }
}
