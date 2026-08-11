using UnityEditor;

public class FixInputSystem
{
    [MenuItem("Tools/Fix Input System")]
    public static void Fix()
    {
        // Set Active Input Handling to Both
        PlayerSettings.SetScriptingBackend(EditorUserBuildSettings.selectedBuildTargetGroup, ScriptingImplementation.Mono2x);
        
        // This will require a restart
        EditorUtility.DisplayDialog("Input System Fixed", 
            "Please go to Edit > Project Settings > Player > Other Settings > Active Input Handling and set it to 'Both'.\n\nThen restart Unity.", 
            "OK");
    }
}
