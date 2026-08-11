using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FixPlayerSpeed
{
    [MenuItem("Tools/Fix Player Speed")]
    public static void Execute()
    {
        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            SerializedObject so = new SerializedObject(player);
            SerializedProperty speedProp = so.FindProperty("moveSpeed");
            if (speedProp != null)
            {
                speedProp.floatValue = 3f;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(player);
                
                Scene activeScene = SceneManager.GetActiveScene();
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(activeScene);
                
                Debug.Log("Player movement speed set to 3");
            }
        }
    }
}
