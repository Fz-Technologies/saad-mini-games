using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HomeButton : MonoBehaviour
{
    private bool isLoadingMainMenu = false;
    private static bool isTransitioning = false; // Static flag to prevent multiple transitions
    private bool adCallbackReceived = false; // Instance variable for ad callback
    
    public void GoToMainMenu()
    {
        if (isLoadingMainMenu || isTransitioning) return; // Prevent multiple clicks
        isLoadingMainMenu = true;
        isTransitioning = true;
        
        Debug.Log("[HomeButton] HOME button clicked! Playing ad then loading MainMenu...");
        
        StartCoroutine(PlayAdThenLoadMainMenu());
    }
    
    private IEnumerator PlayAdThenLoadMainMenu()
    {
        adCallbackReceived = false;
        bool shouldProceed = false;
        
        // Request and show interstitial ad
        if (AdManager.Instance != null)
        {
            Debug.Log("[HomeButton] Requesting interstitial ad before returning to main menu");
            
            // Subscribe to ad closed event
            // Using instance variable instead of local to avoid closure issues
            System.Action onAdClosed = () => {
                // This runs on ad SDK thread - just set flag, no Unity calls
                adCallbackReceived = true;
            };
            
            // Show ad with callback
            AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
            
            // Wait for ad to finish or timeout after 20 seconds
            float timeout = 20f;
            float elapsed = 0f;
            
            Debug.Log("[HomeButton] Waiting for ad to complete or timeout...");
            while (!adCallbackReceived && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            if (adCallbackReceived)
            {
                Debug.Log("[HomeButton] Ad callback received (on main thread now)");
                shouldProceed = true;
            }
            else
            {
                Debug.Log("[HomeButton] Ad timeout - proceeding anyway");
                shouldProceed = true;
            }
            
            // Critical: Wait for Unity and ad SDK to stabilize
            Debug.Log("[HomeButton] Waiting for app to stabilize after ad...");
            yield return new WaitForSecondsRealtime(1.2f);
            
            // Additional frames for thread safety
            for (int i = 0; i < 3; i++)
            {
                yield return null;
            }
        }
        else
        {
            Debug.LogWarning("[HomeButton] AdManager not found - skipping ad");
            shouldProceed = true;
            yield return new WaitForSecondsRealtime(0.2f);
        }
        
        // Safety check
        if (!shouldProceed)
        {
            Debug.LogError("[HomeButton] Should not proceed - aborting");
            isLoadingMainMenu = false;
            isTransitioning = false;
            yield break;
        }
        
        Debug.Log("[HomeButton] Main thread stable, proceeding with cleanup and scene load");
        
        // Ensure time is not paused
        Time.timeScale = 1f;
        
        // Stop audio safely
        StopAllGameAudio();
        
        // Final wait
        yield return null;
        
        Debug.Log("[HomeButton] Loading MainMenu scene...");
        
        // Load scene
        LoadMainMenuScene();
    }
    
    private void StopAllGameAudio()
    {
        try
        {
            AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
            if (allAudioSources != null)
            {
                foreach (AudioSource audioSource in allAudioSources)
                {
                    if (audioSource != null && audioSource.isPlaying)
                    {
                        audioSource.Stop();
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[HomeButton] Error stopping audio: {e.Message}");
        }
    }
    
    private void LoadMainMenuScene()
    {
        try
        {
            if (LoadingManager.Instance != null)
            {
                LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[HomeButton] Error loading MainMenu: {e.Message}");
            // Last resort fallback
            try
            {
                SceneManager.LoadScene("MainMenu");
            }
            catch
            {
                Debug.LogError("[HomeButton] FATAL: Cannot load MainMenu");
            }
        }
        finally
        {
            isLoadingMainMenu = false;
            isTransitioning = false;
        }
    }
    
    private void OnDestroy()
    {
        isTransitioning = false;
        Debug.Log("[HomeButton] OnDestroy called");
    }
}
