using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.IO;

/// <summary>
/// Place this script in the very first scene that loads (typically the Onboarding scene).
/// It checks if the user has completed onboarding before and redirects them accordingly.
/// First time users: See onboarding
/// Returning users: Go straight to MainMenu
/// Uses a file marker to detect fresh installs (PlayerPrefs can persist between uninstalls)
/// </summary>
public class GameInitializer : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("The scene to load if onboarding is already completed")]
    public string mainMenuSceneName = "MainMenu";
    
    [Header("Settings")]
    [Tooltip("If true, immediately redirect to MainMenu if onboarding was completed. If false, let the onboarding scene run normally.")]
    public bool autoRedirectIfCompleted = true;
    
    private const string ONBOARDING_COMPLETED_KEY = "OnboardingCompleted";
    private const string FIRST_INSTALL_MARKER = "first_install.dat";
    
    void Awake()
    {
        // CRITICAL: If onboarding is completed, prepare for instant redirect
        // This ensures no UI flash before switching scenes
        if (autoRedirectIfCompleted && IsOnboardingCompleted())
        {
            Debug.Log("[GameInitializer] Preparing instant redirect - minimizing visible time");
            // The OnboardingManager will also hide its UI in Awake
        }
    }
    
    void Start()
    {
        Debug.Log("[GameInitializer] ========== GAME START ==========");
        Debug.Log($"[GameInitializer] Current scene: {SceneManager.GetActiveScene().name}");
        Debug.Log($"[GameInitializer] Persistent data path: {Application.persistentDataPath}");
        
        // Check if this is a fresh install
        CheckFirstInstall();
        
        bool onboardingCompleted = IsOnboardingCompleted();
        Debug.Log($"[GameInitializer] Onboarding completed status: {onboardingCompleted}");
        Debug.Log($"[GameInitializer] Auto-redirect enabled: {autoRedirectIfCompleted}");
        
        if (autoRedirectIfCompleted && onboardingCompleted)
        {
            // User has already seen onboarding, go straight to main menu
            Debug.Log("[GameInitializer] Redirecting to MainMenu...");
            StartCoroutine(LoadMainMenu());
        }
        else
        {
            Debug.Log("[GameInitializer] Allowing onboarding to run normally");
        }
        // else: Let the onboarding scene run normally (first time user)
    }
    
    /// <summary>
    /// Check if this is the first time the app is launched after install
    /// Creates a persistent file marker that survives app restarts but not uninstalls
    /// </summary>
    private void CheckFirstInstall()
    {
        string markerPath = Path.Combine(Application.persistentDataPath, FIRST_INSTALL_MARKER);
        
        // CRITICAL: Always check onboarding status FIRST before doing anything
        bool onboardingAlreadyCompleted = PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
        
        if (!File.Exists(markerPath))
        {
            if (!onboardingAlreadyCompleted)
            {
                // First install detected! This is a brand new user
                Debug.Log("[GameInitializer] First install detected - new user, onboarding will be shown");
                // Don't delete the key - it's already 0 by default
            }
            else
            {
                // Marker file missing but onboarding was completed
                // This can happen if the marker file was deleted but PlayerPrefs survived
                Debug.Log("[GameInitializer] Marker file missing but onboarding already completed - preserving user progress");
                // DO NOT reset onboarding - user already completed it!
            }
            
            // Create/recreate the marker file
            try
            {
                File.WriteAllText(markerPath, System.DateTime.Now.ToString());
                Debug.Log($"[GameInitializer] Created first install marker at: {markerPath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[GameInitializer] Failed to create install marker: {e.Message}");
            }
        }
        else
        {
            Debug.Log("[GameInitializer] Returning user detected");
        }
    }
    
    IEnumerator LoadMainMenu()
    {
        // No delay - load immediately to minimize flash
        Screen.orientation = ScreenOrientation.Portrait;
        
        // Load main menu with loading screen if available
        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.LoadSceneWithLoading(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        
        yield break;
    }
    
    /// <summary>
    /// Check if onboarding has been completed
    /// </summary>
    public static bool IsOnboardingCompleted()
    {
        return PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
    }
    
    /// <summary>
    /// Reset onboarding flag - useful for testing
    /// Call this from Unity Inspector or debug menu to see onboarding again
    /// </summary>
    [ContextMenu("Reset Onboarding (Test Mode)")]
    public void ResetOnboardingForTesting()
    {
        PlayerPrefs.DeleteKey(ONBOARDING_COMPLETED_KEY);
        PlayerPrefs.Save();
        
        // Also delete the install marker
        string markerPath = Path.Combine(Application.persistentDataPath, FIRST_INSTALL_MARKER);
        if (File.Exists(markerPath))
        {
            File.Delete(markerPath);
        }
        
        Debug.Log("Onboarding has been reset. Restart the game to see onboarding again.");
    }
    
    /// <summary>
    /// Force mark onboarding as completed - useful for testing
    /// </summary>
    [ContextMenu("Mark Onboarding Complete (Test Mode)")]
    public void ForceCompleteOnboarding()
    {
        PlayerPrefs.SetInt(ONBOARDING_COMPLETED_KEY, 1);
        PlayerPrefs.Save();
        Debug.Log("Onboarding marked as completed. Restart the game to skip to MainMenu.");
    }
}
