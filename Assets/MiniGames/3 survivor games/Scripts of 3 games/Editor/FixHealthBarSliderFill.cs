using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarSliderFill
{
    [MenuItem("Tools/Fix Health Bar Slider Fill")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Slider Fill ===");
        
        // Find fill object
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        if (fillObj == null)
        {
            Debug.LogError("Fill object not found!");
            return;
        }
        
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        
        // For a slider to work properly, the fill needs:
        // - anchorMin at (0, 0) - left bottom corner
        // - anchorMax at (0, 1) - left top corner (NOT right side!)
        // - The slider will then animate anchorMax.x from 0 to 1
        
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(0f, 1f); // Key: anchorMax.x should be 0, not 1
        fillRect.pivot = new Vector2(0.5f, 0.5f);
        fillRect.sizeDelta = new Vector2(10f, 0f); // Small default width, height stretches
        fillRect.anchoredPosition = new Vector2(5f, 0f); // Offset by half width due to center pivot
        
        Debug.Log("Set fill anchors for slider control: anchorMin=(0,0), anchorMax=(0,1)");
        
        // Also fix background to stretch fully
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            bgRect.anchoredPosition = Vector2.zero;
            bgRect.pivot = new Vector2(0.5f, 0.5f);
            Debug.Log("Background set to stretch fully");
        }
        
        // Verify slider settings
        GameObject healthBarObj = GameObject.Find("Canvas/PlayerHealthBar");
        Slider slider = healthBarObj.GetComponent<Slider>();
        if (slider != null)
        {
            slider.fillRect = fillRect;
            slider.value = 1f; // Start at full health
            Debug.Log($"Slider configured: fillRect connected, value={slider.value}");
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Slider Fill Fixed ===");
        Debug.Log("The fill should now properly animate from 0% to 100%!");
    }
}
