using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BackToMenuButton : MonoBehaviour
{
    private bool isLoadingMainMenu = false;
    
    public void GoToMainMenu()
    {
        if (isLoadingMainMenu) return; // Prevent multiple clicks
        isLoadingMainMenu = true;
        
        Time.timeScale = 1f; // Reset time scale
        
        // Play ad first, then load main menu
        StartCoroutine(PlayAdThenLoadMainMenu());
    }
    
    private IEnumerator PlayAdThenLoadMainMenu()
    {
        bool adFinished = false;
        
        // Request and show interstitial ad
        if (AdManager.Instance != null)
        {
            Debug.Log("[BackToMenuButton] Requesting interstitial ad before returning to main menu");
            
            // Subscribe to ad closed event
            System.Action onAdClosed = () => {
                Debug.Log("[BackToMenuButton] Ad closed, proceeding to main menu");
                adFinished = true;
            };
            
            // Show ad with callback (bypasses cooldown for main menu navigation)
            AdManager.Instance.ShowInterstitialWithCallback(onAdClosed);
            
            // Wait for ad to finish or timeout after 10 seconds
            float timeout = 10f;
            float elapsed = 0f;
            
            Debug.Log("[BackToMenuButton] Waiting for ad to complete...");
            while (!adFinished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            
            if (adFinished)
            {
                Debug.Log("[BackToMenuButton] Ad completed, now loading main menu");
            }
            else
            {
                Debug.Log("[BackToMenuButton] Ad timeout or not shown, proceeding to main menu");
            }
        }
        else
        {
            // No AdManager, wait a short moment
            yield return new WaitForSecondsRealtime(0.3f);
        }
        
        // Set screen orientation for main menu
        Screen.orientation = ScreenOrientation.Portrait;
        
        // Stop all audio sources in the current scene
        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audioSource in allAudioSources)
        {
            audioSource.Stop();
        }
        
        SceneManager.LoadScene("MainMenu");
    }
}
