using UnityEngine;
using UnityEditor;

public class TestDamageSystem : MonoBehaviour
{
    [MenuItem("Tools/Test Damage System")]
    static void Test()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Enter Play mode first to test the damage system!");
            return;
        }
        
        Debug.Log("=== Testing Damage System ===");
        
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }
        
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth component not found!");
            return;
        }
        
        Debug.Log($"Player current HP: {playerHealth.GetCurrentHealth()}/{playerHealth.GetMaxHealth()}");
        
        // Find all enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Debug.Log($"Found {enemies.Length} enemies in scene");
        
        int nearbyEnemies = 0;
        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(player.transform.position, enemy.transform.position);
            if (distance < 0.3f)
            {
                nearbyEnemies++;
                Debug.Log($"Enemy at distance {distance:F3} (within damage range)");
            }
        }
        
        if (nearbyEnemies > 0)
        {
            Debug.Log($"<color=yellow>{nearbyEnemies} enemies are close enough to damage player!</color>");
        }
        else
        {
            Debug.Log("No enemies close enough to damage player");
        }
        
        Debug.Log("=== Test Complete ===");
    }
}
