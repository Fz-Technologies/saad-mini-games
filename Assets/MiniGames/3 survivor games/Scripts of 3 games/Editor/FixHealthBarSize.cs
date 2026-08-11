using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarSize
{
    [MenuItem("Tools/Fix Health Bar Size")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Size ===");
        
        // Find health bar
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        if (healthBarObj == null)
        {
            Debug.LogError("Health bar not found!");
            return;
        }
        
        RectTransform rect = healthBarObj.GetComponent<RectTransform>();
        if (rect == null)
        {
            Debug.LogError("RectTransform not found!");
            return;
        }
        
        // Set the size to a smaller value
        rect.sizeDelta = new Vector2(50f, 6f); // Width x Height (reduced from 100x12)
        
        // Make sure anchors are set correctly for screen space positioning
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        
        Debug.Log($"Health bar size set to: {rect.sizeDelta}");
        
        // Also fix the background and fill sizes
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            if (bgRect != null)
            {
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.sizeDelta = Vector2.zero;
                bgRect.anchoredPosition = Vector2.zero;
                Debug.Log("Background stretched to fill container");
            }
        }
        
        GameObject fillAreaObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area");
        if (fillAreaObj != null)
        {
            RectTransform fillAreaRect = fillAreaObj.GetComponent<RectTransform>();
            if (fillAreaRect != null)
            {
                fillAreaRect.anchorMin = Vector2.zero;
                fillAreaRect.anchorMax = Vector2.one;
                fillAreaRect.sizeDelta = Vector2.zero;
                fillAreaRect.anchoredPosition = Vector2.zero;
                Debug.Log("Fill area stretched to fill container");
            }
        }
        
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area/Fill");
        if (fillObj != null)
        {
            RectTransform fillRect = fillObj.GetComponent<RectTransform>();
            if (fillRect != null)
            {
                fillRect.anchorMin = Vector2.zero;
                fillRect.anchorMax = Vector2.one;
                fillRect.sizeDelta = Vector2.zero;
                fillRect.anchoredPosition = Vector2.zero;
                Debug.Log("Fill stretched to fill container");
            }
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Size Fixed ===");
        Debug.Log("The health bar should now be smaller (50x6 pixels)");
    }
}
