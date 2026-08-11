using UnityEditor;
using UnityEngine;

public class ChangeInputSetting
{
    public static void Execute()
    {
#if UNITY_EDITOR
        // Change to Both input systems
        var currentSetting = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
        Debug.Log("Changing Active Input Handling to Both...");
        
        // Use reflection to set the active input handling
        var playerSettingsType = typeof(PlayerSettings);
        var property = playerSettingsType.GetProperty("activeInputHandler", 
            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        
        if (property != null)
        {
            property.SetValue(null, 2); // 2 = Both
            Debug.Log("Input handling set to Both. Please restart Unity for changes to take effect.");
        }
        else
        {
            Debug.LogError("Could not find activeInputHandler property");
        }
#endif
    }
}
