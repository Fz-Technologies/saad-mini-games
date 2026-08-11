using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;
using System;
using System.Collections;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

#if UNITY_ANDROID
    private string interstitialAdUnitId = "unused"; 
    private string rewardedAdUnitId = "unused";
#elif UNITY_IOS
    private string interstitialAdUnitId = "ca-app-pub-2734657973141340/8979851092";
    private string rewardedAdUnitId = "ca-app-pub-2734657973141340/5607582294"; // iOS test rewarded ad ID
#else
    private string interstitialAdUnitId = "unused";
    private string rewardedAdUnitId = "unused";
#endif

    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    
    [Header("Ad Frequency Settings")]
    [Tooltip("Minimum time (in seconds) between showing ads")]
    public float adCooldownTime = 30f;
    
    [Header("Ad Loading Settings")]
    [Tooltip("Auto-reload ad if it fails to load")]
    public bool autoRetryOnFailure = true;
    
    [Tooltip("Max seconds to wait before retrying failed ad load")]
    public float maxRetryDelay = 60f;
    
    [Tooltip("Show ad automatically when loaded if queued")]
    public bool autoShowWhenReady = true;
    
    private float lastAdShownTime = -999f;
    private int adAttemptCount = 0;
    private bool isLoadingAd = false;
    private bool isAdQueued = false; // Flag to show ad as soon as it's ready
    private float lastLoadAttemptTime = 0f;
    private int consecutiveLoadFailures = 0;
    
    // Game pause state
    private float previousTimeScale = 1f;
    private bool wasPausedBeforeAd = false;
    
    [Header("Debug Info")]
    public bool showDebugLogs = true;
    public bool isAdLoaded = false;
    public float timeSinceLastLoad = 0f;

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

    private void Start()
    {
        Debug.Log($"[AdManager] Initializing Google Mobile Ads SDK...");
        Debug.Log($"[AdManager] Platform: {Application.platform}");
        Debug.Log($"[AdManager] Ad Unit ID: {interstitialAdUnitId}");
        
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            Debug.Log("[AdManager] ✅ Google Mobile Ads SDK initialized successfully");
            
            // Log initialization status for each adapter
            var adapterStatusMap = initStatus.getAdapterStatusMap();
            foreach (var adapter in adapterStatusMap)
            {
                Debug.Log($"[AdManager] Adapter: {adapter.Key} | State: {adapter.Value.InitializationState} | Description: {adapter.Value.Description}");
            }
            
            LoadInterstitialAd();
            LoadRewardedAd(); // Load rewarded ad for revive functionality
        });
        
        // Start monitoring ad status
        StartCoroutine(MonitorAdStatus());
    }
    
    private void Update()
    {
        // Update debug info
        isAdLoaded = (interstitialAd != null && interstitialAd.CanShowAd());
        timeSinceLastLoad = Time.realtimeSinceStartup - lastLoadAttemptTime;
    }
    
    /// <summary>
    /// Continuously monitors ad status and ensures one is always loaded
    /// </summary>
    private IEnumerator MonitorAdStatus()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f); // Check every 5 seconds
            
            // If no interstitial ad is loaded and we're not currently loading one, load it
            if (!isLoadingAd && (interstitialAd == null || !interstitialAd.CanShowAd()))
            {
                float timeSinceLastAttempt = Time.realtimeSinceStartup - lastLoadAttemptTime;
                float retryDelay = GetRetryDelay();
                
                if (timeSinceLastAttempt >= retryDelay)
                {
                    LogDebug("No interstitial ad loaded. Auto-loading...");
                    LoadInterstitialAd();
                }
            }
            
            // Also monitor rewarded ad status
            if (rewardedAd == null || !rewardedAd.CanShowAd())
            {
                LogDebug("No rewarded ad loaded. Auto-loading...");
                LoadRewardedAd();
            }
        }
    }
    
    /// <summary>
    /// Calculate retry delay with exponential backoff
    /// </summary>
    private float GetRetryDelay()
    {
        if (consecutiveLoadFailures == 0) return 0f;
        
        // Exponential backoff: 5s, 10s, 20s, 40s, up to maxRetryDelay
        float delay = Mathf.Min(5f * Mathf.Pow(2f, consecutiveLoadFailures - 1), maxRetryDelay);
        return delay;
    }

    public void LoadInterstitialAd()
    {
        // Don't load ads for VIP subscribers
        if (!ShouldShowAds())
        {
            LogDebug("⭐ VIP user - skipping ad load");
            return;
        }

        // Prevent multiple simultaneous load attempts
        if (isLoadingAd)
        {
            LogDebug("Already loading an ad, skipping duplicate request");
            return;
        }
        
        // Clean up old ad before loading new one
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        isLoadingAd = true;
        lastLoadAttemptTime = Time.realtimeSinceStartup;
        LogDebug($"Loading interstitial ad... AdUnitID: {interstitialAdUnitId}");

        var adRequest = new AdRequest();

        InterstitialAd.Load(interstitialAdUnitId, adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                isLoadingAd = false;
                
                if (error != null || ad == null)
                {
                    consecutiveLoadFailures++;
                    Debug.LogError($"❌ Interstitial ad failed to load (attempt {consecutiveLoadFailures}): {error?.GetMessage()} | Code: {error?.GetCode()} | Domain: {error?.GetDomain()}");
                    
                    // Retry with exponential backoff
                    if (autoRetryOnFailure)
                    {
                        float retryDelay = GetRetryDelay();
                        LogDebug($"Will retry loading ad in {retryDelay:F1} seconds");
                    }
                    return;
                }

                consecutiveLoadFailures = 0; // Reset failure counter on success
                LogDebug("✅ Interstitial ad loaded successfully");

                interstitialAd = ad;

                // Register for ad events
                interstitialAd.OnAdFullScreenContentOpened += () =>
                {
                    LogDebug("Interstitial ad opened");
                    PauseGame();
                };
                
                interstitialAd.OnAdFullScreenContentClosed += () =>
                {
                    LogDebug("Interstitial ad closed by user");
                    ResumeGame();
                    isAdQueued = false;
                    // Immediately preload next ad
                    LoadInterstitialAd();
                };

                interstitialAd.OnAdFullScreenContentFailed += (AdError err) =>
                {
                    Debug.LogError($"❌ Interstitial ad failed to show: {err.GetMessage()} | Code: {err.GetCode()}");
                    ResumeGame();
                    isAdQueued = false;
                    // Try to load another ad
                    LoadInterstitialAd();
                };
                
                // If ad was queued, show it now
                if (isAdQueued && autoShowWhenReady)
                {
                    LogDebug("📢 Ad was queued - showing now that it's loaded!");
                    ShowInterstitialInternal();
                }
            });
    }

    /// <summary>
    /// Check if ads should be shown (returns false if user is VIP subscribed)
    /// </summary>
    private bool ShouldShowAds()
    {
        // Always log this check
        Debug.Log($"[AdManager] Checking if ads should show...");
        
        // Check if SubscriptionManager exists
        if (SubscriptionManager.Instance == null)
        {
            Debug.Log("[AdManager] ⚠️ SubscriptionManager.Instance is NULL - assuming non-subscriber (ads enabled)");
            return true;
        }

        // Check subscription status
        bool isSubscribed = SubscriptionManager.Instance.IsSubscribed();
        Debug.Log($"[AdManager] SubscriptionManager.IsSubscribed() = {isSubscribed}");
        
        if (isSubscribed)
        {
            Debug.Log("[AdManager] ⭐ VIP user - ads disabled");
            return false;
        }

        Debug.Log("[AdManager] ✅ Non-VIP user - ads enabled");
        return true;
    }

    /// <summary>
    /// Shows an interstitial ad with frequency capping and auto-queue if not ready
    /// </summary>
    public void ShowInterstitial()
    {
        ShowInterstitialWithCallback(null);
    }
    
    /// <summary>
    /// Shows an interstitial ad with a callback when the ad is closed
    /// Does NOT check cooldown - use for important transitions like returning to main menu
    /// </summary>
    public void ShowInterstitialWithCallback(System.Action onAdClosed)
    {
        // Check if ads should be shown (VIP users don't see ads)
        if (!ShouldShowAds())
        {
            LogDebug("⭐ VIP user - skipping ad, calling callback immediately");
            onAdClosed?.Invoke();
            return;
        }

        adAttemptCount++;
        
        // Check if ad is ready (no cooldown check for callback version)
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            LogDebug($"📺 Showing interstitial ad with callback (Attempt #{adAttemptCount})");
            ShowInterstitialInternal(onAdClosed);
        }
        else
        {
            LogDebug($"⚠️ Interstitial ad not ready. Calling callback immediately. (Attempt #{adAttemptCount})");
            
            // Queue the ad to show as soon as it's loaded (for next time)
            isAdQueued = true;
            
            // Try to load an ad if one isn't loaded or loading
            if (!isLoadingAd && interstitialAd == null)
            {
                LoadInterstitialAd();
            }
            
            // Call callback immediately since ad is not ready
            onAdClosed?.Invoke();
        }
    }
    
    /// <summary>
    /// Internal method to actually show the ad
    /// </summary>
    private void ShowInterstitialInternal(System.Action onAdClosed = null)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            LogDebug($"📺 Showing interstitial ad (Attempt #{adAttemptCount})");
            
            // Register callback for when ad closes if provided
            if (onAdClosed != null)
            {
                System.Action<AdError> onAdFailedToShow = null;
                System.Action onAdClosedHandler = null;
                
                onAdClosedHandler = () =>
                {
                    // CRITICAL: This runs on ad SDK thread, not Unity main thread
                    // Do NOT call Unity APIs (Debug.Log, LogDebug, etc.) here
                    // Just invoke the callback - logging will happen on main thread
                    onAdClosed?.Invoke();
                    // Unregister to prevent memory leaks
                    if (interstitialAd != null)
                    {
                        interstitialAd.OnAdFullScreenContentClosed -= onAdClosedHandler;
                        interstitialAd.OnAdFullScreenContentFailed -= onAdFailedToShow;
                    }
                };
                
                onAdFailedToShow = (AdError error) =>
                {
                    // CRITICAL: This also runs on ad SDK thread
                    // Do NOT call Unity APIs here
                    onAdClosed?.Invoke();
                    // Unregister to prevent memory leaks
                    if (interstitialAd != null)
                    {
                        interstitialAd.OnAdFullScreenContentClosed -= onAdClosedHandler;
                        interstitialAd.OnAdFullScreenContentFailed -= onAdFailedToShow;
                    }
                };
                
                interstitialAd.OnAdFullScreenContentClosed += onAdClosedHandler;
                interstitialAd.OnAdFullScreenContentFailed += onAdFailedToShow;
            }
            
            interstitialAd.Show();
            lastAdShownTime = Time.realtimeSinceStartup;
            isAdQueued = false;
        }
        else if (onAdClosed != null)
        {
            // Ad not available, call callback immediately
            onAdClosed?.Invoke();
        }
    }
    
    /// <summary>
    /// Force show ad without cooldown check (use sparingly)
    /// </summary>
    public void ForceShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            LogDebug("Force showing interstitial ad (bypassing cooldown)");
            interstitialAd.Show();
            lastAdShownTime = Time.realtimeSinceStartup;
        }
        else
        {
            LogDebug("Cannot force show ad - ad not ready");
        }
    }
    
    /// <summary>
    /// Check if an ad is ready to show (respecting cooldown)
    /// </summary>
    public bool IsAdReady()
    {
        float timeSinceLastAd = Time.realtimeSinceStartup - lastAdShownTime;
        bool cooldownPassed = timeSinceLastAd >= adCooldownTime;
        bool adLoaded = interstitialAd != null && interstitialAd.CanShowAd();
        
        return cooldownPassed && adLoaded;
    }
    
    private void LogDebug(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log($"[AdManager] {message}");
        }
    }

    // ==================== REWARDED AD METHODS ====================
    
    /// <summary>
    /// Load a rewarded ad for revive functionality
    /// </summary>
    public void LoadRewardedAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        Debug.Log($"[AdManager] Loading rewarded ad... AdUnitID: {rewardedAdUnitId}");

        var adRequest = new AdRequest();

        RewardedAd.Load(rewardedAdUnitId, adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError($"❌ Rewarded ad failed to load: {error?.GetMessage()}");
                    return;
                }

                Debug.Log("[AdManager] ✅ Rewarded ad loaded successfully");
                rewardedAd = ad;

                // Register callbacks
                rewardedAd.OnAdFullScreenContentOpened += () =>
                {
                    Debug.Log("[AdManager] Rewarded ad opened");
                    PauseGame();
                };
                
                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("[AdManager] Rewarded ad closed");
                    ResumeGame();
                    LoadRewardedAd(); // Preload next one
                };

                rewardedAd.OnAdFullScreenContentFailed += (AdError err) =>
                {
                    Debug.LogError($"❌ Rewarded ad failed to show: {err.GetMessage()}");
                    ResumeGame();
                    LoadRewardedAd();
                };
            });
    }

    /// <summary>
    /// Show rewarded ad with callback for reward
    /// </summary>
    /// <param name="onRewarded">Called when user earns the reward</param>
    /// <param name="onFailed">Called when ad fails or user closes without watching</param>
    public void ShowRewardedAd(System.Action onRewarded, System.Action onFailed = null)
    {
        Debug.Log($"[AdManager] ShowRewardedAd called. Ad ready: {rewardedAd != null && rewardedAd.CanShowAd()}");
        
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            Debug.Log("[AdManager] 📺 Showing rewarded ad");

            bool rewardEarned = false;
            bool callbackInvoked = false; // Prevent double callback

            System.Action closedHandler = () =>
            {
                if (callbackInvoked) return;
                callbackInvoked = true;
                
                Debug.Log($"[AdManager] Rewarded ad closed. Reward earned: {rewardEarned}");
                if (rewardEarned)
                {
                    Debug.Log("[AdManager] ✅ Calling onRewarded callback");
                    onRewarded?.Invoke();
                }
                else
                {
                    Debug.Log("[AdManager] ❌ Calling onFailed callback (no reward)");
                    onFailed?.Invoke();
                }
            };

            System.Action<AdError> failedHandler = (AdError error) =>
            {
                if (callbackInvoked) return;
                callbackInvoked = true;
                
                Debug.LogError($"[AdManager] Rewarded ad failed: {error.GetMessage()}");
                onFailed?.Invoke();
            };

            rewardedAd.OnAdFullScreenContentClosed += closedHandler;
            rewardedAd.OnAdFullScreenContentFailed += failedHandler;

            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"[AdManager] ✅ User earned reward: {reward.Type} x{reward.Amount}");
                rewardEarned = true;
            });
        }
        else
        {
            Debug.LogWarning($"[AdManager] ⚠️ Rewarded ad not ready. rewardedAd is null: {rewardedAd == null}");
            
            // Try to load the ad for next time
            if (rewardedAd == null)
            {
                Debug.Log("[AdManager] Attempting to load rewarded ad now...");
                LoadRewardedAd();
            }
            
            // Call failed callback immediately
            Debug.Log("[AdManager] Calling onFailed callback immediately");
            onFailed?.Invoke();
        }
    }

    /// <summary>
    /// Check if rewarded ad is ready to show
    /// </summary>
    public bool IsRewardedAdReady()
    {
        return rewardedAd != null && rewardedAd.CanShowAd();
    }
    
    /// <summary>
    /// Pause the game when ad is shown
    /// </summary>
    private void PauseGame()
    {
        Debug.Log("[AdManager] ⏸️ Pausing game for ad");
        
        // Save current time scale
        previousTimeScale = Time.timeScale;
        
        // Check if game was already paused
        wasPausedBeforeAd = (Time.timeScale == 0f);
        
        // Pause the game
        Time.timeScale = 0f;
        
        // Mute audio
        AudioListener.pause = true;
    }
    
    /// <summary>
    /// Resume the game when ad closes
    /// </summary>
    private void ResumeGame()
    {
        Debug.Log("[AdManager] ▶️ Resuming game after ad");
        
        // Only resume if game wasn't paused before the ad
        if (!wasPausedBeforeAd)
        {
            Time.timeScale = previousTimeScale;
            AudioListener.pause = false;
        }
        else
        {
            Debug.Log("[AdManager] Game was already paused before ad - keeping paused");
        }
    }
}