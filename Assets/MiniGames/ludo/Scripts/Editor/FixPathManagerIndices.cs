using UnityEngine;
using UnityEditor;

/// <summary>
/// Fixes the entry indices in PathManager to match the correct starting positions
/// </summary>
public class FixPathManagerIndices : EditorWindow
{
    [MenuItem("Window/Ludo/Fix Entry Indices")]
    public static void FixIndices()
    {
        LudoPathManager pathManager = FindObjectOfType<LudoPathManager>();
        
        if (pathManager == null)
        {
            EditorUtility.DisplayDialog("Error", "No LudoPathManager found in scene!", "OK");
            return;
        }

        Undo.RecordObject(pathManager, "Fix Entry Indices");
        
        // Set correct starting indices
        pathManager.yellowEntryIndex = 36;
        pathManager.greenEntryIndex = 3;
        pathManager.redEntryIndex = 14;
        pathManager.blueEntryIndex = 25;
        
        EditorUtility.SetDirty(pathManager);
        
        EditorUtility.DisplayDialog(
            "Success", 
            "Entry indices updated!\n\n" +
            "Yellow: 36\n" +
            "Green: 3\n" +
            "Red: 14\n" +
            "Blue: 25",
            "OK");
        
        Debug.Log("[Ludo] Entry indices fixed!");
    }
}
