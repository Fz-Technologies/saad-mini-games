using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FixCanvasRenderMode
{
    [MenuItem("Tools/Fix Canvas Render Mode")]
    public static void Execute()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            EditorUtility.SetDirty(canvas);
            
            Scene activeScene = SceneManager.GetActiveScene();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(activeScene);
            
            Debug.Log("Canvas render mode set to ScreenSpaceOverlay!");
        }
        else
        {
            Debug.LogError("Canvas not found!");
        }
    }
}
