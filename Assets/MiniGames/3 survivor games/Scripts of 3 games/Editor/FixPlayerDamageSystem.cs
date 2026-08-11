using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixPlayerDamageSystem : MonoBehaviour
{
    [MenuItem("Tools/Fix Player Damage System")]
    static void Fix()
    {
        Debug.Log("=== Fixing Player Damage System ===");
        
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }
        
        // Get PlayerHealth component
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth component not found on player!");
            return;
        }
        
        // Find health bar
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        if (healthBarObj == null)
        {
            Debug.LogError("PlayerHealthBar not found!");
            return;
        }
        
        Slider healthBar = healthBarObj.GetComponent<Slider>();
        if (healthBar == null)
        {
            Debug.LogError("Slider component not found on health bar!");
            return;
        }
        
        // Find fill image
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area/Fill");
        if (fillObj == null)
        {
            Debug.LogError("Fill image not found!");
            return;
        }
        
        Image fillImage = fillObj.GetComponent<Image>();
        if (fillImage == null)
        {
            Debug.LogError("Image component not found on fill!");
            return;
        }
        
        // Use reflection to set the private fields
        var healthBarField = typeof(PlayerHealth).GetField("healthBar", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var healthBarFillField = typeof(PlayerHealth).GetField("healthBarFill", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (healthBarField != null)
        {
            healthBarField.SetValue(playerHealth, healthBar);
            Debug.Log("✓ Health bar reference set");
        }
        
        if (healthBarFillField != null)
        {
            healthBarFillField.SetValue(playerHealth, fillImage);
            Debug.Log("✓ Health bar fill reference set");
        }
        
        // Mark as dirty to save changes
        EditorUtility.SetDirty(player);
        
        // Verify zombie prefab has Enemy tag
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        if (zombiePrefab != null)
        {
            if (zombiePrefab.tag == "Enemy")
            {
                Debug.Log("✓ Zombie prefab has Enemy tag");
            }
            else
            {
                Debug.LogWarning("Zombie prefab does NOT have Enemy tag!");
            }
        }
        
        Debug.Log("=== Player Damage System Fixed ===");
        Debug.Log("Now test in Play mode - zombies should damage the player when they get close!");
    }
}
