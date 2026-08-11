using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarReferences
{
    [MenuItem("Tools/Fix Health Bar References")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar References ===");
        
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
        
        // Find health bar
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        if (healthBarObj == null)
        {
            Debug.LogError("Health bar not found!");
            return;
        }
        
        Slider slider = healthBarObj.GetComponent<Slider>();
        if (slider == null)
        {
            Debug.LogError("Slider component not found!");
            return;
        }
        
        // Find fill image - try both possible paths
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area/Fill");
        if (fillObj == null)
        {
            fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        }
        
        Image fillImage = null;
        RectTransform fillRect = null;
        if (fillObj != null)
        {
            fillImage = fillObj.GetComponent<Image>();
            fillRect = fillObj.GetComponent<RectTransform>();
            Debug.Log($"Found fill image at: {fillObj.name}");
        }
        else
        {
            Debug.LogWarning("Fill image not found!");
        }
        
        // Set the slider's fillRect reference
        if (fillRect != null)
        {
            slider.fillRect = fillRect;
            Debug.Log("Connected slider fillRect reference");
        }
        
        // Use reflection to set the private fields
        var healthBarField = typeof(PlayerHealth).GetField("healthBar", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (healthBarField != null)
        {
            healthBarField.SetValue(playerHealth, slider);
            Debug.Log("Connected healthBar slider reference");
        }
        
        var fillField = typeof(PlayerHealth).GetField("healthBarFill", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (fillField != null && fillImage != null)
        {
            fillField.SetValue(playerHealth, fillImage);
            Debug.Log("Connected healthBarFill image reference");
        }
        
        // Set initial slider value to 1 (full health)
        slider.value = 1f;
        if (fillImage != null)
        {
            fillImage.color = Color.green;
        }
        
        // Mark player as dirty
        EditorUtility.SetDirty(playerHealth);
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar References Fixed ===");
        Debug.Log("Health bar should now update when player takes damage!");
    }
}
