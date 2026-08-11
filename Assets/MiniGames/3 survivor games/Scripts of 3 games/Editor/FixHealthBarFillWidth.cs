using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarFillWidth
{
    [MenuItem("Tools/Fix Health Bar Fill Width")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Fill Width ===");
        
        // Find health bar container
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        if (healthBarObj == null)
        {
            Debug.LogError("Health bar not found!");
            return;
        }
        
        RectTransform healthBarRect = healthBarObj.GetComponent<RectTransform>();
        float healthBarWidth = healthBarRect.sizeDelta.x;
        float healthBarHeight = healthBarRect.sizeDelta.y;
        
        Debug.Log($"Health bar size: {healthBarWidth}x{healthBarHeight}");
        
        // Find fill object
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        if (fillObj == null)
        {
            Debug.LogError("Fill object not found!");
            return;
        }
        
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        
        // The Slider controls the fill by changing anchorMax.x from 0 to 1
        // So we need to set the fill to stretch from left (0) to right (1)
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchoredPosition = Vector2.zero;
        fillRect.pivot = new Vector2(0.5f, 0.5f);
        
        Debug.Log("Set fill to stretch horizontally with slider");
        
        // Also fix background to match
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            bgRect.anchoredPosition = Vector2.zero;
            Debug.Log("Background also set to stretch");
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Fill Width Fixed ===");
        Debug.Log("The fill should now properly fill the entire health bar!");
    }
}
