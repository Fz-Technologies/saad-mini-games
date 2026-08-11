using UnityEngine;
using UnityEditor;

public class SetupEnemyDeathSprites : EditorWindow
{
    [MenuItem("Tools/Setup Enemy Death Sprites")]
    public static void Setup()
    {
        // Setup TankEnemy prefab
        GameObject tankEnemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankEnemy.prefab");
        if (tankEnemyPrefab != null)
        {
            GameObject instance = PrefabUtility.LoadPrefabContents("Assets/Prefabs/Tank/TankEnemy.prefab");
            Enemy enemy = instance.GetComponent<Enemy>();
            if (enemy != null)
            {
                Sprite wrackedJeep = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/WRACKED JEEP.png");
                if (wrackedJeep != null)
                {
                    SerializedObject so = new SerializedObject(enemy);
                    so.FindProperty("deathSprite").objectReferenceValue = wrackedJeep;
                    so.ApplyModifiedProperties();
                    Debug.Log("Assigned wrecked jeep sprite to TankEnemy prefab");
                }
            }
            PrefabUtility.SaveAsPrefabAsset(instance, "Assets/Prefabs/Tank/TankEnemy.prefab");
            PrefabUtility.UnloadPrefabContents(instance);
        }
        
        // Setup Zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            GameObject instance = PrefabUtility.LoadPrefabContents("Assets/Prefabs/Zombie.prefab");
            Enemy enemy = instance.GetComponent<Enemy>();
            if (enemy != null)
            {
                Sprite zombieDie = Resources.Load<Sprite>("zombie die");
                if (zombieDie != null)
                {
                    SerializedObject so = new SerializedObject(enemy);
                    so.FindProperty("deathSprite").objectReferenceValue = zombieDie;
                    so.ApplyModifiedProperties();
                    Debug.Log("Assigned zombie die sprite to Zombie prefab");
                }
            }
            PrefabUtility.SaveAsPrefabAsset(instance, "Assets/Prefabs/Zombie.prefab");
            PrefabUtility.UnloadPrefabContents(instance);
        }
        
        Debug.Log("Enemy death sprites setup complete!");
    }
}
