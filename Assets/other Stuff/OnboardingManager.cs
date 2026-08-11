using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class OnboardingManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject title;
    public GameObject titleNumber2;
    public GameObject titleNumber3;
    public GameObject subtitle;
    public GameObject trialStuff;
    public Button continueButton;
    
    [Header("Transition Settings")]
    public float fadeDuration = 0.5f;
    
    private int currentStep = 0;
    private CanvasGroup titleCG;
    private CanvasGroup titleNumber2CG;
    private CanvasGroup titleNumber3CG;
    private CanvasGroup subtitleCG;
    private CanvasGroup trialStuffCG;
    
    private const string ONBOARDING_COMPLETED_KEY = "OnboardingCompleted";
    
    void Awake()
    {
        // CRITICAL: Hide ALL UI elements immediately in Awake before first frame renders
        // This prevents the flash when redirecting for returning users
        if (IsOnboardingCompleted())
        {
            Debug.Log("[OnboardingManager] Onboarding completed - hiding UI immediately");
            
            // Instantly hide all UI elements
            if (title != null) title.SetActive(false);
            if (titleNumber2 != null) titleNumber2.SetActive(false);
            if (titleNumber3 != null) titleNumber3.SetActive(false);
            if (subtitle != null) subtitle.SetActive(false);
            if (trialStuff != null) trialStuff.SetActive(false);
            if (continueButton != null) continueButton.gameObject.SetActive(false);
        }
    }
    
    void Start()
    {
        // IMPORTANT: Check immediately if user has already completed onboarding
        // This prevents the onboarding UI from briefly appearing before redirect
        if (IsOnboardingCompleted())
        {
            Debug.Log("[OnboardingManager] Onboarding already completed - redirecting to MainMenu immediately");
            // Skip onboarding setup and go straight to MainMenu
            StartCoroutine(LoadMainMenuDirectly());
            return;
        }
        
        Debug.Log("[OnboardingManager] First time user - showing onboarding");
        
        // Add CanvasGroup components for smooth fading (only for assigned objects)
        if (title != null) titleCG = AddCanvasGroup(title);
        if (titleNumber2 != null) titleNumber2CG = AddCanvasGroup(titleNumber2);
        if (titleNumber3 != null) titleNumber3CG = AddCanvasGroup(titleNumber3);
        if (subtitle != null) subtitleCG = AddCanvasGroup(subtitle);
        if (trialStuff != null) trialStuffCG = AddCanvasGroup(trialStuff);
        
        // Initial state: only title visible
        if (title != null && titleCG != null) SetVisible(title, titleCG, true);
        if (titleNumber2 != null && titleNumber2CG != null) SetVisible(titleNumber2, titleNumber2CG, false);
        if (titleNumber3 != null && titleNumber3CG != null) SetVisible(titleNumber3, titleNumber3CG, false);
        if (subtitle != null && subtitleCG != null) SetVisible(subtitle, subtitleCG, false);
        if (trialStuff != null && trialStuffCG != null) SetVisible(trialStuff, trialStuffCG, false);
        
        // Setup continue button
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }
        else
        {
            Debug.LogError("[OnboardingManager] Continue button is not assigned!");
        }
    }
    
    /// <summary>
    /// Load MainMenu directly without showing onboarding (for returning users)
    /// </summary>
    IEnumerator LoadMainMenuDirectly()
    {
        // No delay - load immediately to minimize flash
        Screen.orientation = ScreenOrientation.Portrait;
        
        if (LoadingManager.Instance != null)
        {
            LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
        
        yield break;
    }

    CanvasGroup AddCanvasGroup(GameObject obj)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = obj.AddComponent<CanvasGroup>();
        }
        return cg;
    }
    
    void SetVisible(GameObject obj, CanvasGroup cg, bool visible)
    {
        obj.SetActive(visible);
        cg.alpha = visible ? 1f : 0f;
    }
    
    void OnContinueClicked()
    {
        // Mark onboarding complete on FIRST click to ensure it's saved even if user closes app
        if (currentStep == 0)
        {
            Debug.Log("[OnboardingManager] First continue click - marking onboarding as completed");
            MarkOnboardingCompleted();
        }
        
        currentStep++;
        StartCoroutine(TransitionToStep(currentStep));
    }
    
    IEnumerator TransitionToStep(int step)
    {
        continueButton.interactable = false;
        
        switch (step)
        {
            case 1:
                // Step 1: Hide Title, Show Title Number 2
                yield return StartCoroutine(FadeOut(title, titleCG));
                yield return StartCoroutine(FadeIn(titleNumber2, titleNumber2CG));
                break;
                
            case 2:
                // Step 2: Hide Title Number 2, Show Title Number 3 + Subtitle + Trial Stuff
                if (titleNumber2 != null && titleNumber2CG != null)
                {
                    yield return StartCoroutine(FadeOut(titleNumber2, titleNumber2CG));
                }
                
                if (titleNumber3 != null) titleNumber3.SetActive(true);
                if (subtitle != null) subtitle.SetActive(true);
                if (trialStuff != null) trialStuff.SetActive(true);
                
                // Collect non-null canvas groups for fade in
                System.Collections.Generic.List<CanvasGroup> groupsToFadeIn = new System.Collections.Generic.List<CanvasGroup>();
                if (titleNumber3CG != null) groupsToFadeIn.Add(titleNumber3CG);
                if (subtitleCG != null) groupsToFadeIn.Add(subtitleCG);
                if (trialStuffCG != null) groupsToFadeIn.Add(trialStuffCG);
                
                if (groupsToFadeIn.Count > 0)
                {
                    yield return StartCoroutine(FadeInMultiple(groupsToFadeIn.ToArray()));
                }
                break;
                
            case 3:
                // Step 3: Go to Main Menu (onboarding already marked complete in step 2)
                if (titleNumber3 != null && titleNumber3CG != null)
                {
                    yield return StartCoroutine(FadeOut(titleNumber3, titleNumber3CG));
                }
                if (subtitle != null && subtitleCG != null)
                {
                    yield return StartCoroutine(FadeOut(subtitle, subtitleCG));
                }
                if (trialStuff != null && trialStuffCG != null)
                {
                    yield return StartCoroutine(FadeOut(trialStuff, trialStuffCG));
                }
                
                Screen.orientation = ScreenOrientation.Portrait;
                
                if (LoadingManager.Instance != null)
                {
                    LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
                }
                else
                {
                    SceneManager.LoadScene("MainMenu");
                }
                break;
        }
        
        continueButton.interactable = true;
    }
    
    IEnumerator FadeOut(GameObject obj, CanvasGroup cg)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }
        cg.alpha = 0f;
        obj.SetActive(false);
    }
    
    IEnumerator FadeIn(GameObject obj, CanvasGroup cg)
    {
        obj.SetActive(true);
        cg.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }
        cg.alpha = 1f;
    }
    
    IEnumerator FadeInMultiple(CanvasGroup[] groups)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            foreach (CanvasGroup cg in groups)
            {
                cg.alpha = alpha;
            }
            yield return null;
        }
        foreach (CanvasGroup cg in groups)
        {
            cg.alpha = 1f;
        }
    }
    
    /// <summary>
    /// Mark onboarding as completed - it will not show again
    /// </summary>
    private void MarkOnboardingCompleted()
    {
        PlayerPrefs.SetInt(ONBOARDING_COMPLETED_KEY, 1);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Check if onboarding has been completed (for testing purposes)
    /// </summary>
    public static bool IsOnboardingCompleted()
    {
        return PlayerPrefs.GetInt(ONBOARDING_COMPLETED_KEY, 0) == 1;
    }
    
    /// <summary>
    /// Reset onboarding flag (for testing purposes - call this to see onboarding again)
    /// </summary>
    public static void ResetOnboarding()
    {
        PlayerPrefs.DeleteKey(ONBOARDING_COMPLETED_KEY);
        PlayerPrefs.Save();
    }
}
