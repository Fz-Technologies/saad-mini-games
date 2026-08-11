using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VIPPanelManager : MonoBehaviour
{
    public static VIPPanelManager Instance { get; private set; }

    [Header("Panel References")]
    public GameObject vipPanel;
    
    [Header("Buttons")]
    public Button vipPanelButton; // Button to open VIP panel from main UI
    public Button subscribeButton; // Subscribe/Purchase button (Start Free Trial)
    public Button alreadySubscribedButton; // Button shown when user is already subscribed
    public Button restoreButton; // Restore purchase button (iOS)
    public Button mainMenuButton; // Main menu / Maybe Later button
    public Button closeButton; // X close button

    [Header("UI Text")]
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI statusText;

    [Header("Benefits List")]
    public GameObject benefitsList;

    // Event fired when panel is closed (without subscribing)
    public event System.Action OnPanelClosed;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Hide panel initially
        if (vipPanel != null)
        {
            vipPanel.SetActive(false);
        }

        // Setup button listeners
        SetupButtons();

        // Update UI with subscription info
        UpdatePriceDisplay();

        // Listen for subscription changes
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.OnSubscriptionChanged += OnSubscriptionChanged;
        }

        // Listen for purchase events
        if (PurchaseManager.Instance != null)
        {
            PurchaseManager.Instance.OnPurchaseSuccess += OnPurchaseSuccess;
            PurchaseManager.Instance.OnPurchaseFailure += OnPurchaseFailure;
        }

        // Check if we should show VIP panel (from RemoveAdsButton in game scenes)
        CheckShowVIPPanelFlag();
    }

    /// <summary>
    /// Check if VIP panel should be shown automatically
    /// This flag is set by RemoveAdsButton when clicked in game scenes
    /// </summary>
    private void CheckShowVIPPanelFlag()
    {
        if (PlayerPrefs.GetInt("ShowVIPPanelOnLoad", 0) == 1)
        {
            Debug.Log("[VIPPanelManager] ShowVIPPanelOnLoad flag detected - showing panel");
            
            // Clear the flag
            PlayerPrefs.DeleteKey("ShowVIPPanelOnLoad");
            PlayerPrefs.Save();

            // Show VIP panel after a short delay (let scene settle)
            Invoke(nameof(ShowVIPPanel), 0.5f);
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.OnSubscriptionChanged -= OnSubscriptionChanged;
        }

        if (PurchaseManager.Instance != null)
        {
            PurchaseManager.Instance.OnPurchaseSuccess -= OnPurchaseSuccess;
            PurchaseManager.Instance.OnPurchaseFailure -= OnPurchaseFailure;
        }
    }

    private void SetupButtons()
    {
        // Open VIP panel button
        if (vipPanelButton != null)
        {
            vipPanelButton.onClick.AddListener(ShowVIPPanel);
        }

        // Subscribe button
        if (subscribeButton != null)
        {
            subscribeButton.onClick.AddListener(OnSubscribeButtonClicked);
        }

        // Restore button (iOS)
        if (restoreButton != null)
        {
            restoreButton.onClick.AddListener(OnRestoreButtonClicked);
            
            // Only show restore button on iOS
#if !UNITY_IOS
            restoreButton.gameObject.SetActive(false);
#endif
        }

        // Main menu / Maybe later button
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(HideVIPPanel);
        }

        // Find and setup close button if not assigned
        if (closeButton == null && vipPanel != null)
        {
            Transform xButton = vipPanel.transform.Find("x");
            if (xButton != null)
            {
                closeButton = xButton.GetComponent<Button>();
            }
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideVIPPanel);
        }
    }

    public void ShowVIPPanel()
    {
        if (vipPanel != null)
        {
            Debug.Log("[VIPPanelManager] Showing VIP panel");
            vipPanel.SetActive(true);
            UpdatePriceDisplay();
            UpdateButtonVisibility();
        }
    }

    public void HideVIPPanel()
    {
        if (vipPanel != null)
        {
            Debug.Log("[VIPPanelManager] Hiding VIP panel");
            vipPanel.SetActive(false);
            
            // Fire panel closed event
            OnPanelClosed?.Invoke();
        }
    }

    private void OnSubscribeButtonClicked()
    {
        Debug.Log("[VIPPanelManager] Subscribe button clicked");

        // Check if already subscribed
        if (SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed())
        {
            UpdateStatusText("You are already subscribed!");
            return;
        }

        // Initiate purchase
        if (PurchaseManager.Instance != null)
        {
            UpdateStatusText("Processing purchase...");
            PurchaseManager.Instance.BuyVIP();
        }
        else
        {
            Debug.LogError("[VIPPanelManager] PurchaseManager not found!");
            UpdateStatusText("Purchase system not available");
        }
    }

    private void OnRestoreButtonClicked()
    {
        Debug.Log("[VIPPanelManager] Restore button clicked");

        if (PurchaseManager.Instance != null)
        {
            UpdateStatusText("Restoring purchases...");
            PurchaseManager.Instance.RestorePurchases();
        }
    }

    private void OnPurchaseSuccess()
    {
        Debug.Log("[VIPPanelManager] Purchase successful!");
        UpdateStatusText("✅ Subscription activated! Enjoy VIP benefits!");

        // Hide panel after short delay
        Invoke(nameof(HideVIPPanel), 2f);
    }

    private void OnPurchaseFailure(string errorMessage)
    {
        Debug.LogError($"[VIPPanelManager] Purchase failed: {errorMessage}");
        UpdateStatusText($"❌ {errorMessage}");
    }

    private void OnSubscriptionChanged(bool isSubscribed)
    {
        Debug.Log($"[VIPPanelManager] Subscription changed: {isSubscribed}");
        
        // Update button visibility when subscription status changes
        UpdateButtonVisibility();
        
        if (isSubscribed)
        {
            // User just subscribed - hide the panel
            HideVIPPanel();
        }
    }

    private void UpdatePriceDisplay()
    {
        if (priceText != null && PurchaseManager.Instance != null)
        {
            string price = PurchaseManager.Instance.GetSubscriptionPrice();
            priceText.text = price;
            Debug.Log($"[VIPPanelManager] Updated price display: {price}");
        }
    }

    /// <summary>
    /// Update button visibility based on subscription status
    /// </summary>
    private void UpdateButtonVisibility()
    {
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
        
        Debug.Log($"[VIPPanelManager] Updating button visibility - isSubscribed: {isSubscribed}");
        
        // If subscribed: show "already subscribed" button, hide "start free trial" button
        // If not subscribed: show "start free trial" button, hide "already subscribed" button
        
        if (subscribeButton != null)
        {
            subscribeButton.gameObject.SetActive(!isSubscribed);
            Debug.Log($"[VIPPanelManager] Start Free Trial button active: {!isSubscribed}");
        }
        
        if (alreadySubscribedButton != null)
        {
            alreadySubscribedButton.gameObject.SetActive(isSubscribed);
            Debug.Log($"[VIPPanelManager] Already Subscribed button active: {isSubscribed}");
        }
    }

    private void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
            Debug.Log($"[VIPPanelManager] Status: {message}");
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Show VIP Panel")]
    private void DebugShowPanel()
    {
        ShowVIPPanel();
    }

    [ContextMenu("Hide VIP Panel")]
    private void DebugHidePanel()
    {
        HideVIPPanel();
    }
#endif
}
