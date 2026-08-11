using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

public class SetupCompleteGameUI : EditorWindow
{
    [MenuItem("Tools/Setup Complete Game UI")]
    public static void SetupUI()
    {
        Debug.Log("=== Setting up complete game UI ===");
        
        // Find or create Canvas
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("No Canvas found in scene!");
            return;
        }
        
        Debug.Log($"Found Canvas: {canvas.name}");
        
        // Clear any existing UI children (except EventSystem)
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = canvas.transform.GetChild(i).gameObject;
            // Don't remove JoystickCanvas if it exists
            if (child.name != "JoystickCanvas")
            {
                Debug.Log($"Removing old UI child: {child.name}");
                Object.DestroyImmediate(child);
            }
        }
        
        // 1. Create Survival Timer
        CreateSurvivalTimer(canvas);
        
        // 2. Create Player Health Bar
        CreatePlayerHealthBar(canvas);
        
        // 3. Create Game Over Panel with GameOverUI component
        CreateGameOverPanel(canvas);
        
        // 4. Save the scene
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        
        Debug.Log("=== Complete game UI setup finished! ===");
        Debug.Log("Scene saved successfully!");
    }
    
    private static void CreateSurvivalTimer(Canvas canvas)
    {
        Debug.Log("Creating Survival Timer...");
        
        GameObject timerObj = new GameObject("SurvivalTimer");
        timerObj.transform.SetParent(canvas.transform, false);
        
        RectTransform timerRect = timerObj.AddComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(0.5f, 1f);
        timerRect.anchorMax = new Vector2(0.5f, 1f);
        timerRect.pivot = new Vector2(0.5f, 1f);
        timerRect.sizeDelta = new Vector2(300, 80);
        timerRect.anchoredPosition = new Vector2(0, -50);
        
        // Background
        Image bgImage = timerObj.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.7f);
        
        // Text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(timerObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "00:00";
        text.fontSize = 48;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.outlineWidth = 0.3f;
        text.outlineColor = Color.black;
        
        // Load Lilita One font (same as damage numbers)
        TMP_FontAsset lilitaFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LilitaOne SDF.asset");
        if (lilitaFont != null)
        {
            text.font = lilitaFont;
            Debug.Log("Assigned Lilita One font to timer");
        }
        else
        {
            Debug.LogWarning("Lilita One font not found!");
        }
        
        // Add SurvivalTimer script
        SurvivalTimer timer = timerObj.AddComponent<SurvivalTimer>();
        
        // Assign text reference using SerializedObject
        SerializedObject so = new SerializedObject(timer);
        so.FindProperty("timerText").objectReferenceValue = text;
        so.ApplyModifiedProperties();
        
        Debug.Log("Survival Timer created with text reference assigned!");
    }
    
    private static void CreatePlayerHealthBar(Canvas canvas)
    {
        Debug.Log("Creating Player Health Bar...");
        
        GameObject healthBarObj = new GameObject("PlayerHealthBar");
        healthBarObj.transform.SetParent(canvas.transform, false);
        
        RectTransform healthBarRect = healthBarObj.AddComponent<RectTransform>();
        healthBarRect.anchorMin = new Vector2(0.5f, 0.5f);
        healthBarRect.anchorMax = new Vector2(0.5f, 0.5f);
        healthBarRect.sizeDelta = new Vector2(100, 12);
        healthBarRect.anchoredPosition = Vector2.zero;
        
        // Add Slider
        Slider slider = healthBarObj.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 1;
        
        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(healthBarObj.transform, false);
        
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        
        // Fill Area
        GameObject fillAreaObj = new GameObject("Fill Area");
        fillAreaObj.transform.SetParent(healthBarObj.transform, false);
        
        RectTransform fillAreaRect = fillAreaObj.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;
        
        // Fill
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillAreaObj.transform, false);
        
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = Color.green;
        fillImage.type = Image.Type.Simple; // Use Simple type for gradual fill with slider
        
        // Setup slider references
        slider.fillRect = fillRect;
        slider.targetGraphic = fillImage;
        
        // Add HealthBarFollowPlayer script
        healthBarObj.AddComponent<HealthBarFollowPlayer>();
        
        // Assign to PlayerHealth
        PlayerHealth playerHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            SerializedObject so = new SerializedObject(playerHealth);
            so.FindProperty("healthBar").objectReferenceValue = slider;
            so.FindProperty("healthBarFill").objectReferenceValue = fillImage;
            so.ApplyModifiedProperties();
            Debug.Log("Assigned health bar to PlayerHealth!");
        }
        
        Debug.Log("Player Health Bar created!");
    }
    
    private static void CreateGameOverPanel(Canvas canvas)
    {
        Debug.Log("Creating Game Over Panel...");
        
        // Create Game Over Panel
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.85f);
        
        // Create "GAME OVER" text
        GameObject gameOverTextObj = new GameObject("GameOverText");
        gameOverTextObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform gameOverTextRect = gameOverTextObj.AddComponent<RectTransform>();
        gameOverTextRect.anchorMin = new Vector2(0.5f, 0.5f);
        gameOverTextRect.anchorMax = new Vector2(0.5f, 0.5f);
        gameOverTextRect.sizeDelta = new Vector2(800, 150);
        gameOverTextRect.anchoredPosition = new Vector2(0, 150);
        
        TextMeshProUGUI gameOverText = gameOverTextObj.AddComponent<TextMeshProUGUI>();
        gameOverText.text = "GAME OVER";
        gameOverText.fontSize = 80;
        gameOverText.fontStyle = FontStyles.Bold;
        gameOverText.alignment = TextAlignmentOptions.Center;
        gameOverText.color = Color.red;
        
        // Create Restart Button
        GameObject buttonObj = new GameObject("RestartButton");
        buttonObj.transform.SetParent(panelObj.transform, false);
        
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(400, 100);
        buttonRect.anchoredPosition = new Vector2(0, -50);
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
        
        Button button = buttonObj.AddComponent<Button>();
        
        // Create button text
        GameObject buttonTextObj = new GameObject("Text");
        buttonTextObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform buttonTextRect = buttonTextObj.AddComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = "RESTART";
        buttonText.fontSize = 48;
        buttonText.fontStyle = FontStyles.Bold;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;
        
        // Add GameOverUI component
        GameOverUI gameOverUI = panelObj.AddComponent<GameOverUI>();
        
        // Assign references using SerializedObject
        SerializedObject so = new SerializedObject(gameOverUI);
        so.FindProperty("gameOverPanel").objectReferenceValue = panelObj;
        so.FindProperty("gameOverText").objectReferenceValue = gameOverText;
        so.FindProperty("restartButtonText").objectReferenceValue = buttonText;
        so.FindProperty("restartButton").objectReferenceValue = button;
        so.ApplyModifiedProperties();
        
        // Hide panel by default
        panelObj.SetActive(false);
        
        Debug.Log("Game Over Panel created with GameOverUI component!");
    }
}
