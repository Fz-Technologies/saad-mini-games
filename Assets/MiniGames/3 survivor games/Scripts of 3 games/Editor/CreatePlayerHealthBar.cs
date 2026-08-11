using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class CreatePlayerHealthBar
{
    [MenuItem("Tools/Create Player Health Bar")]
    public static void CreateHealthBar()
    {
        // Find the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player not found! Make sure the player has the 'Player' tag.");
            return;
        }
        
        // Find the Canvas
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas not found!");
            return;
        }
        
        // Create health bar container
        GameObject healthBarContainer = new GameObject("PlayerHealthBar");
        healthBarContainer.transform.SetParent(canvas.transform, false);
        
        RectTransform containerRect = healthBarContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 0f);
        containerRect.anchorMax = new Vector2(0.5f, 0f);
        containerRect.pivot = new Vector2(0.5f, 0.5f);
        containerRect.sizeDelta = new Vector2(100f, 12f); // Width x Height
        
        // Add HealthBarFollowPlayer script
        HealthBarFollowPlayer followScript = healthBarContainer.AddComponent<HealthBarFollowPlayer>();
        
        // Create background
        GameObject background = new GameObject("Background");
        background.transform.SetParent(healthBarContainer.transform, false);
        
        RectTransform bgRect = background.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        
        Image bgImage = background.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f); // Dark gray background
        bgImage.raycastTarget = false;
        
        // Create fill area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(healthBarContainer.transform, false);
        
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = new Vector2(-4f, -4f); // 2px padding on each side
        fillAreaRect.anchoredPosition = Vector2.zero;
        
        // Create fill
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchoredPosition = Vector2.zero;
        
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = Color.green;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.raycastTarget = false;
        
        // Create slider component
        Slider slider = healthBarContainer.AddComponent<Slider>();
        slider.fillRect = fillRect;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.interactable = false;
        
        // Add or get PlayerHealth component
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            playerHealth = player.AddComponent<PlayerHealth>();
        }
        
        // Assign references using reflection
        var healthBarField = typeof(PlayerHealth).GetField("healthBar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (healthBarField != null)
        {
            healthBarField.SetValue(playerHealth, slider);
        }
        
        var fillField = typeof(PlayerHealth).GetField("healthBarFill", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (fillField != null)
        {
            fillField.SetValue(playerHealth, fillImage);
        }
        
        // Assign player reference to follow script
        var playerField = typeof(HealthBarFollowPlayer).GetField("player", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (playerField != null)
        {
            playerField.SetValue(followScript, player.transform);
        }
        
        var offsetField = typeof(HealthBarFollowPlayer).GetField("offset", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (offsetField != null)
        {
            offsetField.SetValue(followScript, new Vector3(0f, -0.3f, 0f)); // Below player
        }
        
        Debug.Log("Player health bar created successfully!");
        
        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }
}
