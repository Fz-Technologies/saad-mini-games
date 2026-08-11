using UnityEngine;
using UnityEditor;
using MiniGame_WordConnect;

public class AudioManagerSetup : MonoBehaviour
{
    [MenuItem("Tools/Setup AudioManager")]
    public static void SetupAudioManager()
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        
        if (audioManager == null)
        {
            Debug.LogError("AudioManager not found in scene!");
            return;
        }

        SerializedObject so = new SerializedObject(audioManager);
        
        // Assign all audio clips
        AssignAudioClip(so, "backgroundMusic", "Assets/Audio/Music/GameplayMusic.mp3");
        AssignAudioClip(so, "tileSelect", "Assets/Audio/SFX/TileSelect.wav");
        AssignAudioClip(so, "tileDeselect", "Assets/Audio/SFX/TileDeselect.wav");
        AssignAudioClip(so, "tileFlashCorrect", "Assets/Audio/SFX/TileFlashCorrect.wav");
        AssignAudioClip(so, "tileFlashWrong", "Assets/Audio/SFX/TileFlashWrong.wav");
        AssignAudioClip(so, "wordDrag", "Assets/Audio/SFX/WordDrag.wav");
        AssignAudioClip(so, "wordCorrect", "Assets/Audio/SFX/WordCorrect.wav");
        AssignAudioClip(so, "wordWrong", "Assets/Audio/SFX/WordWrong.wav");
        AssignAudioClip(so, "wordListUpdate", "Assets/Audio/SFX/WordListUpdate.wav");
        AssignAudioClip(so, "wordCountUpdate", "Assets/Audio/SFX/WordCountUpdate.wav");
        AssignAudioClip(so, "particlePop", "Assets/Audio/SFX/ParticlePop.wav");
        AssignAudioClip(so, "confettiBurst", "Assets/Audio/SFX/ConfettiBurst.wav");
        AssignAudioClip(so, "levelComplete", "Assets/Audio/SFX/LevelComplete.wav");
        AssignAudioClip(so, "levelTransition", "Assets/Audio/SFX/LevelTransition.wav");
        AssignAudioClip(so, "hintButton", "Assets/Audio/SFX/HintButton.wav");
        AssignAudioClip(so, "buttonClick", "Assets/Audio/SFX/ButtonClick.wav");
        AssignAudioClip(so, "timerWarning", "Assets/Audio/SFX/TimerWarning.wav");
        AssignAudioClip(so, "timeUp", "Assets/Audio/SFX/TimeUp.wav");
        AssignAudioClip(so, "cameraShake", "Assets/Audio/SFX/CameraShake.wav");
        AssignAudioClip(so, "scorePopup", "Assets/Audio/SFX/ScorePopup.wav");
        
        so.ApplyModifiedProperties();
        
        EditorUtility.SetDirty(audioManager);
        
        Debug.Log("AudioManager setup complete! All audio clips assigned.");
    }
    
    private static void AssignAudioClip(SerializedObject so, string propertyName, string assetPath)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        if (clip != null)
        {
            SerializedProperty prop = so.FindProperty(propertyName);
            if (prop != null)
            {
                prop.objectReferenceValue = clip;
                Debug.Log($"Assigned {propertyName}: {assetPath}");
            }
            else
            {
                Debug.LogWarning($"Property {propertyName} not found!");
            }
        }
        else
        {
            Debug.LogWarning($"AudioClip not found at {assetPath}");
        }
    }
}
