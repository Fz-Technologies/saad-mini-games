using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Editor script to add RemoveAdsButton component to all "remove ads" buttons in all game scenes
/// </summary>
public class AddRemoveAdsButtonComponent : EditorWindow
{
    private List<string> scenePaths = new List<string>
    {
        "Assets/BrickBreaker.unity",
        "Assets/EndlessRunner.unity",
        "Assets/WordConnectGame.unity",
        "Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity",
        "Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity",
        "Assets/MiniGames/3 survivor games/Scenes of 3 games/Tank Survivor.io.unity",
        "Assets/MiniGames/WordConnectGame/Scenes/GrapplingGame.unity",
        "Assets/MiniGames/Off the balls/Scene off the balss/Off the balls.unity"
    };

    [MenuItem("Tools/Subscription System/Add RemoveAdsButton Components")]
    public static void ShowWindow()
    {
        GetWindow<AddRemoveAdsButtonComponent>("Add Remove Ads Button Components");
    }

    private void OnGUI()
    {
        GUILayout.Label("Add RemoveAdsButton Component to All Games", EditorStyles.boldLabel);
        GUILayout.Space(10);

        GUILayout.Label("This will:", EditorStyles.label);
        GUILayout.Label("1. Open each game scene", EditorStyles.label);
        GUILayout.Label("2. Find all 'remove ads' buttons", EditorStyles.label);
        GUILayout.Label("3. Add RemoveAdsButton component", EditorStyles.label);
        GUILayout.Label("4. Save the scene", EditorStyles.label);
        GUILayout.Space(10);

        GUILayout.Label("Scenes to process:", EditorStyles.boldLabel);
        GUILayout.Label("- BrickBreaker", EditorStyles.label);
        GUILayout.Label("- EndlessRunner", EditorStyles.label);
        GUILayout.Label("- WordConnectGame", EditorStyles.label);
        GUILayout.Label("- GrapplingGame", EditorStyles.label);
        GUILayout.Label("- Survivor.io", EditorStyles.label);
        GUILayout.Label("- Ship Survivor.io", EditorStyles.label);
        GUILayout.Label("- Tank Survivor.io", EditorStyles.label);
        GUILayout.Label("- Off the balls", EditorStyles.label);
        GUILayout.Space(20);

        if (GUILayout.Button("Process All Scenes", GUILayout.Height(40)))
        {
            ProcessAllScenes();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Process Current Scene Only", GUILayout.Height(30)))
        {
            ProcessCurrentScene();
        }
    }

    private void ProcessAllScenes()
    {
        int totalProcessed = 0;
        int totalButtons = 0;

        foreach (string scenePath in scenePaths)
        {
            var result = ProcessScene(scenePath);
            totalProcessed++;
            totalButtons += result;
        }

        EditorUtility.DisplayDialog(
            "Complete",
            $"Processed {totalProcessed} scenes\nAdded RemoveAdsButton to {totalButtons} buttons",
            "OK"
        );

        Debug.Log($"[AddRemoveAdsButtonComponent] ✅ Complete! Processed {totalProcessed} scenes, {totalButtons} buttons");
    }

    private void ProcessCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        int buttonsProcessed = ProcessScene(currentScene.path);

        EditorUtility.DisplayDialog(
            "Complete",
            $"Processed current scene\nAdded RemoveAdsButton to {buttonsProcessed} buttons",
            "OK"
        );

        Debug.Log($"[AddRemoveAdsButtonComponent] ✅ Processed {currentScene.name}: {buttonsProcessed} buttons");
    }

    private int ProcessScene(string scenePath)
    {
        Debug.Log($"[AddRemoveAdsButtonComponent] Processing scene: {scenePath}");

        // Open scene
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        int buttonsProcessed = 0;

        // Find all GameObjects in scene
        GameObject[] allObjects = scene.GetRootGameObjects();

        foreach (GameObject rootObj in allObjects)
        {
            // Search recursively for "remove ads" buttons
            Transform[] allChildren = rootObj.GetComponentsInChildren<Transform>(true);

            foreach (Transform child in allChildren)
            {
                if (child.name.Equals("remove ads", System.StringComparison.OrdinalIgnoreCase))
                {
                    GameObject buttonObj = child.gameObject;

                    // Check if RemoveAdsButton component already exists
                    RemoveAdsButton existingComponent = buttonObj.GetComponent<RemoveAdsButton>();

                    if (existingComponent == null)
                    {
                        // Add RemoveAdsButton component
                        RemoveAdsButton removeAdsButton = buttonObj.AddComponent<RemoveAdsButton>();
                        removeAdsButton.hideForVIP = true;

                        Debug.Log($"[AddRemoveAdsButtonComponent] ✅ Added RemoveAdsButton to: {GetGameObjectPath(buttonObj)}");
                        buttonsProcessed++;
                    }
                    else
                    {
                        Debug.Log($"[AddRemoveAdsButtonComponent] ⚠️ RemoveAdsButton already exists on: {GetGameObjectPath(buttonObj)}");
                    }
                }
            }
        }

        // Save scene
        if (buttonsProcessed > 0)
        {
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AddRemoveAdsButtonComponent] 💾 Saved scene: {scenePath} ({buttonsProcessed} buttons)");
        }

        return buttonsProcessed;
    }

    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform parent = obj.transform.parent;

        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return path;
    }
}
