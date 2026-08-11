using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

public class SetupFloatingJoystick : EditorWindow
{
    [MenuItem("Tools/Setup Floating Joystick")]
    public static void SetupJoystick()
    {
        Debug.Log("=== Setting up Floating Joystick ===");
        
        // Find main canvas
        Canvas mainCanvas = Object.FindFirstObjectByType<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("No Canvas found!");
            return;
        }
        
        // Remove old joystick if exists
        Transform oldJoystick = mainCanvas.transform.Find("JoystickCanvas");
        if (oldJoystick != null)
        {
            Debug.Log("Removing old joystick");
            Object.DestroyImmediate(oldJoystick.gameObject);
        }
        
        // Create Joystick Canvas (full screen, invisible background)
        GameObject joystickCanvasObj = new GameObject("JoystickCanvas");
        joystickCanvasObj.transform.SetParent(mainCanvas.transform, false);
        
        RectTransform joystickCanvasRect = joystickCanvasObj.AddComponent<RectTransform>();
        joystickCanvasRect.anchorMin = Vector2.zero;
        joystickCanvasRect.anchorMax = Vector2.one;
        joystickCanvasRect.sizeDelta = Vector2.zero;
        
        // Add invisible image to capture touch events
        Image joystickCanvasImage = joystickCanvasObj.AddComponent<Image>();
        joystickCanvasImage.color = new Color(0, 0, 0, 0.001f); // Nearly transparent but raycastable
        joystickCanvasImage.raycastTarget = true;
        
        // Add GraphicRaycaster if not present
        if (joystickCanvasObj.GetComponent<GraphicRaycaster>() == null)
        {
            joystickCanvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create Joystick Background (CIRCLE)
        GameObject bgObj = new GameObject("JoystickBackground");
        bgObj.transform.SetParent(joystickCanvasObj.transform, false);
        
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(150, 150);
        bgRect.anchoredPosition = Vector2.zero;
        
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        bgImage.color = new Color(1, 1, 1, 0.3f);
        bgImage.raycastTarget = false;
        bgImage.type = Image.Type.Simple;
        
        // Create Joystick Handle (CIRCLE)
        GameObject handleObj = new GameObject("JoystickHandle");
        handleObj.transform.SetParent(bgObj.transform, false);
        
        RectTransform handleRect = handleObj.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(75, 75);
        handleRect.anchoredPosition = Vector2.zero;
        
        Image handleImage = handleObj.AddComponent<Image>();
        handleImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        handleImage.color = new Color(1, 1, 1, 0.6f);
        handleImage.raycastTarget = false;
        handleImage.type = Image.Type.Simple;
        
        // Add FloatingJoystick component
        FloatingJoystick joystick = joystickCanvasObj.AddComponent<FloatingJoystick>();
        
        // Assign references using SerializedObject
        SerializedObject so = new SerializedObject(joystick);
        so.FindProperty("joystickRange").floatValue = 50f;
        so.FindProperty("hideOnRelease").boolValue = true;
        so.FindProperty("joystickBackground").objectReferenceValue = bgRect;
        so.FindProperty("joystickHandle").objectReferenceValue = handleRect;
        so.FindProperty("canvas").objectReferenceValue = mainCanvas;
        so.ApplyModifiedProperties();
        
        // Assign to PlayerMovement
        PlayerMovement playerMovement = Object.FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            SerializedObject pmSo = new SerializedObject(playerMovement);
            pmSo.FindProperty("joystick").objectReferenceValue = joystick;
            pmSo.ApplyModifiedProperties();
            Debug.Log("Assigned joystick to PlayerMovement!");
        }
        
        // Save scene
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        
        Debug.Log("=== Floating Joystick setup complete! ===");
    }
}
