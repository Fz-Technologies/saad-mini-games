using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor script to attach panel animation components to game over panels across all games
/// </summary>
public class AttachPanelAnimations : EditorWindow
{
    [MenuItem("Tools/Attach Panel Animations to All Games")]
    public static void AttachAllPanelAnimations()
    {
        Debug.Log("========== STARTING PANEL ANIMATIONS ATTACHMENT ==========");
        
        // 1. Endless Runner (Flappy Dragon)
        AttachEndlessRunnerAnimations();
        
        // 2. Chess Game
        AttachChessGameAnimations();
        
        // 3. Off the balls (Ball Jumper)
        AttachBallJumperAnimations();
        
        // 4. Grappling Game
        AttachGrapplingGameAnimations();
        
        // 5. 3 Survivor Games
        AttachSurvivorGame1Animations();
        AttachSurvivorGame2Animations();
        AttachSurvivorGame3Animations();
        
        Debug.Log("========== PANEL ANIMATIONS ATTACHMENT COMPLETE ==========");
        EditorUtility.DisplayDialog("Success", "All panel animations have been attached to game over panels!", "OK");
    }
    
    static void AttachEndlessRunnerAnimations()
    {
        string scenePath = "Assets/MiniGames/EndlessRunner/Scenes of endless runner/EndlessRunner.unity";
        Debug.Log($"\n[Endless Runner] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            // Find GameOverUI
            Transform gameOverUI = FindDeepChild(root.transform, "GameOverUI");
            if (gameOverUI != null)
            {
                Debug.Log($"[Endless Runner] Found GameOverUI at: {GetGameObjectPath(gameOverUI.gameObject)}");
                
                // Check if component already exists
                var existing = gameOverUI.GetComponent<MiniGame_FlappyDragon.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverUI.gameObject.AddComponent<MiniGame_FlappyDragon.GameOverPanelAnimations>();
                    Debug.Log("[Endless Runner] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Endless Runner] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Endless Runner] Could not find GameOverUI");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Endless Runner] Scene saved");
    }
    
    static void AttachChessGameAnimations()
    {
        string scenePath = "Assets/MiniGames/Chess Game/Scene chess/ChessGame.unity";
        Debug.Log($"\n[Chess Game] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            // Find game over/checkmate panel
            Transform checkmatePanel = FindDeepChild(root.transform, "GameOverPanel");
            if (checkmatePanel == null)
            {
                checkmatePanel = FindDeepChild(root.transform, "CheckmatePanel");
            }
            
            if (checkmatePanel != null)
            {
                Debug.Log($"[Chess Game] Found panel at: {GetGameObjectPath(checkmatePanel.gameObject)}");
                
                var existing = checkmatePanel.GetComponent<MiniGame_Chess.CheckmatePanelAnimations>();
                if (existing == null)
                {
                    checkmatePanel.gameObject.AddComponent<MiniGame_Chess.CheckmatePanelAnimations>();
                    Debug.Log("[Chess Game] ✓ Added CheckmatePanelAnimations component");
                }
                else
                {
                    Debug.Log("[Chess Game] ⚠ CheckmatePanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Chess Game] Could not find GameOverPanel or CheckmatePanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Chess Game] Scene saved");
    }
    
    static void AttachBallJumperAnimations()
    {
        string scenePath = "Assets/MiniGames/Off the balls/Scene off the balss/Off the balls.unity";
        Debug.Log($"\n[Ball Jumper] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Transform gameOverPanel = FindDeepChild(root.transform, "GameOverPanel");
            if (gameOverPanel == null)
            {
                gameOverPanel = FindDeepChild(root.transform, "gameOverPanel");
            }
            
            if (gameOverPanel != null)
            {
                Debug.Log($"[Ball Jumper] Found GameOverPanel at: {GetGameObjectPath(gameOverPanel.gameObject)}");
                
                var existing = gameOverPanel.GetComponent<MiniGame_BallJumper.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverPanel.gameObject.AddComponent<MiniGame_BallJumper.GameOverPanelAnimations>();
                    Debug.Log("[Ball Jumper] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Ball Jumper] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Ball Jumper] Could not find GameOverPanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Ball Jumper] Scene saved");
    }
    
    static void AttachGrapplingGameAnimations()
    {
        string scenePath = "Assets/MiniGames/WordConnectGame/Scenes/GrapplingGame.unity";
        Debug.Log($"\n[Grappling Game] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Transform gameOverPanel = FindDeepChild(root.transform, "GameOverPanel");
            
            if (gameOverPanel != null)
            {
                Debug.Log($"[Grappling Game] Found GameOverPanel at: {GetGameObjectPath(gameOverPanel.gameObject)}");
                
                var existing = gameOverPanel.GetComponent<MiniGame_GrapplingGame.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverPanel.gameObject.AddComponent<MiniGame_GrapplingGame.GameOverPanelAnimations>();
                    Debug.Log("[Grappling Game] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Grappling Game] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Grappling Game] Could not find GameOverPanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Grappling Game] Scene saved");
    }
    
    static void AttachSurvivorGame1Animations()
    {
        string scenePath = "Assets/MiniGames/3 survivor games/Scenes of 3 games/survivor.io.unity";
        Debug.Log($"\n[Survivor Game 1] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Transform gameOverPanel = FindDeepChild(root.transform, "GameOverPanel");
            if (gameOverPanel == null)
            {
                gameOverPanel = FindDeepChild(root.transform, "GameOverUI");
            }
            
            if (gameOverPanel != null)
            {
                Debug.Log($"[Survivor Game 1] Found panel at: {GetGameObjectPath(gameOverPanel.gameObject)}");
                
                var existing = gameOverPanel.GetComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverPanel.gameObject.AddComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                    Debug.Log("[Survivor Game 1] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Survivor Game 1] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Survivor Game 1] Could not find GameOverPanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Survivor Game 1] Scene saved");
    }
    
    static void AttachSurvivorGame2Animations()
    {
        string scenePath = "Assets/MiniGames/3 survivor games/Scenes of 3 games/Tank Survivor.io.unity";
        Debug.Log($"\n[Survivor Game 2 - Tank] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Transform gameOverPanel = FindDeepChild(root.transform, "GameOverPanel");
            if (gameOverPanel == null)
            {
                gameOverPanel = FindDeepChild(root.transform, "GameOverUI");
            }
            
            if (gameOverPanel != null)
            {
                Debug.Log($"[Survivor Game 2] Found panel at: {GetGameObjectPath(gameOverPanel.gameObject)}");
                
                var existing = gameOverPanel.GetComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverPanel.gameObject.AddComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                    Debug.Log("[Survivor Game 2] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Survivor Game 2] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Survivor Game 2] Could not find GameOverPanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Survivor Game 2] Scene saved");
    }
    
    static void AttachSurvivorGame3Animations()
    {
        string scenePath = "Assets/MiniGames/3 survivor games/Scenes of 3 games/Ship Survivor.io.unity";
        Debug.Log($"\n[Survivor Game 3 - Ship] Opening scene: {scenePath}");
        
        Scene scene = EditorSceneManager.OpenScene(scenePath);
        
        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            Transform gameOverPanel = FindDeepChild(root.transform, "GameOverPanel");
            if (gameOverPanel == null)
            {
                gameOverPanel = FindDeepChild(root.transform, "GameOverUI");
            }
            
            if (gameOverPanel != null)
            {
                Debug.Log($"[Survivor Game 3] Found panel at: {GetGameObjectPath(gameOverPanel.gameObject)}");
                
                var existing = gameOverPanel.GetComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                if (existing == null)
                {
                    gameOverPanel.gameObject.AddComponent<MiniGame_SurvivorGames.GameOverPanelAnimations>();
                    Debug.Log("[Survivor Game 3] ✓ Added GameOverPanelAnimations component");
                }
                else
                {
                    Debug.Log("[Survivor Game 3] ⚠ GameOverPanelAnimations component already exists");
                }
            }
            else
            {
                Debug.LogWarning("[Survivor Game 3] Could not find GameOverPanel");
            }
        }
        
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[Survivor Game 3] Scene saved");
    }
    
    /// <summary>
    /// Recursively searches for a child by name
    /// </summary>
    static Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                return child;
            Transform result = FindDeepChild(child, name);
            if (result != null)
                return result;
        }
        return null;
    }
    
    /// <summary>
    /// Gets the full hierarchy path of a GameObject
    /// </summary>
    static string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform current = obj.transform.parent;
        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        return path;
    }
}
