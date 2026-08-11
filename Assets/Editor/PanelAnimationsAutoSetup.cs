using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Automated setup tool for panel animations
/// Menu: Tools > Setup Panel Animations
/// </summary>
public class PanelAnimationsAutoSetup : EditorWindow
{
    private static string logOutput = "";
    private Vector2 scrollPosition;
    
    [MenuItem("Tools/Setup Panel Animations")]
    public static void ShowWindow()
    {
        GetWindow<PanelAnimationsAutoSetup>("Panel Animations Setup");
    }
    
    void OnGUI()
    {
        GUILayout.Label("Panel Animations Auto Setup", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        EditorGUILayout.HelpBox(
            "This tool will find panels in your scenes and attach animation components automatically.\n\n" +
            "It will:\n" +
            "• Find Level Complete and Game Over panels\n" +
            "• Attach animation components if missing\n" +
            "• Report what it found and did",
            MessageType.Info
        );
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Setup Word Connect Animations", GUILayout.Height(40)))
        {
            SetupWordConnectAnimations();
        }
        
        GUILayout.Space(5);
        
        if (GUILayout.Button("Setup Brick Breaker Animations", GUILayout.Height(40)))
        {
            SetupBrickBreakerAnimations();
        }
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Clear Log", GUILayout.Height(25)))
        {
            logOutput = "";
        }
        
        GUILayout.Space(10);
        GUILayout.Label("Log:", EditorStyles.boldLabel);
        
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(300));
        GUILayout.TextArea(logOutput, GUILayout.ExpandHeight(true));
        GUILayout.EndScrollView();
    }
    
    static void SetupWordConnectAnimations()
    {
        logOutput = "";
        Log("=== Setting up Word Connect Panel Animations ===\n");
        
        // Load the scene
        string scenePath = "Assets/MiniGames/WordConnectGame/Scenes/WordConnectGame.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            Log("ERROR: Could not find WordConnectGame scene at: " + scenePath);
            return;
        }
        
        Log("Opening scene: " + scenePath);
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        // Find panels
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        GameObject levelCompletePanel = null;
        GameObject gameOverPanel = null;
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.scene.name != "WordConnectGame") continue;
            
            string name = obj.name.ToLower();
            if (name.Contains("level") && name.Contains("complete") && name.Contains("panel"))
            {
                levelCompletePanel = obj;
                Log("Found: " + obj.name);
            }
            else if (name.Contains("game") && name.Contains("over") && name.Contains("panel"))
            {
                gameOverPanel = obj;
                Log("Found: " + obj.name);
            }
        }
        
        // Setup Level Complete Panel
        if (levelCompletePanel != null)
        {
            var lcPanelScript = levelCompletePanel.GetComponent<MiniGame_WordConnect.LevelCompletePanel>();
            if (lcPanelScript != null)
            {
                var animComp = levelCompletePanel.GetComponent<MiniGame_WordConnect.LevelCompletePanelAnimations>();
                if (animComp == null)
                {
                    levelCompletePanel.AddComponent<MiniGame_WordConnect.LevelCompletePanelAnimations>();
                    Log("✅ Added LevelCompletePanelAnimations to: " + levelCompletePanel.name);
                }
                else
                {
                    Log("⚠️ LevelCompletePanelAnimations already exists on: " + levelCompletePanel.name);
                }
            }
            else
            {
                Log("❌ Level Complete Panel doesn't have LevelCompletePanel script!");
            }
        }
        else
        {
            Log("❌ Could not find Level Complete Panel!");
        }
        
        // Setup Game Over Panel
        if (gameOverPanel != null)
        {
            var animComp = gameOverPanel.GetComponent<MiniGame_WordConnect.GameOverPanelAnimations>();
            if (animComp == null)
            {
                gameOverPanel.AddComponent<MiniGame_WordConnect.GameOverPanelAnimations>();
                Log("✅ Added GameOverPanelAnimations to: " + gameOverPanel.name);
            }
            else
            {
                Log("⚠️ GameOverPanelAnimations already exists on: " + gameOverPanel.name);
            }
        }
        else
        {
            Log("❌ Could not find Game Over Panel!");
        }
        
        // Save scene
        EditorSceneManager.SaveOpenScenes();
        Log("\n=== Setup Complete! ===");
        Log("Scene saved. Play the game to test animations.");
    }
    
    static void SetupBrickBreakerAnimations()
    {
        logOutput = "";
        Log("=== Setting up Brick Breaker Panel Animations ===\n");
        
        // Load the scene
        string scenePath = "Assets/MiniGames/brick breaker/Scene of brick breaker/BrickBreaker.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            Log("ERROR: Could not find BrickBreaker scene at: " + scenePath);
            return;
        }
        
        Log("Opening scene: " + scenePath);
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        // Find panels
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        GameObject waveCompletePanel = null;
        GameObject gameOverPanel = null;
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.scene.name != "BrickBreaker") continue;
            
            string name = obj.name.ToLower();
            if (name.Contains("wave") && name.Contains("complete") && name.Contains("panel"))
            {
                waveCompletePanel = obj;
                Log("Found: " + obj.name);
            }
            else if (name.Contains("game") && name.Contains("over") && name.Contains("panel"))
            {
                gameOverPanel = obj;
                Log("Found: " + obj.name);
            }
        }
        
        // Setup Wave Complete Panel
        if (waveCompletePanel != null)
        {
            var wcPanelScript = waveCompletePanel.GetComponent<MiniGame_BrickBreaker.WaveCompletePanel>();
            if (wcPanelScript != null)
            {
                var animComp = waveCompletePanel.GetComponent<MiniGame_BrickBreaker.WaveCompletePanelAnimations>();
                if (animComp == null)
                {
                    waveCompletePanel.AddComponent<MiniGame_BrickBreaker.WaveCompletePanelAnimations>();
                    Log("✅ Added WaveCompletePanelAnimations to: " + waveCompletePanel.name);
                }
                else
                {
                    Log("⚠️ WaveCompletePanelAnimations already exists on: " + waveCompletePanel.name);
                }
            }
            else
            {
                Log("❌ Wave Complete Panel doesn't have WaveCompletePanel script!");
            }
        }
        else
        {
            Log("❌ Could not find Wave Complete Panel!");
        }
        
        // Setup Game Over Panel
        if (gameOverPanel != null)
        {
            var animComp = gameOverPanel.GetComponent<MiniGame_BrickBreaker.GameOverPanelAnimations>();
            if (animComp == null)
            {
                gameOverPanel.AddComponent<MiniGame_BrickBreaker.GameOverPanelAnimations>();
                Log("✅ Added GameOverPanelAnimations to: " + gameOverPanel.name);
            }
            else
            {
                Log("⚠️ GameOverPanelAnimations already exists on: " + gameOverPanel.name);
            }
        }
        else
        {
            Log("❌ Could not find Game Over Panel!");
        }
        
        // Save scene
        EditorSceneManager.SaveOpenScenes();
        Log("\n=== Setup Complete! ===");
        Log("Scene saved. Play the game to test animations.");
    }
    
    static void Log(string message)
    {
        logOutput += message + "\n";
        Debug.Log(message);
    }
}
