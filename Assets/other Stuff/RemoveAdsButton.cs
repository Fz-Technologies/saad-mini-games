using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Component for "Remove Ads" buttons in game panels
/// Auto-hides for VIP subscribers, shows VIP panel when clicked by non-subscribers
/// </summary>
[RequireComponent(typeof(Button))]
public class RemoveAdsButton : MonoBehaviour
{
    [Header("Button Settings")]
    [Tooltip("Should the button be completely hidden or just disabled for VIP users?")]
    public bool hideForVIP = true; // true = invisible, false = just disabled

    [Header("References")]
    private Button button;
    private CanvasGroup canvasGroup;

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
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.OnSubscriptionChanged -= OnSubscriptionChanged;
        }
    }

    /// <summary>
    /// Called when subscription status changes
    /// </summary>
    private void OnSubscriptionChanged(bool isSubscribed)
    {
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

                Debug.Log("[RemoveAdsButton] Hidden for VIP user");
            }
            else
            {
                // Just disable button
                if (button != null)
                {
                    button.interactable = false;
                }
                
                Debug.Log("[RemoveAdsButton] Disabled for VIP user");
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

                Debug.Log("[RemoveAdsButton] Visible for non-VIP user");
            }
            else
            {
                // Enable button
                if (button != null)
                {
                    button.interactable = true;
                }
                
                Debug.Log("[RemoveAdsButton] Enabled for non-VIP user");
            }
        }
    }

    /// <summary>
    /// Called when Remove Ads button is clicked
    /// </summary>
    private void OnRemoveAdsClicked()
    {
        Debug.Log("[RemoveAdsButton] Remove Ads button clicked");

        // Check subscription status
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();

        if (isSubscribed)
        {
            // User is already subscribed - this shouldn't happen if button is hidden
            Debug.Log("[RemoveAdsButton] User already subscribed - button should be hidden");
            return;
        }

        // User is not subscribed - return to main menu to show VIP panel
        ReturnToMainMenuAndShowVIP();
    }

    /// <summary>
    /// Return to main menu and show VIP panel
    /// VIP panel only exists in MainMenu scene
    /// </summary>
    private void ReturnToMainMenuAndShowVIP()
    {
        Debug.Log("[RemoveAdsButton] Returning to MainMenu to show VIP panel");

        // Set a flag so MainMenu knows to show VIP panel on load
        PlayerPrefs.SetInt("ShowVIPPanelOnLoad", 1);
        PlayerPrefs.Save();

        // Load MainMenu scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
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
#endif
}
