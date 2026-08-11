using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SaveSceneHelper
{
    public static void Execute()
    {
        // Save the currently active scene
        var activeScene = EditorSceneManager.GetActiveScene();
        if (activeScene != null && activeScene.isDirty)
        {
            EditorSceneManager.SaveScene(activeScene);
            Debug.Log("Scene saved: " + activeScene.path);
        }
        else
        {
            Debug.Log("Scene is already saved or no active scene");
        }
    }
}
