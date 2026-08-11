using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

[DefaultExecutionOrder(-200)] // Execute BEFORE OnboardingChecker (-100)
public class LoadingManager : MonoBehaviour
{
    public static LoadingManager Instance { get; private set; }
    
    public GameObject loadingPanel;
    public Image loadingBarLine;
    public float loadingDuration = 2f;
    
    private bool isLoading = false;
    private LoadingPanelAnimations animations;
    private static bool hasShownVIPPanelOnLaunch = false; // Track if VIP panel shown this session
    
    void Awake()
    {
        // Make this persist across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Fix loading panel setup programmatically
            FixLoadingPanelSetup();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        
        animations = GetComponent<LoadingPanelAnimations>();
    }
    
    void FixLoadingPanelSetup()
    {
        if (loadingPanel == null) return;
        
        // Ensure Loading Panel has its own Canvas
        Canvas canvas = loadingPanel.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = loadingPanel.AddComponent<Canvas>();
        }
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        
        // Ensure CanvasScaler with portrait settings
        UnityEngine.UI.CanvasScaler scaler = loadingPanel.GetComponent<UnityEngine.UI.CanvasScaler>();
        if (scaler == null)
        {
            scaler = loadingPanel.AddComponent<UnityEngine.UI.CanvasScaler>();
        }
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        
        // Ensure GraphicRaycaster
        if (loadingPanel.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
        {
            loadingPanel.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        
        // Fix RectTransform to stretch full screen
        RectTransform panelRect = loadingPanel.GetComponent<RectTransform>();
        if (panelRect != null)
        {
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = Vector2.zero;
            panelRect.localScale = Vector3.one;
        }
        
        // Fix all loading UI elements positions
        FixLoadingUIElements();
    }
    
    void FixLoadingUIElements()
    {
        if (loadingPanel == null) return;
        
        // Fix loading background - anchor to bottom center
        Transform loadingBg = FindChildRecursive(loadingPanel.transform, "loading background");
        if (loadingBg != null)
        {
            RectTransform bgRect = loadingBg.GetComponent<RectTransform>();
            if (bgRect != null)
            {
                bgRect.anchorMin = new Vector2(0.5f, 0f);
                bgRect.anchorMax = new Vector2(0.5f, 0f);
                bgRect.pivot = new Vector2(0.5f, 0f);
                bgRect.anchoredPosition = new Vector2(0, 150);
                bgRect.sizeDelta = new Vector2(776, 208);
            }
        }
        
        // Fix loading bar background
        Transform loadingBarBg = FindChildRecursive(loadingPanel.transform, "loading bar background");
        if (loadingBarBg != null)
        {
            RectTransform bgRect = loadingBarBg.GetComponent<RectTransform>();
            if (bgRect != null)
            {
                bgRect.anchorMin = new Vector2(0.5f, 0f);
                bgRect.anchorMax = new Vector2(0.5f, 0f);
                bgRect.pivot = new Vector2(0.5f, 0.5f);
                bgRect.anchoredPosition = new Vector2(0, 250);
                bgRect.sizeDelta = new Vector2(668, 61);
            }
        }
        
        // Fix loading bar line
        Transform loadingBarLine = FindChildRecursive(loadingPanel.transform, "loading bar line");
        if (loadingBarLine != null)
        {
            RectTransform lineRect = loadingBarLine.GetComponent<RectTransform>();
            if (lineRect != null)
            {
                lineRect.anchorMin = new Vector2(0.5f, 0f);
                lineRect.anchorMax = new Vector2(0.5f, 0f);
                lineRect.pivot = new Vector2(0.5f, 0.5f);
                lineRect.anchoredPosition = new Vector2(0, 250);
                lineRect.sizeDelta = new Vector2(668, 61);
            }
        }
        
        // Fix loading text
        Transform loadingText = FindChildRecursive(loadingPanel.transform, "loading text");
        if (loadingText != null)
        {
            RectTransform textRect = loadingText.GetComponent<RectTransform>();
            if (textRect != null)
            {
                textRect.anchorMin = new Vector2(0.5f, 0f);
                textRect.anchorMax = new Vector2(0.5f, 0f);
                textRect.pivot = new Vector2(0.5f, 0.5f);
                textRect.anchoredPosition = new Vector2(0, 306);
                textRect.sizeDelta = new Vector2(199, 45);
            }
        }
    }
    
    Transform FindChildRecursive(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;
            
            Transform result = FindChildRecursive(child, name);
            if (result != null)
                return result;
        }
        return null;
    }
    
    public void LoadSceneWithLoading(string sceneName)
    {
        Debug.Log($"[LoadingManager] LoadSceneWithLoading called for: {sceneName}");
        Debug.Log($"[LoadingManager] isLoading: {isLoading}");
        
        if (!isLoading)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }
        else
        {
            Debug.LogWarning("[LoadingManager] Already loading a scene, ignoring request");
        }
    }
    
    IEnumerator LoadSceneAsync(string sceneName)
    {
        Debug.Log($"[LoadingManager] LoadSceneAsync started for: {sceneName}");
        isLoading = true;
        
        // Show loading panel
        if (loadingPanel != null)
        {
            Debug.Log("[LoadingManager] Showing loading panel");
            loadingPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("[LoadingManager] Loading panel is NULL!");
        }
        
        // Reset loading bar to 0
        if (loadingBarLine != null)
        {
            loadingBarLine.fillAmount = 0f;
        }
        
        // Wait multiple frames to ensure UI updates properly
        yield return null;
        yield return null;
        
        Debug.Log($"[LoadingManager] Starting async load of scene: {sceneName}");
        
        // Start loading the scene asynchronously
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;
        
        float elapsedTime = 0f;
        
        // Animate loading bar for the full duration regardless of actual load time
        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.unscaledDeltaTime; // Use unscaledDeltaTime to avoid time scale issues
            float progress = Mathf.Clamp01(elapsedTime / loadingDuration);
            
            if (loadingBarLine != null)
            {
                loadingBarLine.fillAmount = progress;
            }
            
            yield return null;
        }
        
        Debug.Log("[LoadingManager] Loading animation complete");
        
        // Ensure bar is full
        if (loadingBarLine != null)
        {
            loadingBarLine.fillAmount = 1f;
        }
        
        yield return new WaitForSecondsRealtime(0.2f);
        
        Debug.Log($"[LoadingManager] Activating scene: {sceneName}");
        
        // Activate the scene
        asyncLoad.allowSceneActivation = true;
        
        // Wait for scene to fully load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        Debug.Log($"[LoadingManager] Scene {sceneName} loaded successfully");
        
        // Hide loading panel
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        
        isLoading = false;
    }
    
    public void ShowLoadingPanel()
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            if (loadingBarLine != null)
            {
                loadingBarLine.fillAmount = 0f;
            }
            StartCoroutine(AnimateLoadingBar());
        }
    }
    
    IEnumerator AnimateLoadingBar()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / loadingDuration);
            
            if (loadingBarLine != null)
            {
                loadingBarLine.fillAmount = progress;
            }
            
            yield return null;
        }
        
        // Ensure bar is full
        if (loadingBarLine != null)
        {
            loadingBarLine.fillAmount = 1f;
        }
        
        yield return new WaitForSeconds(0.2f);
        
        // Hide loading panel
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
}
