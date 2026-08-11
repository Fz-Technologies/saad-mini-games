using UnityEngine;
using UnityEditor;

public class AssignSoundEffects : MonoBehaviour
{
    [MenuItem("Tools/Assign Sound Effects")]
    public static void AssignSounds()
    {
        // Load audio clips
        AudioClip gunShoot = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/gun_shoot.wav");
        AudioClip scattershot = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/scattershot.wav");
        AudioClip zombieDie = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/zombie_die.wav");
        
        if (gunShoot == null || scattershot == null || zombieDie == null)
        {
            Debug.LogError("Failed to load audio clips! Make sure they exist in Assets/Audio/");
            return;
        }
        
        // Find Player in scene
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            AutoAttack autoAttack = player.GetComponent<AutoAttack>();
            if (autoAttack != null)
            {
                SerializedObject so = new SerializedObject(autoAttack);
                so.FindProperty("gunShootSound").objectReferenceValue = gunShoot;
                so.FindProperty("scattershotSound").objectReferenceValue = scattershot;
                so.ApplyModifiedProperties();
                Debug.Log("Assigned gun shoot and scattershot sounds to Player");
            }
        }
        
        // Find all enemies in scene
        Enemy[] enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            SerializedObject so = new SerializedObject(enemy);
            so.FindProperty("zombieDieSound").objectReferenceValue = zombieDie;
            so.ApplyModifiedProperties();
        }
        Debug.Log($"Assigned zombie die sound to {enemies.Length} enemies");
        
        // Also update Enemy prefab if it exists
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab Enemy");
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
            {
                Enemy enemyComponent = prefab.GetComponent<Enemy>();
                if (enemyComponent != null)
                {
                    SerializedObject so = new SerializedObject(enemyComponent);
                    so.FindProperty("zombieDieSound").objectReferenceValue = zombieDie;
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(prefab);
                    Debug.Log($"Assigned zombie die sound to prefab: {path}");
                }
            }
        }
        
        AssetDatabase.SaveAssets();
        Debug.Log("Sound effects assignment complete!");
    }
}
