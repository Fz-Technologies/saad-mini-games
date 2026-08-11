using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class CreateLoaderScene
{
    [MenuItem("Tools/Create Loader Scene")]
    public static void Execute()
    {
        // Create a new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        
        // Create a GameObject with InitialLoader script
        GameObject loaderObject = new GameObject("InitialLoader");
        loaderObject.AddComponent<InitialLoader>();
        
        // Set a black background camera
        GameObject cameraObj = new GameObject("Camera");
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        
        // Save the scene
        string scenePath = "Assets/LoaderScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log($"Loader scene created at: {scenePath}");
        Debug.Log("IMPORTANT: Now go to File > Build Settings and move LoaderScene to index 0!");
    }
}
