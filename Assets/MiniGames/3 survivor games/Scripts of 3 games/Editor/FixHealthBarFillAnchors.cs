using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarFillAnchors
{
    [MenuItem("Tools/Fix Health Bar Fill Anchors")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Fill Anchors ===");
        
        // Find fill object
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        if (fillObj == null)
        {
            fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill Area/Fill");
        }
        
        if (fillObj == null)
        {
            Debug.LogError("Fill object not found!");
            return;
        }
        
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        if (fillRect == null)
        {
            Debug.LogError("Fill RectTransform not found!");
            return;
        }
        
        // Set anchors to stretch (fill parent)
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        
        // Set offsets to zero (no padding)
        fillRect.offsetMin = Vector2.zero; // Left and Bottom
        fillRect.offsetMax = Vector2.zero; // Right and Top
        
        // This is equivalent to:
        // fillRect.sizeDelta = Vector2.zero;
        // fillRect.anchoredPosition = Vector2.zero;
        
        Debug.Log($"Fill anchors set to stretch: anchorMin={fillRect.anchorMin}, anchorMax={fillRect.anchorMax}");
        Debug.Log($"Fill offsets: offsetMin={fillRect.offsetMin}, offsetMax={fillRect.offsetMax}");
        
        // Also fix the background
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            if (bgRect != null)
            {
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
                Debug.Log("Background anchors also set to stretch");
            }
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Fill Anchors Fixed ===");
        Debug.Log("The fill should now properly scale with the slider!");
    }
}
