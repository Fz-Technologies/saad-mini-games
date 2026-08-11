using UnityEngine;
using UnityEngine.Purchasing;
using System;

public class PurchaseManager : MonoBehaviour, IDetailedStoreListener
{
    public static PurchaseManager Instance { get; private set; }

    public const string VIP_SUB = "minipro.weekly";

    private IStoreController controller;
    private IExtensionProvider extensions;

    [Header("Purchase State")]
    [SerializeField] private bool isInitialized = false;
    [SerializeField] private bool isPurchasing = false;

    [Header("Debug Settings")]
    public bool debugMode = false;

    // Events
    public event Action OnPurchaseSuccess;
    public event Action<string> OnPurchaseFailure;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitializePurchasing();
    }

    public void InitializePurchasing()
    {
        if (isInitialized)
        {
            LogDebug("[PurchaseManager] Already initialized");
            return;
        }

        LogDebug("[PurchaseManager] Initializing Unity IAP...");

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        // Add subscription product
        builder.AddProduct(VIP_SUB, ProductType.Subscription);

        UnityPurchasing.Initialize(this, builder);
    }

    /// <summary>
    /// Start the VIP subscription purchase flow
    /// </summary>
    public void BuyVIP()
    {
        if (isPurchasing)
        {
            LogDebug("[PurchaseManager] Purchase already in progress");
            return;
        }

        if (!isInitialized)
        {
            Debug.LogError("[PurchaseManager] Cannot purchase - IAP not initialized");
            OnPurchaseFailure?.Invoke("Store not ready. Please try again.");
            return;
        }

        if (controller == null)
        {
            Debug.LogError("[PurchaseManager] Cannot purchase - controller is null");
            OnPurchaseFailure?.Invoke("Store not ready. Please try again.");
            return;
        }

        // Check if already subscribed
        if (SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed())
        {
            LogDebug("[PurchaseManager] User already subscribed");
            OnPurchaseFailure?.Invoke("You are already subscribed!");
            return;
        }

        LogDebug("[PurchaseManager] Initiating purchase for VIP subscription...");
        isPurchasing = true;

        controller.InitiatePurchase(VIP_SUB);
    }

    /// <summary>
    /// Restore previous purchases (important for iOS)
    /// </summary>
    public void RestorePurchases()
    {
        if (!isInitialized)
        {
            Debug.LogError("[PurchaseManager] Cannot restore - IAP not initialized");
            return;
        }

        LogDebug("[PurchaseManager] Restoring purchases...");

#if UNITY_IOS
        if (extensions != null)
        {
            var apple = extensions.GetExtension<IAppleExtensions>();
            apple.RestoreTransactions((result, message) =>
            {
                if (result)
                {
                    LogDebug("[PurchaseManager] ✅ Restore successful!");
                }
                else
                {
                    Debug.LogError($"[PurchaseManager] ❌ Restore failed: {message}");
                }
            });
        }
#else
        LogDebug("[PurchaseManager] Restore purchases is only available on iOS");
#endif
    }

    /// <summary>
    /// Get subscription product price
    /// </summary>
    public string GetSubscriptionPrice()
    {
        if (controller == null || !isInitialized)
        {
            return "$4.99/month"; // Fallback price
        }

        Product product = controller.products.WithID(VIP_SUB);
        if (product != null && product.availableToPurchase)
        {
            return product.metadata.localizedPriceString;
        }

        return "$4.99/month"; // Fallback price
    }

    /// <summary>
    /// Check if product is available for purchase
    /// </summary>
    public bool IsProductAvailable()
    {
        if (controller == null || !isInitialized)
        {
            return false;
        }

        Product product = controller.products.WithID(VIP_SUB);
        return product != null && product.availableToPurchase;
    }

    // ===== IStoreListener Implementation =====

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        isPurchasing = false;

        if (args.purchasedProduct.definition.id == VIP_SUB)
        {
            LogDebug("[PurchaseManager] ✅ Purchase successful!");

            // Activate subscription through SubscriptionManager
            if (SubscriptionManager.Instance != null)
            {
                SubscriptionManager.Instance.ActivateSubscription();
            }

            // Notify listeners
            OnPurchaseSuccess?.Invoke();

            return PurchaseProcessingResult.Complete;
        }

        return PurchaseProcessingResult.Complete;
    }

    public void OnInitialized(IStoreController storeController, IExtensionProvider extensionProvider)
    {
        controller = storeController;
        extensions = extensionProvider;
        isInitialized = true;

        LogDebug("[PurchaseManager] ✅ Unity IAP initialized successfully");

        // Check if user already owns the subscription
        CheckExistingSubscription();
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        isInitialized = false;
        Debug.LogError($"[PurchaseManager] ❌ IAP Initialization failed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        isInitialized = false;
        Debug.LogError($"[PurchaseManager] ❌ IAP Initialization failed: {error} - {message}");
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failure)
    {
        isPurchasing = false;
        
        string errorMessage = $"Purchase failed: {failure.reason}";
        Debug.LogError($"[PurchaseManager] ❌ {errorMessage}");

        // User-friendly error messages
        string userMessage = failure.reason switch
        {
            PurchaseFailureReason.UserCancelled => "Purchase cancelled",
            PurchaseFailureReason.PaymentDeclined => "Payment declined. Please check your payment method.",
            PurchaseFailureReason.ProductUnavailable => "Product unavailable. Please try again later.",
            PurchaseFailureReason.PurchasingUnavailable => "Purchasing is unavailable on this device.",
            _ => "Purchase failed. Please try again."
        };

        OnPurchaseFailure?.Invoke(userMessage);
    }

    // Legacy interface method for older Unity IAP versions
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        isPurchasing = false;
        
        string errorMessage = $"Purchase failed: {failureReason}";
        Debug.LogError($"[PurchaseManager] ❌ {errorMessage}");

        // User-friendly error messages
        string userMessage = failureReason switch
        {
            PurchaseFailureReason.UserCancelled => "Purchase cancelled",
            PurchaseFailureReason.PaymentDeclined => "Payment declined. Please check your payment method.",
            PurchaseFailureReason.ProductUnavailable => "Product unavailable. Please try again later.",
            PurchaseFailureReason.PurchasingUnavailable => "Purchasing is unavailable on this device.",
            _ => "Purchase failed. Please try again."
        };

        OnPurchaseFailure?.Invoke(userMessage);
    }

    // Check if user already has an active subscription
    private void CheckExistingSubscription()
    {
        if (controller == null) return;

        Product product = controller.products.WithID(VIP_SUB);
        if (product != null && product.hasReceipt)
        {
            LogDebug("[PurchaseManager] User has existing subscription receipt");

            // Activate subscription if not already active
            if (SubscriptionManager.Instance != null && !SubscriptionManager.Instance.IsSubscribed())
            {
                LogDebug("[PurchaseManager] Restoring existing subscription...");
                SubscriptionManager.Instance.ActivateSubscription();
            }
        }
    }

    private void LogDebug(string message)
    {
        if (debugMode)
        {
            Debug.Log(message);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Test Purchase (Debug)")]
    private void DebugTestPurchase()
    {
        if (SubscriptionManager.Instance != null)
        {
            SubscriptionManager.Instance.ActivateSubscription();
        }
    }

    [ContextMenu("Get Subscription Price")]
    private void DebugGetPrice()
    {
        Debug.Log($"Subscription Price: {GetSubscriptionPrice()}");
    }
#endif
}
