using UnityEngine;
using UnityEditor;

public class AssignZombieDieSound : MonoBehaviour
{
    [MenuItem("Tools/Assign Zombie Die Sound to Prefab")]
    public static void AssignSound()
    {
        // Load audio clip
        AudioClip zombieDie = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/zombie_die.wav");
        
        if (zombieDie == null)
        {
            Debug.LogError("Failed to load zombie_die.wav from Assets/Audio/");
            return;
        }
        
        // Load Zombie prefab
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        
        if (zombiePrefab == null)
        {
            Debug.LogError("Failed to load Zombie.prefab from Assets/Prefabs/");
            return;
        }
        
        // Get Enemy component
        Enemy enemyComponent = zombiePrefab.GetComponent<Enemy>();
        if (enemyComponent != null)
        {
            SerializedObject so = new SerializedObject(enemyComponent);
            SerializedProperty prop = so.FindProperty("zombieDieSound");
            
            if (prop != null)
            {
                prop.objectReferenceValue = zombieDie;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(zombiePrefab);
                AssetDatabase.SaveAssets();
                Debug.Log("Successfully assigned zombie die sound to Zombie prefab!");
            }
            else
            {
                Debug.LogError("Could not find zombieDieSound property on Enemy component");
            }
        }
        else
        {
            Debug.LogError("Zombie prefab does not have Enemy component");
        }
    }
}
