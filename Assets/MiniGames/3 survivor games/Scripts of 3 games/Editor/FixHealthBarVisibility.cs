using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarVisibility
{
    [MenuItem("Tools/Fix Health Bar Visibility")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Visibility ===");
        
        // Find health bar
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        if (healthBarObj == null)
        {
            Debug.LogError("Health bar not found!");
            return;
        }
        
        // Find background
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            Image bgImage = bgObj.GetComponent<Image>();
            if (bgImage != null)
            {
                bgImage.color = new Color(0.2f, 0.2f, 0.2f, 1f); // Dark gray
                Debug.Log("Set background color");
            }
        }
        
        // Find fill
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area/Fill");
        if (fillObj != null)
        {
            Image fillImage = fillObj.GetComponent<Image>();
            if (fillImage != null)
            {
                fillImage.type = Image.Type.Simple;
                fillImage.color = Color.green;
                Debug.Log("Set fill color to green");
            }
        }
        
        // Ensure health bar is active
        healthBarObj.SetActive(true);
        
        Debug.Log("=== Health Bar Fixed ===");
        Debug.Log("The health bar should now be visible below the player!");
    }
}
