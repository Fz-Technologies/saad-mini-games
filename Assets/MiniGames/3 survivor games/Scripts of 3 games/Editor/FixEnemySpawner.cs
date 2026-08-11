using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FixEnemySpawner
{
    [MenuItem("Tools/Fix Enemy Spawner Settings")]
    public static void Execute()
    {
        // Find the EnemySpawner in the scene
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        
        if (spawner == null)
        {
            Debug.LogError("EnemySpawner not found in scene!");
            return;
        }
        
        // Use SerializedObject to modify the spawner settings
        SerializedObject serializedSpawner = new SerializedObject(spawner);
        
        // Update spawn distance
        SerializedProperty spawnDistance = serializedSpawner.FindProperty("spawnDistance");
        if (spawnDistance != null)
        {
            spawnDistance.floatValue = 1.5f;
            Debug.Log($"Set spawnDistance to 1.5");
        }
        
        // Update initial spawn interval
        SerializedProperty initialSpawnInterval = serializedSpawner.FindProperty("initialSpawnInterval");
        if (initialSpawnInterval != null)
        {
            initialSpawnInterval.floatValue = 0.5f;
            Debug.Log($"Set initialSpawnInterval to 0.5");
        }
        
        // Update min spawn interval
        SerializedProperty minSpawnInterval = serializedSpawner.FindProperty("minSpawnInterval");
        if (minSpawnInterval != null)
        {
            minSpawnInterval.floatValue = 0.2f;
            Debug.Log($"Set minSpawnInterval to 0.2");
        }
        
        // Update initial enemies per spawn
        SerializedProperty initialEnemiesPerSpawn = serializedSpawner.FindProperty("initialEnemiesPerSpawn");
        if (initialEnemiesPerSpawn != null)
        {
            initialEnemiesPerSpawn.intValue = 5;
            Debug.Log($"Set initialEnemiesPerSpawn to 5");
        }
        
        // Update max enemies per spawn
        SerializedProperty maxEnemiesPerSpawn = serializedSpawner.FindProperty("maxEnemiesPerSpawn");
        if (maxEnemiesPerSpawn != null)
        {
            maxEnemiesPerSpawn.intValue = 15;
            Debug.Log($"Set maxEnemiesPerSpawn to 15");
        }
        
        serializedSpawner.ApplyModifiedProperties();
        EditorUtility.SetDirty(spawner);
        
        // Save the scene
        Scene activeScene = SceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(activeScene);
        
        Debug.Log("EnemySpawner settings fixed and scene saved!");
    }
}
