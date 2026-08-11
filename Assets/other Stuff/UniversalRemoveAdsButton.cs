using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Universal "Remove Ads" button component for all games
/// - Auto-hides for VIP subscribers
/// - Directly initiates subscription purchase when clicked (no VIP panel)
/// - Instantly disappears after successful purchase
/// - Works across all 17 games
/// </summary>
[RequireComponent(typeof(Button))]
public class UniversalRemoveAdsButton : MonoBehaviour
{
    [Header("Button Settings")]
    [Tooltip("Should the button be completely hidden or just disabled for VIP users?")]
    public bool hideForVIP = true; // true = invisible, false = just disabled

    [Header("References")]
    private Button button;
    private CanvasGroup canvasGroup;
    private bool isPurchasing = false;

    private void Awake()
    {
        button = GetComponent<Button>();
        
        // Add CanvasGroup if we want to fade out instead of instant hide
        if (hideForVIP && GetComponent<CanvasGroup>() == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        // Setup button click listener
        if (button != null)
        {
            button.onClick.AddListener(OnRemoveAdsClicked);
        }

        // Update button visibility based on subscription
        UpdateButtonVisibility();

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

    /// <summary>
    /// Called when subscription status changes
    /// </summary>
    private void OnSubscriptionChanged(bool isSubscribed)
    {
        Debug.Log($"[UniversalRemoveAdsButton] Subscription changed: {isSubscribed}");
        UpdateButtonVisibility();
    }

    /// <summary>
    /// Update button visibility/state based on subscription status
    /// </summary>
    private void UpdateButtonVisibility()
    {
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();

        if (isSubscribed)
        {
            // User is VIP - hide or disable button
            if (hideForVIP)
            {
                // Make button invisible
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    canvasGroup.interactable = false;
                    canvasGroup.blocksRaycasts = false;
                }
                else
                {
                    gameObject.SetActive(false);
                }

                Debug.Log("[UniversalRemoveAdsButton] Hidden for VIP user");
            }
            else
            {
                // Just disable button
                if (button != null)
                {
                    button.interactable = false;
                }
                
                Debug.Log("[UniversalRemoveAdsButton] Disabled for VIP user");
            }
        }
        else
        {
            // User is not VIP - show and enable button
            if (hideForVIP)
            {
                // Make button visible
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 1f;
                    canvasGroup.interactable = true;
                    canvasGroup.blocksRaycasts = true;
                }
                else
                {
                    gameObject.SetActive(true);
                }

                Debug.Log("[UniversalRemoveAdsButton] Visible for non-VIP user");
            }
            else
            {
                // Enable button
                if (button != null)
                {
                    button.interactable = true;
                }
                
                Debug.Log("[UniversalRemoveAdsButton] Enabled for non-VIP user");
            }
        }
    }

    /// <summary>
    /// Called when Remove Ads button is clicked
    /// Directly initiates subscription purchase
    /// </summary>
    private void OnRemoveAdsClicked()
    {
        Debug.Log("[UniversalRemoveAdsButton] Remove Ads button clicked");

        // Prevent multiple clicks
        if (isPurchasing)
        {
            Debug.Log("[UniversalRemoveAdsButton] Purchase already in progress");
            return;
        }

        // Check subscription status
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();

        if (isSubscribed)
        {
            // User is already subscribed - this shouldn't happen if button is hidden
            Debug.Log("[UniversalRemoveAdsButton] User already subscribed - button should be hidden");
            return;
        }

        // User is not subscribed - initiate purchase directly
        InitiatePurchase();
    }

    /// <summary>
    /// Initiate subscription purchase process
    /// </summary>
    private void InitiatePurchase()
    {
        Debug.Log("[UniversalRemoveAdsButton] Initiating VIP subscription purchase");

        if (PurchaseManager.Instance == null)
        {
            Debug.LogError("[UniversalRemoveAdsButton] PurchaseManager not found! Cannot initiate purchase.");
            return;
        }

        // Set purchasing flag
        isPurchasing = true;

        // Disable button during purchase
        if (button != null)
        {
            button.interactable = false;
        }

        // Start purchase process
        PurchaseManager.Instance.BuyVIP();
    }

    /// <summary>
    /// Called when purchase succeeds
    /// </summary>
    private void OnPurchaseSuccess()
    {
        Debug.Log("[UniversalRemoveAdsButton] ✅ Purchase successful! Hiding remove ads button.");
        
        isPurchasing = false;

        // Re-enable button (it will be hidden by UpdateButtonVisibility)
        if (button != null)
        {
            button.interactable = true;
        }

        // Update visibility - button should disappear now
        UpdateButtonVisibility();
    }

    /// <summary>
    /// Called when purchase fails
    /// </summary>
    private void OnPurchaseFailure(string errorMessage)
    {
        Debug.LogWarning($"[UniversalRemoveAdsButton] ❌ Purchase failed: {errorMessage}");
        
        isPurchasing = false;

        // Re-enable button so user can try again
        if (button != null)
        {
            button.interactable = true;
        }
    }

    /// <summary>
    /// Force update visibility (call this if needed externally)
    /// </summary>
    public void RefreshVisibility()
    {
        UpdateButtonVisibility();
    }

#if UNITY_EDITOR
    [ContextMenu("Test as Non-Subscriber")]
    private void DebugTestNonSubscriber()
    {
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.DeactivateSubscription();
        }
        UpdateButtonVisibility();
    }

    [ContextMenu("Test as Subscriber")]
    private void DebugTestSubscriber()
    {
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.ActivateSubscription();
        }
        UpdateButtonVisibility();
    }

    [ContextMenu("Simulate Button Click")]
    private void DebugSimulateClick()
    {
        OnRemoveAdsClicked();
    }

    [ContextMenu("Simulate Purchase Success")]
    private void DebugSimulatePurchaseSuccess()
    {
        OnPurchaseSuccess();
    }

    [ContextMenu("Simulate Purchase Failure")]
    private void DebugSimulatePurchaseFailure()
    {
        OnPurchaseFailure("Test error message");
    }
#endif
}
