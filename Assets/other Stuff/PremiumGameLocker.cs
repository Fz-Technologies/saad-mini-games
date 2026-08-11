using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Locks premium games behind VIP subscription
/// Attach to GameCard prefabs for premium games
/// </summary>
public class PremiumGameLocker : MonoBehaviour
{
    [Header("Premium Game Settings")]
    [Tooltip("Is this a premium game that requires subscription?")]
    public bool isPremiumGame = false;

    [Tooltip("Scene name or path for this game")]
    public string sceneName;

    [Header("UI Elements")]
    [Tooltip("Lock icon sprite (shown for non-subscribers)")]
    public Sprite lockIconSprite;

    [Tooltip("VIP badge sprite (shown on premium games)")]
    public Sprite vipBadgeSprite;

    [Header("References")]
    private Button gameButton;
    private GameCardButton gameCardButton;
    private string pendingSceneName = null;
    private Image lockIconImage;
    private Image vipBadgeImage;

    private void Awake()
    {
        // Get components
        gameButton = GetComponent<Button>();
        gameCardButton = GetComponent<GameCardButton>();
        
        // Setup sprite images if sprites are assigned
        SetupSpriteImages();
    }

    private void Start()
    {
        // Setup UI based on subscription status
        UpdateUIForSubscriptionStatus();

        // Listen for subscription changes
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.OnSubscriptionChanged += OnSubscriptionStatusChanged;
        }

        // Add click listener to show VIP panel for premium games
        if (isPremiumGame && gameButton != null)
        {
            gameButton.onClick.AddListener(OnButtonClicked);
        }

        // Listen for VIP panel close to clear pending scene
        if (VIPPanelManager.Instance != null)
        {
            // Subscribe to panel hide event if available
            VIPPanelManager.Instance.OnPanelClosed += OnVIPPanelClosed;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.OnSubscriptionChanged -= OnSubscriptionStatusChanged;
        }

        // Unsubscribe from VIP panel events
        if (VIPPanelManager.Instance != null)
        {
            VIPPanelManager.Instance.OnPanelClosed -= OnVIPPanelClosed;
        }
    }

    /// <summary>
    /// Setup Image components for sprites if they're assigned
    /// </summary>
    private void SetupSpriteImages()
    {
        // Create lock icon overlay if sprite is assigned
        if (lockIconSprite != null && lockIconImage == null)
        {
            GameObject lockObj = new GameObject("LockIconOverlay");
            lockObj.transform.SetParent(transform, false);
            
            RectTransform lockRect = lockObj.AddComponent<RectTransform>();
            lockRect.anchoredPosition = new Vector2(117, 132);
            
            lockIconImage = lockObj.AddComponent<Image>();
            lockIconImage.sprite = lockIconSprite;
            lockIconImage.raycastTarget = false;
            lockIconImage.SetNativeSize(); // Set to native size
            
            // Place on top
            lockObj.transform.SetAsLastSibling();
        }
        
        // Create VIP badge if sprite is assigned
        if (vipBadgeSprite != null && vipBadgeImage == null)
        {
            GameObject badgeObj = new GameObject("VIPBadge");
            badgeObj.transform.SetParent(transform, false);
            
            RectTransform badgeRect = badgeObj.AddComponent<RectTransform>();
            badgeRect.anchoredPosition = new Vector2(-128, 148);
            
            vipBadgeImage = badgeObj.AddComponent<Image>();
            vipBadgeImage.sprite = vipBadgeSprite;
            vipBadgeImage.raycastTarget = false;
            vipBadgeImage.SetNativeSize(); // Set to native size
            
            // Place on top
            badgeObj.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// Called when VIP panel is closed without subscribing
    /// </summary>
    private void OnVIPPanelClosed()
    {
        // Clear pending scene if user closed panel without subscribing
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
        if (!isSubscribed && !string.IsNullOrEmpty(pendingSceneName))
        {
            Debug.Log($"[PremiumGameLocker] VIP panel closed without subscribing - clearing pending scene");
            pendingSceneName = null;
        }
    }

    /// <summary>
    /// Called when button is clicked
    /// </summary>
    private void OnButtonClicked()
    {
        if (!isPremiumGame) return;

        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
        
        if (!isSubscribed)
        {
            // User is not subscribed - show VIP panel and store pending scene
            Debug.Log($"[PremiumGameLocker] 🔒 User not subscribed - showing VIP panel");
            pendingSceneName = sceneName;
            ShowVIPPanel();
            
            // Reset button state after showing panel
            if (gameButton != null)
            {
                StartCoroutine(ResetButtonState());
            }
        }
        // If subscribed, GameCardButton will handle showing difficulty panel
    }

    /// <summary>
    /// Reset button visual state after a short delay
    /// </summary>
    private System.Collections.IEnumerator ResetButtonState()
    {
        yield return new UnityEngine.WaitForSeconds(0.1f);
        
        if (gameButton != null)
        {
            // Force button to reset its visual state
            gameButton.OnDeselect(null);
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
        
        // Also reset GameIconClickEffect if it exists
        GameIconClickEffect iconEffect = GetComponent<GameIconClickEffect>();
        if (iconEffect != null)
        {
            iconEffect.ForceReset();
        }
    }

    /// <summary>
    /// Called when subscription status changes
    /// </summary>
    private void OnSubscriptionStatusChanged(bool isSubscribed)
    {
        UpdateUIForSubscriptionStatus();

        // If user just subscribed and there's a pending scene, show difficulty panel
        if (isSubscribed && !string.IsNullOrEmpty(pendingSceneName))
        {
            Debug.Log($"[PremiumGameLocker] ✅ User subscribed! Auto-launching pending game: {pendingSceneName}");
            string sceneToLaunch = pendingSceneName;
            pendingSceneName = null; // Clear pending
            
            // Small delay to let VIP panel hide
            StartCoroutine(LaunchGameDelayed(sceneToLaunch, 0.3f));
        }
    }

    /// <summary>
    /// Launch game after a delay
    /// </summary>
    private System.Collections.IEnumerator LaunchGameDelayed(string scene, float delay)
    {
        yield return new UnityEngine.WaitForSeconds(delay);
        
        if (DifficultyPanelManager.Instance != null)
        {
            Debug.Log($"[PremiumGameLocker] Showing difficulty panel for {scene}");
            DifficultyPanelManager.Instance.ShowDifficultyPanel(scene);
        }
        else
        {
            Debug.Log($"[PremiumGameLocker] Loading scene directly: {scene}");
            SceneManager.LoadScene(scene);
        }
    }

    /// <summary>
    /// Update UI elements based on current subscription status
    /// </summary>
    private void UpdateUIForSubscriptionStatus()
    {
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();

        if (isPremiumGame)
        {
            // Show/hide lock icon
            if (lockIconImage != null)
            {
                lockIconImage.gameObject.SetActive(!isSubscribed);
            }

            // Always show VIP badge on premium games
            if (vipBadgeImage != null)
            {
                vipBadgeImage.gameObject.SetActive(true);
            }

            Debug.Log($"[PremiumGameLocker] {sceneName}: isPremium={isPremiumGame}, isSubscribed={isSubscribed}, lockVisible={!isSubscribed}");
        }
        else
        {
            // Free game - hide lock and VIP badge
            if (lockIconImage != null)
            {
                lockIconImage.gameObject.SetActive(false);
            }

            if (vipBadgeImage != null)
            {
                vipBadgeImage.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Show VIP subscription panel
    /// </summary>
    private void ShowVIPPanel()
    {
        if (VIPPanelManager.Instance != null)
        {
            Debug.Log("[PremiumGameLocker] Showing VIP panel");
            VIPPanelManager.Instance.ShowVIPPanel();
        }
        else
        {
            // Try to find VIPPanelManager in scene
            VIPPanelManager vipPanel = FindFirstObjectByType<VIPPanelManager>();
            if (vipPanel != null)
            {
                vipPanel.ShowVIPPanel();
            }
            else
            {
                Debug.LogError("[PremiumGameLocker] VIPPanelManager not found!");
            }
        }
    }

    /// <summary>
    /// Helper method to check if a scene is a premium game
    /// </summary>
    public static bool IsPremiumGame(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;

        // List of premium game scenes
        return sceneName.Contains("Ship Survivor.io") ||
               sceneName.Contains("survivor.io") ||
               sceneName.Contains("Off the balls") ||
               sceneName.Equals("GrapplingGame", System.StringComparison.OrdinalIgnoreCase);
    }

#if UNITY_EDITOR
    [ContextMenu("Toggle Premium Status")]
    private void DebugTogglePremium()
    {
        isPremiumGame = !isPremiumGame;
        UpdateUIForSubscriptionStatus();
        Debug.Log($"Premium status toggled to: {isPremiumGame}");
    }

    [ContextMenu("Test Locked Click")]
    private void DebugTestLockedClick()
    {
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.DeactivateSubscription();
        }
        OnButtonClicked();
    }

    [ContextMenu("Test Unlocked Click")]
    private void DebugTestUnlockedClick()
    {
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.ActivateSubscription();
        }
        OnButtonClicked();
    }
#endif
}
