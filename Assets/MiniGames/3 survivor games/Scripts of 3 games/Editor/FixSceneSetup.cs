using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class FixSceneSetup
{
    [MenuItem("Tools/Fix Scene Setup")]
    public static void Execute()
    {
        Debug.Log("=== Fixing Scene Setup ===");
        
        // Find all Player objects
        GameObject[] allObjects = SceneManager.GetActiveScene().GetRootGameObjects();
        GameObject realPlayer = null;
        GameObject[] duplicatePlayers = new GameObject[10];
        int duplicateCount = 0;
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "Player")
            {
                PlayerHealth ph = obj.GetComponent<PlayerHealth>();
                if (ph != null)
                {
                    realPlayer = obj;
                    Debug.Log($"Found real player at {obj.transform.position}");
                }
                else
                {
                    duplicatePlayers[duplicateCount++] = obj;
                    Debug.Log($"Found duplicate empty player at {obj.transform.position}");
                }
            }
        }
        
        // Delete duplicate players
        for (int i = 0; i < duplicateCount; i++)
        {
            if (duplicatePlayers[i] != null)
            {
                Debug.Log($"Deleting duplicate player: {duplicatePlayers[i].name}");
                Object.DestroyImmediate(duplicatePlayers[i]);
            }
        }
        
        if (realPlayer == null)
        {
            Debug.LogError("Real player not found!");
            return;
        }
        
        // Ensure player has correct tag
        if (realPlayer.tag != "Player")
        {
            realPlayer.tag = "Player";
            Debug.Log("Set player tag");
        }
        
        // Add debug script to camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            DebugPlayerDamage debugScript = mainCam.GetComponent<DebugPlayerDamage>();
            if (debugScript == null)
            {
                mainCam.gameObject.AddComponent<DebugPlayerDamage>();
                Debug.Log("Added debug script to camera");
            }
        }
        
        // Mark scene as dirty
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        
        Debug.Log("=== Scene Setup Fixed ===");
        Debug.Log("Now enter Play mode and watch the debug overlay in the top-left corner");
    }
}
