using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;

public class CreateSurvivalTimer
{
    [MenuItem("Tools/Create Survival Timer")]
    public static void CreateTimer()
    {
        // Find the Canvas
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas not found!");
            return;
        }
        
        // Load the Lilita One font
        TMP_FontAsset lilitaFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LilitaOne SDF.asset");
        if (lilitaFont == null)
        {
            Debug.LogError("Lilita One font not found!");
            return;
        }
        
        // Create timer container GameObject
        GameObject timerContainer = new GameObject("SurvivalTimer");
        timerContainer.transform.SetParent(canvas.transform, false);
        
        // Add RectTransform
        RectTransform containerRect = timerContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 1f); // Top center
        containerRect.anchorMax = new Vector2(0.5f, 1f);
        containerRect.pivot = new Vector2(0.5f, 1f);
        containerRect.anchoredPosition = new Vector2(0f, -50f); // 50 pixels from top
        containerRect.sizeDelta = new Vector2(200f, 80f);
        
        // Add background panel (optional - using a simple dark background)
        GameObject background = new GameObject("Background");
        background.transform.SetParent(timerContainer.transform, false);
        
        RectTransform bgRect = background.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.7f); // Semi-transparent black
        bgImage.raycastTarget = false;
        
        // Add rounded corners effect
        bgRect.localScale = new Vector3(1.1f, 1f, 1f);
        
        // Create timer text
        GameObject timerTextObj = new GameObject("TimerText");
        timerTextObj.transform.SetParent(timerContainer.transform, false);
        
        RectTransform textRect = timerTextObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        TextMeshProUGUI timerText = timerTextObj.AddComponent<TextMeshProUGUI>();
        timerText.font = lilitaFont;
        timerText.fontSize = 48;
        timerText.fontStyle = FontStyles.Bold;
        timerText.color = Color.white;
        timerText.alignment = TextAlignmentOptions.Center;
        timerText.text = "00:00";
        timerText.raycastTarget = false;
        
        // Add outline
        timerText.outlineWidth = 0.3f;
        timerText.outlineColor = Color.black;
        
        // Add the SurvivalTimer script
        SurvivalTimer timerScript = timerContainer.AddComponent<SurvivalTimer>();
        
        // Assign the text reference using reflection
        var field = typeof(SurvivalTimer).GetField("timerText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(timerScript, timerText);
        }
        
        // Set sibling index to render on top
        timerContainer.transform.SetAsLastSibling();
        
        Debug.Log("Survival timer created successfully!");
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }
}
