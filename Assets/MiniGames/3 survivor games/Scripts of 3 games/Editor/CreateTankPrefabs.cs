using UnityEngine;
using UnityEditor;

public class CreateTankPrefabs : MonoBehaviour
{
    [MenuItem("Tools/Create Tank Prefabs")]
    public static void CreatePrefabs()
    {
        // Load Tank sprites
        Sprite tankSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/TANK.png");
        Sprite jeepSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/JEEP.png");
        Sprite tankBullet = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/TANK BALL.png");
        Sprite chestGem = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/CHEST GEM REPLACER.png");
        
        if (tankSprite == null || jeepSprite == null || tankBullet == null || chestGem == null)
        {
            Debug.LogError("Failed to load Tank sprites!");
            return;
        }
        
        // 1. Create Tank Player Prefab (variant of existing player)
        GameObject originalPlayer = GameObject.FindGameObjectWithTag("Player");
        if (originalPlayer != null)
        {
            // Update sprite in scene
            SpriteRenderer playerRenderer = originalPlayer.GetComponent<SpriteRenderer>();
            if (playerRenderer != null)
            {
                playerRenderer.sprite = tankSprite;
                Debug.Log("✓ Updated Player sprite to Tank");
            }
        }
        
        // 2. Load and update Enemy prefab for Tank scene
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            // Create a prefab variant
            string variantPath = "Assets/Prefabs/Tank/TankEnemy.prefab";
            GameObject variant = PrefabUtility.InstantiatePrefab(zombiePrefab) as GameObject;
            
            SpriteRenderer enemyRenderer = variant.GetComponent<SpriteRenderer>();
            if (enemyRenderer != null)
            {
                enemyRenderer.sprite = jeepSprite;
            }
            
            PrefabUtility.SaveAsPrefabAsset(variant, variantPath);
            DestroyImmediate(variant);
            Debug.Log($"✓ Created Tank Enemy prefab at {variantPath}");
        }
        
        // 3. Load and update Bullet prefab
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bullet.prefab");
        if (bulletPrefab != null)
        {
            string variantPath = "Assets/Prefabs/Tank/TankBullet.prefab";
            GameObject variant = PrefabUtility.InstantiatePrefab(bulletPrefab) as GameObject;
            
            SpriteRenderer bulletRenderer = variant.GetComponent<SpriteRenderer>();
            if (bulletRenderer != null)
            {
                bulletRenderer.sprite = tankBullet;
            }
            
            PrefabUtility.SaveAsPrefabAsset(variant, variantPath);
            DestroyImmediate(variant);
            Debug.Log($"✓ Created Tank Bullet prefab at {variantPath}");
        }
        
        // 4. Load and update Gem prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        if (gemPrefab != null)
        {
            string variantPath = "Assets/Prefabs/Tank/TankGem.prefab";
            GameObject variant = PrefabUtility.InstantiatePrefab(gemPrefab) as GameObject;
            
            SpriteRenderer gemRenderer = variant.GetComponent<SpriteRenderer>();
            if (gemRenderer != null)
            {
                gemRenderer.sprite = chestGem;
            }
            
            PrefabUtility.SaveAsPrefabAsset(variant, variantPath);
            DestroyImmediate(variant);
            Debug.Log($"✓ Created Tank Gem prefab at {variantPath}");
        }
        
        // 5. Update scene references to use Tank prefabs
        UpdateSceneReferences();
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("========================================");
        Debug.Log("✅ TANK PREFABS CREATED!");
        Debug.Log("========================================");
    }
    
    private static void UpdateSceneReferences()
    {
        // Load Tank prefabs
        GameObject tankBullet = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankBullet.prefab");
        GameObject tankEnemy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankEnemy.prefab");
        GameObject tankGem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankGem.prefab");
        
        // Update Player's AutoAttack to use Tank bullet
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && tankBullet != null)
        {
            AutoAttack autoAttack = player.GetComponent<AutoAttack>();
            if (autoAttack != null)
            {
                SerializedObject so = new SerializedObject(autoAttack);
                so.FindProperty("bulletPrefab").objectReferenceValue = tankBullet;
                so.ApplyModifiedProperties();
                Debug.Log("✓ Updated Player AutoAttack to use Tank bullet");
            }
        }
        
        // Update EnemySpawner to use Tank enemy
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null && tankEnemy != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("enemyPrefab").objectReferenceValue = tankEnemy;
            so.ApplyModifiedProperties();
            Debug.Log("✓ Updated EnemySpawner to use Tank enemy");
        }
        
        // Update Tank Enemy to drop Tank gem
        if (tankEnemy != null && tankGem != null)
        {
            Enemy enemyComponent = tankEnemy.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                SerializedObject so = new SerializedObject(enemyComponent);
                so.FindProperty("gemPrefab").objectReferenceValue = tankGem;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(tankEnemy);
                Debug.Log("✓ Updated Tank Enemy to drop Tank gem");
            }
        }
    }
}
