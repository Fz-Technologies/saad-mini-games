using UnityEngine;
using UnityEditor;

public class FixTankSceneIssues : MonoBehaviour
{
    [MenuItem("Tools/Fix Tank Scene Issues")]
    public static void FixIssues()
    {
        // 1. Disable player animator (tank doesn't need walking animation)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Animator animator = player.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = false;
                Debug.Log("✓ Disabled Player Animator");
            }
            
            // Ensure sprite is set
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Sprite tankSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/TANK.png");
                if (tankSprite != null)
                {
                    sr.sprite = tankSprite;
                    Debug.Log("✓ Set Player sprite to Tank");
                }
            }
        }
        
        // 2. Update TankEnemy prefab with wrecked jeep death sprite
        GameObject tankEnemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankEnemy.prefab");
        if (tankEnemyPrefab != null)
        {
            Enemy enemy = tankEnemyPrefab.GetComponent<Enemy>();
            if (enemy != null)
            {
                // Disable animator on enemy too
                Animator enemyAnimator = tankEnemyPrefab.GetComponent<Animator>();
                if (enemyAnimator != null)
                {
                    enemyAnimator.enabled = false;
                }
                
                SerializedObject so = new SerializedObject(enemy);
                
                // Set jeep sprite
                SpriteRenderer enemySr = tankEnemyPrefab.GetComponent<SpriteRenderer>();
                if (enemySr != null)
                {
                    Sprite jeepSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/JEEP.png");
                    if (jeepSprite != null)
                    {
                        enemySr.sprite = jeepSprite;
                    }
                }
                
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(tankEnemyPrefab);
                Debug.Log("✓ Updated TankEnemy prefab");
            }
        }
        
        // 3. Add wrecked jeep sprite to Resources for death animation
        Sprite wreckedJeep = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/WRACKED JEEP.png");
        if (wreckedJeep != null)
        {
            // Copy to Resources folder so Enemy.cs can load it
            string resourcesPath = "Assets/Resources/wracked jeep.png";
            string sourcePath = "Assets/TANK Survivor.io ui/WRACKED JEEP.png";
            
            if (!AssetDatabase.LoadAssetAtPath<Sprite>(resourcesPath))
            {
                AssetDatabase.CopyAsset(sourcePath, resourcesPath);
                AssetDatabase.Refresh();
                Debug.Log("✓ Copied wrecked jeep to Resources folder");
            }
        }
        
        // 4. Verify EnemySpawner is using TankEnemy
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            SerializedProperty enemyPrefabProp = so.FindProperty("enemyPrefab");
            
            if (enemyPrefabProp.objectReferenceValue == null || 
                !enemyPrefabProp.objectReferenceValue.name.Contains("Tank"))
            {
                GameObject tankEnemy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankEnemy.prefab");
                if (tankEnemy != null)
                {
                    enemyPrefabProp.objectReferenceValue = tankEnemy;
                    so.ApplyModifiedProperties();
                    Debug.Log("✓ Fixed EnemySpawner to use TankEnemy");
                }
            }
            else
            {
                Debug.Log("✓ EnemySpawner already using TankEnemy");
            }
        }
        
        AssetDatabase.SaveAssets();
        
        Debug.Log("========================================");
        Debug.Log("✅ TANK SCENE ISSUES FIXED!");
        Debug.Log("========================================");
    }
}
