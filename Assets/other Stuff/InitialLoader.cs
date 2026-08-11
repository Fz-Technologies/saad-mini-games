using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Initial loader - decides which scene to load based on onboarding status
/// This scene should be at Build Index 0 to prevent any flash of onboarding
/// </summary>
public class InitialLoader : MonoBehaviour
{
    private const string ONBOARDING_COMPLETED_KEY = "OnboardingCompleted";
    
    void Start()
    {
        // Immediately decide which scene to load based on onboarding status
        StartCoroutine(LoadCorrectScene());
    }
    
    IEnumerator LoadCorrectScene()
    {
        // Check onboarding status
        bool onboardingCompleted = PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
        
        Debug.Log($"[InitialLoader] Onboarding completed: {onboardingCompleted}");
        
        if (onboardingCompleted)
        {
            // Returning user - go straight to MainMenu
            Debug.Log("[InitialLoader] Loading MainMenu directly");
            Screen.orientation = ScreenOrientation.Portrait;
            
            // Load MainMenu immediately
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            // First time user - load Onboarding scene
            Debug.Log("[InitialLoader] Loading Onboarding scene");
            SceneManager.LoadScene("Onboarding");
        }
        
        yield break;
    }
}
