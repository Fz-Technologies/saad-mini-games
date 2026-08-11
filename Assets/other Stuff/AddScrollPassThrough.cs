using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;

/// <summary>
/// Editor script to add PassScrollToParent component to all game icons
/// </summary>
public class AddScrollPassThrough : MonoBehaviour
{
    [MenuItem("Tools/Add Scroll Pass Through to Game Icons")]
    public static void AddScrollPassThroughComponents()
    {
        // Find all Button components in the scene
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        
        int count = 0;
        foreach (Button button in allButtons)
        {
            // Check if it's a game icon (inside ScrollView/Content)
            if (button.transform.parent != null && 
                button.transform.parent.name == "Content" &&
                button.transform.parent.parent != null &&
                button.transform.parent.parent.name == "ScrollView")
            {
                // Add PassScrollToParent if it doesn't have one
                if (button.GetComponent<PassScrollToParent>() == null)
                {
                    button.gameObject.AddComponent<PassScrollToParent>();
                    count++;
                    Debug.Log($"Added PassScrollToParent to: {button.gameObject.name}");
                }
            }
        }
        
        Debug.Log($"✅ Added PassScrollToParent to {count} game icon(s)");
        
        // Mark scene as dirty to save changes
        if (count > 0)
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
            );
        }
    }
}
#endif
