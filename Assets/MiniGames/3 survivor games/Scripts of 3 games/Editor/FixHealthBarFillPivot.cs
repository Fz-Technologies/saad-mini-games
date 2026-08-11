using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarFillPivot
{
    [MenuItem("Tools/Fix Health Bar Fill Pivot")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Fill Pivot ===");
        
        // Find fill object
        GameObject fillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        if (fillObj == null)
        {
            Debug.LogError("Fill object not found!");
            return;
        }
        
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        
        // The key fix: Change pivot from center (0.5, 0.5) to left edge (0, 0.5)
        // This makes the fill shrink from right to left instead of from center
        fillRect.pivot = new Vector2(0f, 0.5f);
        
        // Adjust anchored position since we changed the pivot
        // With left pivot, position should be at x=0
        fillRect.anchoredPosition = new Vector2(0f, 0f);
        
        Debug.Log("Changed fill pivot to left edge (0, 0.5)");
        Debug.Log("Fill will now shrink from right to left");
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Fill Pivot Fixed ===");
        Debug.Log("The fill should now properly go to zero!");
    }
}
