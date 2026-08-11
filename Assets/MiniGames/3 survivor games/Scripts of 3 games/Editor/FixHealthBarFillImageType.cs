using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class FixHealthBarFillImageType
{
    [MenuItem("Tools/Fix Health Bar Fill Image Type")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Health Bar Fill Image Type ===");
        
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
        
        Image fillImage = fillObj.GetComponent<Image>();
        if (fillImage == null)
        {
            Debug.LogError("Fill Image component not found!");
            return;
        }
        
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        
        // Change image type from Filled to Simple
        fillImage.type = Image.Type.Simple;
        fillImage.preserveAspect = false;
        
        Debug.Log($"Changed fill image type to Simple");
        
        // Set proper anchors for slider fill (stretch horizontally, centered vertically)
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        
        Debug.Log("Set fill to stretch to parent size");
        
        // Get the native size of the sprite
        if (fillImage.sprite != null)
        {
            float nativeWidth = fillImage.sprite.rect.width;
            float nativeHeight = fillImage.sprite.rect.height;
            Debug.Log($"Fill sprite native size: {nativeWidth}x{nativeHeight}");
        }
        
        // Also check the background
        GameObject bgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (bgObj != null)
        {
            Image bgImage = bgObj.GetComponent<Image>();
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            
            if (bgImage != null)
            {
                bgImage.type = Image.Type.Simple;
                bgImage.preserveAspect = false;
                Debug.Log("Changed background image type to Simple");
            }
            
            if (bgRect != null)
            {
                bgRect.anchorMin = Vector2.zero;
                bgRect.anchorMax = Vector2.one;
                bgRect.offsetMin = Vector2.zero;
                bgRect.offsetMax = Vector2.zero;
                Debug.Log("Set background to stretch to parent size");
            }
        }
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("=== Health Bar Fill Image Type Fixed ===");
        Debug.Log("The fill and background should now maintain their size when playing!");
    }
}
