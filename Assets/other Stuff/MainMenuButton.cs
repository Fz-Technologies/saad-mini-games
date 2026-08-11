using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuButton : MonoBehaviour
{
    private bool isLoadingMainMenu = false;
    
    public void LoadMainMenu()
    {
        if (isLoadingMainMenu) return; // Prevent multiple clicks
        isLoadingMainMenu = true;
        
        // Reset time scale in case it was paused (important for games that pause on game over)
        Time.timeScale = 1f;
        
        // Play ad first, then load main menu
        StartCoroutine(PlayAdThenLoadMainMenu());
    }
    
    private IEnumerator PlayAdThenLoadMainMenu()
    {
        bool adFinished = false;
        
        // Request and show interstitial ad
        if (AdManager.Instance != null)
        {
            Debug.Log("[MainMenuButton] Requesting interstitial ad before returning to main menu");
            
            // Subscribe to ad closed event
            System.Action onAdClosed = () => {
                Debug.Log("[MainMenuButton] Ad closed, proceeding to main menu");
                adFinished = true;
            };
            
            // Show ad with callback (bypasses cooldown for main menu navigation)
            AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
            
            // Wait for ad to finish or timeout after 10 seconds
            float timeout = 10f;
            float elapsed = 0f;
            
            Debug.Log("[MainMenuButton] Waiting for ad to complete...");
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            if (adFinished)
            {
                Debug.Log("[MainMenuButton] Ad completed, now loading main menu");
            }
            else
            {
                Debug.Log("[MainMenuButton] Ad timeout or not shown, proceeding to main menu");
            }
        }
        else
        {
            // No AdManager, wait a short moment
            yield return new WaitForSecondsRealtime(0.3f);
        }
        
        // Stop and destroy any game AudioManager before loading main menu
        // This prevents game music from continuing to play in the main menu
        
        // Handle NumberConnectGame AudioManager
        var connectGameAudioManagers = FindObjectsOfType<NumberConnectGame.AudioManager>();
        foreach (var am in connectGameAudioManagers)
        {
            if (am.musicSource != null && am.musicSource.isPlaying)
            {
                am.musicSource.Stop();
            }
            Destroy(am.gameObject);
        }
        
        // Now load main menu
        Screen.orientation = ScreenOrientation.Portrait;
        
        // Use LoadingManager if available, otherwise fallback to direct scene load
        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
