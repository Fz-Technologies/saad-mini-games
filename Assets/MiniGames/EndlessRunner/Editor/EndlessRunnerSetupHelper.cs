using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor helper tool to automate some setup tasks for the Endless Runner game
/// Access via: Tools > Endless Runner > Setup Helper
/// </summary>
public class EndlessRunnerSetupHelper : EditorWindow
{
    [MenuItem("Tools/Endless Runner/Setup Helper")]
    public static void ShowWindow()
    {
        GetWindow<EndlessRunnerSetupHelper>("Endless Runner Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Endless Runner Setup Helper", EditorStyles.boldLabel);
        GUILayout.Space(10);

        GUILayout.Label("Quick Setup Actions:", EditorStyles.boldLabel);
        GUILayout.Space(5);

        if (GUILayout.Button("Create Tags and Layers", GUILayout.Height(30)))
        {
            CreateTagsAndLayers();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("Setup Camera for 2D", GUILayout.Height(30)))
        {
            SetupCamera();
        }

        GUILayout.Space(5);

        if (GUILayout.Button("Create Folder Structure", GUILayout.Height(30)))
        {
            CreateFolderStructure();
        }

        GUILayout.Space(20);

        GUILayout.Label("Documentation:", EditorStyles.boldLabel);
        GUILayout.Space(5);

        if (GUILayout.Button("Open Setup Guide", GUILayout.Height(25)))
        {
            OpenSetupGuide();
        }

        if (GUILayout.Button("Open Inspector Values Reference", GUILayout.Height(25)))
        {
            OpenInspectorReference();
        }

        if (GUILayout.Button("Open Testing Checklist", GUILayout.Height(25)))
        {
            OpenTestingChecklist();
        }

        GUILayout.Space(20);

        EditorGUILayout.HelpBox(
            "Use these tools to speed up initial setup. " +
            "Always refer to SETUP_GUIDE.md for complete instructions.",
            MessageType.Info
        );
    }

    private void CreateTagsAndLayers()
    {
        // Add tags
        AddTag("Player");
        AddTag("Ground");
        AddTag("Obstacle");
        AddTag("Coin");

        // Add layers
        AddLayer("Ground", 6);
        AddLayer("Obstacle", 7);
        AddLayer("Coin", 8);

        Debug.Log("✓ Tags and Layers created successfully!");
        EditorUtility.DisplayDialog("Success", "Tags and Layers have been created!", "OK");
    }

    private void AddTag(string tag)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]
        );
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        // Check if tag already exists
        bool found = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals(tag))
            {
                found = true;
                break;
            }
        }

        // Add tag if it doesn't exist
        if (!found)
        {
            tagsProp.InsertArrayElementAtIndex(0);
            SerializedProperty n = tagsProp.GetArrayElementAtIndex(0);
            n.stringValue = tag;
            tagManager.ApplyModifiedProperties();
            Debug.Log($"Added tag: {tag}");
        }
    }

    private void AddLayer(string layerName, int layerIndex)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]
        );
        SerializedProperty layers = tagManager.FindProperty("layers");

        if (layerIndex >= 0 && layerIndex < layers.arraySize)
        {
            SerializedProperty layerSP = layers.GetArrayElementAtIndex(layerIndex);
            if (string.IsNullOrEmpty(layerSP.stringValue))
            {
                layerSP.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                Debug.Log($"Added layer: {layerName} at index {layerIndex}");
            }
            else if (layerSP.stringValue != layerName)
            {
                Debug.LogWarning($"Layer {layerIndex} already contains: {layerSP.stringValue}");
            }
        }
    }

    private void SetupCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 2, -10);
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 5;
            mainCamera.backgroundColor = new Color(135f / 255f, 206f / 255f, 235f / 255f, 1f);

            Debug.Log("✓ Camera configured for 2D endless runner!");
            EditorUtility.DisplayDialog("Success", "Main Camera has been configured!", "OK");
        }
        else
        {
            Debug.LogError("No Main Camera found in scene!");
            EditorUtility.DisplayDialog("Error", "No Main Camera found in scene!", "OK");
        }
    }

    private void CreateFolderStructure()
    {
        string[] folders = new string[]
        {
            "Assets/Scripts",
            "Assets/Prefabs",
            "Assets/Scenes",
            "Assets/Sprites",
            "Assets/Audio",
            "Assets/Animations",
            "Assets/Materials"
        };

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                string parentFolder = System.IO.Path.GetDirectoryName(folder).Replace("\\", "/");
                string newFolder = System.IO.Path.GetFileName(folder);
                AssetDatabase.CreateFolder(parentFolder, newFolder);
                Debug.Log($"Created folder: {folder}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("✓ Folder structure created!");
        EditorUtility.DisplayDialog("Success", "Folder structure has been created!", "OK");
    }

    private void OpenSetupGuide()
    {
        string path = "Assets/SETUP_GUIDE.md";
        if (System.IO.File.Exists(path))
        {
            System.Diagnostics.Process.Start(path);
        }
        else
        {
            EditorUtility.DisplayDialog("File Not Found", "SETUP_GUIDE.md not found in Assets folder!", "OK");
        }
    }

    private void OpenInspectorReference()
    {
        string path = "Assets/INSPECTOR_VALUES_REFERENCE.md";
        if (System.IO.File.Exists(path))
        {
            System.Diagnostics.Process.Start(path);
        }
        else
        {
            EditorUtility.DisplayDialog("File Not Found", "INSPECTOR_VALUES_REFERENCE.md not found!", "OK");
        }
    }

    private void OpenTestingChecklist()
    {
        string path = "Assets/TESTING_CHECKLIST.md";
        if (System.IO.File.Exists(path))
        {
            System.Diagnostics.Process.Start(path);
        }
        else
        {
            EditorUtility.DisplayDialog("File Not Found", "TESTING_CHECKLIST.md not found!", "OK");
        }
    }
}
