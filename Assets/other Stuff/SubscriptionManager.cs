using UnityEngine;
using System;

/// <summary>
/// Central manager for VIP subscription state
/// Handles subscription activation, persistence, and state queries
/// </summary>
public class SubscriptionManager : MonoBehaviour
{
    public static SubscriptionManager Instance { get; private set; }

    // PlayerPrefs key for subscription state
    private const string SUBSCRIPTION_KEY = "VIP_SUBSCRIBED";
    private const string SUBSCRIPTION_DATE_KEY = "VIP_SUBSCRIPTION_DATE";
    
    [Header("Subscription State")]
    [SerializeField] private bool isSubscribed = false;
    
    [Header("Debug Settings")]
    [Tooltip("Enable debug mode to test subscription without real purchase")]
    public bool debugMode = false;
    
    [Tooltip("Force subscription active in debug mode")]
    public bool debugForceSubscribed = false;

    // Event fired when subscription state changes
    public event Action<bool> OnSubscriptionChanged;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSubscriptionState();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Validate subscription on startup
        CheckSubscriptionStatus();
        
        LogDebug($"[SubscriptionManager] Initialized. Subscribed: {isSubscribed}");
    }

    /// <summary>
    /// Check if user has an active subscription
    /// </summary>
    public bool IsSubscribed()
    {
        // Debug mode override
        if (debugMode && debugForceSubscribed)
        {
            return true;
        }

        return isSubscribed;
    }

    /// <summary>
    /// Activate VIP subscription (called after successful purchase)
    /// </summary>
    public void ActivateSubscription()
    {
        if (isSubscribed)
        {
            LogDebug("[SubscriptionManager] Already subscribed");
            return;
        }

        isSubscribed = true;
        SaveSubscriptionState();
        
        // Store subscription date
        PlayerPrefs.SetString(SUBSCRIPTION_DATE_KEY, DateTime.Now.ToString("o"));
        PlayerPrefs.Save();

        LogDebug("[SubscriptionManager] ✅ Subscription activated!");

        // Notify all listeners
        OnSubscriptionChanged?.Invoke(true);
        
        // Show success message to user
        ShowSubscriptionSuccessMessage();
    }

    /// <summary>
    /// Deactivate subscription (for testing or if subscription expired)
    /// </summary>
    public void DeactivateSubscription()
    {
        if (!isSubscribed)
        {
            LogDebug("[SubscriptionManager] Already not subscribed");
            return;
        }

        isSubscribed = false;
        SaveSubscriptionState();

        LogDebug("[SubscriptionManager] ❌ Subscription deactivated");

        // Notify all listeners
        OnSubscriptionChanged?.Invoke(false);
    }

    /// <summary>
    /// Check and validate subscription status with IAP system
    /// </summary>
    public void CheckSubscriptionStatus()
    {
        // Load current state from PlayerPrefs
        LoadSubscriptionState();

        // TODO: Add receipt validation with backend server
        // TODO: Check subscription expiration date
        // For now, we trust local state

        LogDebug($"[SubscriptionManager] Status check: {(isSubscribed ? "Subscribed" : "Not subscribed")}");
    }

    /// <summary>
    /// Restore purchase (important for iOS)
    /// </summary>
    public void RestorePurchase()
    {
        LogDebug("[SubscriptionManager] Restoring purchases...");

        // This will be called by PurchaseManager after checking with IAP system
        // For now, just check local state
        LoadSubscriptionState();

        if (isSubscribed)
        {
            LogDebug("[SubscriptionManager] ✅ Subscription restored!");
            OnSubscriptionChanged?.Invoke(true);
        }
        else
        {
            LogDebug("[SubscriptionManager] ❌ No subscription found to restore");
        }
    }

    /// <summary>
    /// Get subscription date (when user subscribed)
    /// </summary>
    public DateTime? GetSubscriptionDate()
    {
        string dateString = PlayerPrefs.GetString(SUBSCRIPTION_DATE_KEY, "");
        if (string.IsNullOrEmpty(dateString))
        {
            return null;
        }

        try
        {
            return DateTime.Parse(dateString);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Clear all subscription data (for testing)
    /// </summary>
    public void ClearSubscriptionData()
    {
        PlayerPrefs.DeleteKey(SUBSCRIPTION_KEY);
        PlayerPrefs.DeleteKey(SUBSCRIPTION_DATE_KEY);
        PlayerPrefs.Save();
        
        isSubscribed = false;

        LogDebug("[SubscriptionManager] 🗑️ Subscription data cleared");

        OnSubscriptionChanged?.Invoke(false);
    }

    // Save subscription state to PlayerPrefs
    private void SaveSubscriptionState()
    {
        PlayerPrefs.SetInt(SUBSCRIPTION_KEY, isSubscribed ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Load subscription state from PlayerPrefs
    private void LoadSubscriptionState()
    {
        isSubscribed = PlayerPrefs.GetInt(SUBSCRIPTION_KEY, 0) == 1;
    }

    // Show success message to user
    private void ShowSubscriptionSuccessMessage()
    {
        // TODO: Show a nice UI message
        Debug.Log("🎉 Welcome to VIP! All premium games unlocked and ads removed!");
    }

    // Debug logging
    private void LogDebug(string message)
    {
        if (debugMode)
        {
            Debug.Log(message);
        }
    }

    // Editor helper methods
#if UNITY_EDITOR
    [ContextMenu("Activate Subscription (Debug)")]
    private void DebugActivateSubscription()
    {
        ActivateSubscription();
    }

    [ContextMenu("Deactivate Subscription (Debug)")]
    private void DebugDeactivateSubscription()
    {
        DeactivateSubscription();
    }

    [ContextMenu("Clear Subscription Data (Debug)")]
    private void DebugClearSubscriptionData()
    {
        ClearSubscriptionData();
    }

    [ContextMenu("Check Subscription Status")]
    private void DebugCheckSubscriptionStatus()
    {
        Debug.Log($"Subscription Status: {(IsSubscribed() ? "✅ SUBSCRIBED" : "❌ NOT SUBSCRIBED")}");
        var date = GetSubscriptionDate();
        if (date.HasValue)
        {
            Debug.Log($"Subscribed since: {date.Value:yyyy-MM-dd HH:mm:ss}");
        }
    }
#endif
}
