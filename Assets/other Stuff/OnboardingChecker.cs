using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Place this on MainMenu scene to check if onboarding needs to be shown
/// If user hasn't completed onboarding, redirects to Onboarding scene
/// CRITICAL: This runs BEFORE any other MainMenu scripts to prevent UI flash
/// </summary>
[DefaultExecutionOrder(-100)] // Execute before all other scripts
public class OnboardingChecker : MonoBehaviour
{
    private const string ONBOARDING_COMPLETED_KEY = "OnboardingCompleted";
    
    [Header("UI Elements to Control")]
    [SerializeField] private Canvas mainCanvas; // The main menu canvas
    
    void Awake()
    {
        Debug.Log("[OnboardingChecker] Awake - checking onboarding status immediately");
        
        // Check onboarding status IMMEDIATELY in Awake (before first frame)
        bool onboardingCompleted = PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
        
        if (!onboardingCompleted)
        {
            // First time user - hide EVERYTHING and redirect immediately
            Debug.Log("[OnboardingChecker] First time user - hiding MainMenu and redirecting to Onboarding");
            
            // Hide main canvas completely
            if (mainCanvas != null)
            {
                mainCanvas.enabled = false;
            }
            
            // Load onboarding scene immediately (no delay)
            SceneManager.LoadScene("Onboarding");
        }
        else
        {
            // Returning user - show loading panel while MainMenu initializes
            Debug.Log("[OnboardingChecker] Returning user - will show loading panel in Start");
        }
    }
    
    void Start()
    {
        bool onboardingCompleted = PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
        
        if (onboardingCompleted)
        {
            // Check if we came through LoadingManager (which means we already showed loading screen)
            // If LoadingManager exists and was recently used, skip our loading panel
            bool skipLoadingPanel = LoadingManager.Instance != null;
            
            if (skipLoadingPanel)
            {
                Debug.Log("[OnboardingChecker] Came through LoadingManager - skipping redundant loading panel");
                
                // Show VIP panel directly for non-premium users
                StartCoroutine(ShowVIPPanelAfterDelay());
            }
            else
            {
                // First app launch or direct scene load - show loading panel
                Debug.Log("[OnboardingChecker] Direct scene load - showing loading panel");
                StartCoroutine(ShowLoadingPanelAfterFrame());
            }
        }
    }
    
    /// <summary>
    /// Show VIP panel for non-premium users without loading panel
    /// </summary>
    IEnumerator ShowVIPPanelAfterDelay()
    {
        // Small delay to let MainMenu UI settle
        yield return new WaitForSeconds(0.3f);
        
        bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
        
        if (!isSubscribed)
        {
            Debug.Log("[OnboardingChecker] User is not premium - showing VIP panel");
            
            if (VIPPanelManager.Instance != null)
            {
                VIPPanelManager.Instance.ShowVIPPanel();
            }
            else
            {
                Debug.LogWarning("[OnboardingChecker] VIPPanelManager.Instance is null - cannot show VIP panel");
            }
        }
        else
        {
            Debug.Log("[OnboardingChecker] User is premium subscriber - skipping VIP panel");
        }
    }
    
    IEnumerator ShowLoadingPanelAfterFrame()
    {
        // Wait for all Awake/Start methods to complete
        yield return null;
        
        // Now LoadingManager should be initialized
        if (LoadingManager.Instance != null && LoadingManager.Instance.loadingPanel != null)
        {
            Debug.Log("[OnboardingChecker] Showing LoadingManager loading panel");
            LoadingManager.Instance.loadingPanel.SetActive(true);
            
            // Hide after brief delay
            yield return new WaitForSeconds(0.8f);
            
            LoadingManager.Instance.loadingPanel.SetActive(false);
            Debug.Log("[OnboardingChecker] Loading panel hidden - MainMenu fully visible");
            
            // Check if we should show VIP panel for non-premium users
            yield return new WaitForSeconds(0.2f); // Small delay for smooth transition
            
            bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
            
            if (!isSubscribed)
            {
                Debug.Log("[OnboardingChecker] User is not premium - showing VIP panel");
                
                if (VIPPanelManager.Instance != null)
                {
                    VIPPanelManager.Instance.ShowVIPPanel();
                }
                else
                {
                    Debug.LogWarning("[OnboardingChecker] VIPPanelManager.Instance is null - cannot show VIP panel");
                }
            }
            else
            {
                Debug.Log("[OnboardingChecker] User is premium subscriber - skipping VIP panel");
            }
        }
        else
        {
            Debug.LogWarning("[OnboardingChecker] LoadingManager not found after waiting - skipping loading panel");
        }
    }
}
