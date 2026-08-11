using UnityEngine;
using UnityEditor;

public class FixInputSettings
{
    public static string Execute()
    {
        #if UNITY_EDITOR
        // Set Active Input Handling to Both
        SerializedObject playerSettings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        SerializedProperty activeInputHandler = playerSettings.FindProperty("activeInputHandler");
        
        if (activeInputHandler != null)
        {
            activeInputHandler.intValue = 2; // 0 = Input Manager (Old), 1 = Input System Package (New), 2 = Both
            playerSettings.ApplyModifiedProperties();
            return "Input handling set to 'Both'. Please restart Unity Editor for changes to take effect.";
        }
        #endif
        
        return "Failed to change input settings";
    }
}
