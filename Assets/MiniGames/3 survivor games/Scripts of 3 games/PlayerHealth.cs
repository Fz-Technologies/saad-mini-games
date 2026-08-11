using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private float damagePerEnemyPerSecond = 2f; // 2 damage per enemy per second (reduced from 10)
    [SerializeField] private float damageRadius = 0.5f; // Smaller radius - enemies must be very close
    
    [Header("UI References")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private Image healthBarFill;
    
    [Header("Audio")]
    [SerializeField] private AudioClip playerDamageSound;
    
    private int previousEnemyCount = 0;
    private AudioSource audioSource;
    private float lastDamageSoundTime = 0f;
    private float damageSoundCooldown = 0.5f; // Play damage sound max once per 0.5 seconds
    
    // Invincibility system
    private bool isInvincible = false;
    private float invincibilityDuration = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }
    
    private void Update()
    {
        // Handle invincibility flashing
        if (isInvincible)
        {
            invincibilityDuration -= Time.deltaTime;
            
            if (invincibilityDuration <= 0f)
            {
                isInvincible = false;
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                }
            }
            else
            {
                // Flash white
                if (spriteRenderer != null)
                {
                    float flash = Mathf.PingPong(Time.time * 10f, 1f);
                    spriteRenderer.color = Color.Lerp(originalColor, Color.white, flash);
                }
            }
        }
        
        // Skip damage if invincible
        if (isInvincible) return;
        
        // Check for nearby enemies using overlap
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(transform.position, damageRadius);
        int enemyCount = 0;
        
        foreach (Collider2D col in nearbyEnemies)
        {
            // Use component detection instead of tag
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDead() && col.gameObject != gameObject)
            {
                enemyCount++;
            }
        }
        
        // Apply continuous damage based on number of enemies
        if (enemyCount > 0)
        {
            // Calculate damage per frame based on enemy count
            float damageThisFrame = damagePerEnemyPerSecond * enemyCount * Time.deltaTime;
            TakeDamage(damageThisFrame);
        }
        
        previousEnemyCount = enemyCount;
    }
    
    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }
        
        // Play damage sound with cooldown
        if (audioSource != null && playerDamageSound != null && Time.time - lastDamageSoundTime >= damageSoundCooldown)
        {
            audioSource.PlayOneShot(playerDamageSound);
            lastDamageSoundTime = Time.time;
            
            // Vibrate mobile device (no log)
            #if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
            #endif
        }
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        UpdateHealthBar();
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHealthBar();
    }
    
    private void UpdateHealthBar()
    {
        float healthPercent = (float)currentHealth / maxHealth;
        
        if (healthBar != null)
        {
            healthBar.value = healthPercent;
        }
        
        // Update fill amount directly on the Image component
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = healthPercent;
            
            // Don't change the color - keep the original color from the inspector
        }
    }
    
    private void ShowGameOverScreen()
    {
        // Find GameOverUI component (search inactive objects too)
        GameOverUI[] allGameOverUIs = Resources.FindObjectsOfTypeAll<GameOverUI>();
        GameOverUI gameOverUI = null;
        
        // Find the one in the scene (not in prefabs)
        foreach (GameOverUI ui in allGameOverUIs)
        {
            if (ui.gameObject.scene.isLoaded)
            {
                gameOverUI = ui;
                break;
            }
        }
        
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            Debug.LogError("GameOverUI not found in scene! Make sure GameOverPanel exists in the hierarchy.");
        }
    }
    
    private void CreateFallbackGameOverUI()
    {
        // Stop time
        Time.timeScale = 0f;
        
        // Find main canvas
        Canvas mainCanvas = Object.FindFirstObjectByType<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("No Canvas found!");
            return;
        }
        
        // Create Game Over Panel
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(mainCanvas.transform, false);
        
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
        button.onClick.AddListener(() => GameManager.RestartGame());
        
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
        
        Debug.Log("Fallback Game Over UI created");
    }
    
    private void Die()
    {
        Debug.Log("<color=red>PLAYER DIED!</color>");
        
        // Disable player controls
        enabled = false;
        
        // Show revive panel through GameManager
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null)
        {
            gameManager.ShowRevivePanel();
        }
        else
        {
            // Fallback: show game over UI directly
            ShowGameOverScreen();
        }
    }
    
    /// <summary>
    /// Revive player with specified health percentage
    /// </summary>
    public void RevivePlayer(float healthPercentage)
    {
        // Restore health
        currentHealth = maxHealth * healthPercentage;
        UpdateHealthBar();
        
        // Re-enable component
        enabled = true;
        
        Debug.Log($"[PlayerHealth] ✅ Player revived with {healthPercentage * 100}% health");
    }
    
    /// <summary>
    /// Grant temporary invincibility
    /// </summary>
    public void GrantInvincibility(float duration)
    {
        isInvincible = true;
        invincibilityDuration = duration;
        Debug.Log($"[PlayerHealth] Player is invincible for {duration} seconds");
    }
    
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    
    // Draw debug gizmo to see damage radius
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
}
