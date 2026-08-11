using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Adds juicy animations to the Loading Panel
/// </summary>
public class LoadingPanelAnimations : MonoBehaviour
{
    [Header("References")]
    public GameObject loadingPanel;
    public Image loadingBarLine;
    public RectTransform loadingBackground;
    public RectTransform loadingBarBackground;
    public Text loadingText;
    
    [Header("Animation Settings")]
    public bool enablePulseEffect = false; // Disabled
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.05f;
    
    [Header("Loading Text Animation")]
    public bool enableLoadingTextAnimation = false; // Disabled
    public float dotAnimationSpeed = 0.5f;
    
    [Header("Shine Effect")]
    public bool enableShineEffect = false; // Disabled
    public float shineDuration = 1.5f;
    public Color shineColor = new Color(1f, 1f, 1f, 0.5f);
    
    [Header("Rotation Animation")]
    public bool enableRotation = false; // Disabled
    public float rotationSpeed = 50f;
    
    private string baseLoadingText = "Loading";
    private int dotCount = 0;
    private float dotTimer = 0f;
    
    private Image shineImage;
    private RectTransform loadingIconTransform;
    
    void Start()
    {
        // Auto-find references
        LoadingManager loadingManager = FindObjectOfType<LoadingManager>();
        if (loadingManager != null)
        {
            if (loadingPanel == null)
                loadingPanel = loadingManager.loadingPanel;
            if (loadingBarLine == null)
                loadingBarLine = loadingManager.loadingBarLine;
        }
        
        if (loadingPanel != null)
        {
            if (loadingBackground == null)
            {
                Transform bg = FindChildRecursive(loadingPanel.transform, "loading background");
                if (bg != null) loadingBackground = bg.GetComponent<RectTransform>();
            }
            
            if (loadingBarBackground == null)
            {
                Transform barBg = FindChildRecursive(loadingPanel.transform, "loading bar background");
                if (barBg != null) loadingBarBackground = barBg.GetComponent<RectTransform>();
            }
            
            if (loadingText == null)
            {
                Transform textObj = FindChildRecursive(loadingPanel.transform, "loading text");
                if (textObj != null) loadingText = textObj.GetComponent<Text>();
            }
        }
        
        // Create shine effect
        if (enableShineEffect && loadingBarBackground != null)
        {
            CreateShineEffect();
        }
    }
    
    void Update()
    {
        if (loadingPanel != null && loadingPanel.activeSelf)
        {
            // Pulse effect on loading bar background
            if (enablePulseEffect && loadingBarBackground != null)
            {
                float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
                loadingBarBackground.localScale = new Vector3(pulse, pulse, 1f);
            }
            
            // Animate loading text dots
            if (enableLoadingTextAnimation && loadingText != null)
            {
                AnimateLoadingText();
            }
            
            // Rotate loading icon if exists
            if (enableRotation && loadingIconTransform != null)
            {
                loadingIconTransform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            }
        }
    }
    
    void AnimateLoadingText()
    {
        dotTimer += Time.deltaTime;
        if (dotTimer >= dotAnimationSpeed)
        {
            dotTimer = 0f;
            dotCount = (dotCount + 1) % 4;
            
            string dots = new string('.', dotCount);
            loadingText.text = baseLoadingText + dots;
        }
    }
    
    void CreateShineEffect()
    {
        GameObject shineObj = new GameObject("Shine");
        shineObj.transform.SetParent(loadingBarBackground, false);
        
        RectTransform shineRect = shineObj.AddComponent<RectTransform>();
        shineRect.anchorMin = new Vector2(0, 0);
        shineRect.anchorMax = new Vector2(0, 1);
        shineRect.pivot = new Vector2(0, 0.5f);
        shineRect.anchoredPosition = Vector2.zero;
        shineRect.sizeDelta = new Vector2(100, 0);
        
        shineImage = shineObj.AddComponent<Image>();
        shineImage.color = shineColor;
        
        // Create gradient effect
        Texture2D gradientTex = new Texture2D(1, 1);
        gradientTex.SetPixel(0, 0, Color.white);
        gradientTex.Apply();
        shineImage.sprite = Sprite.Create(gradientTex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        
        StartCoroutine(AnimateShine(shineRect));
    }
    
    IEnumerator AnimateShine(RectTransform shineRect)
    {
        while (true)
        {
            if (loadingPanel != null && loadingPanel.activeSelf)
            {
                float elapsed = 0f;
                float barWidth = loadingBarBackground.sizeDelta.x;
                
                while (elapsed < shineDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / shineDuration;
                    
                    // Move shine across the bar
                    float xPos = Mathf.Lerp(-100f, barWidth + 100f, t);
                    shineRect.anchoredPosition = new Vector2(xPos, 0);
                    
                    // Fade in and out
                    float alpha = Mathf.Sin(t * Mathf.PI);
                    Color col = shineColor;
                    col.a = shineColor.a * alpha;
                    if (shineImage != null)
                        shineImage.color = col;
                    
                    yield return null;
                }
                
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                yield return null;
            }
        }
    }
    
    /// <summary>
    /// Play entrance animation when loading panel appears
    /// </summary>
    public void PlayEntranceAnimation()
    {
        // DISABLED - No animations
        // StartCoroutine(EntranceAnimationCoroutine());
    }
    
    IEnumerator EntranceAnimationCoroutine()
    {
        // Scale in loading background
        if (loadingBackground != null)
        {
            loadingBackground.localScale = Vector3.zero;
            
            float elapsed = 0f;
            float duration = 0.4f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Elastic overshoot
                float scale = Mathf.Lerp(0f, 1f, t);
                if (t > 0.7f)
                {
                    scale += Mathf.Sin((t - 0.7f) * Mathf.PI * 3f) * 0.2f * (1f - t);
                }
                
                loadingBackground.localScale = Vector3.one * scale;
                yield return null;
            }
            
            loadingBackground.localScale = Vector3.one;
        }
        
        // Fade in and slide up loading bar
        if (loadingBarBackground != null)
        {
            Vector3 originalPos = loadingBarBackground.anchoredPosition;
            loadingBarBackground.anchoredPosition = originalPos + new Vector3(0, -100, 0);
            
            CanvasGroup cg = loadingBarBackground.GetComponent<CanvasGroup>();
            if (cg == null) cg = loadingBarBackground.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            
            float elapsed = 0f;
            float duration = 0.3f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                loadingBarBackground.anchoredPosition = Vector3.Lerp(originalPos + new Vector3(0, -100, 0), originalPos, t);
                cg.alpha = t;
                
                yield return null;
            }
            
            loadingBarBackground.anchoredPosition = originalPos;
            cg.alpha = 1f;
        }
        
        // Fade in loading text
        if (loadingText != null)
        {
            Color originalColor = loadingText.color;
            Color transparent = originalColor;
            transparent.a = 0f;
            loadingText.color = transparent;
            
            float elapsed = 0f;
            float duration = 0.3f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                loadingText.color = Color.Lerp(transparent, originalColor, t);
                yield return null;
            }
            
            loadingText.color = originalColor;
        }
    }
    
    /// <summary>
    /// Play exit animation when loading completes
    /// </summary>
    public void PlayExitAnimation()
    {
        // DISABLED - No animations
        // StartCoroutine(ExitAnimationCoroutine());
    }
    
    IEnumerator ExitAnimationCoroutine()
    {
        // Scale out loading background
        if (loadingBackground != null)
        {
            float elapsed = 0f;
            float duration = 0.3f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                float scale = Mathf.Lerp(1f, 1.3f, t);
                loadingBackground.localScale = Vector3.one * scale;
                
                // Fade out
                CanvasGroup cg = loadingBackground.GetComponent<CanvasGroup>();
                if (cg == null) cg = loadingBackground.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 1f - t;
                
                yield return null;
            }
        }
        
        // Slide down and fade loading bar
        if (loadingBarBackground != null)
        {
            Vector3 originalPos = loadingBarBackground.anchoredPosition;
            CanvasGroup cg = loadingBarBackground.GetComponent<CanvasGroup>();
            if (cg == null) cg = loadingBarBackground.gameObject.AddComponent<CanvasGroup>();
            
            float elapsed = 0f;
            float duration = 0.25f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                loadingBarBackground.anchoredPosition = Vector3.Lerp(originalPos, originalPos + new Vector3(0, -100, 0), t);
                cg.alpha = 1f - t;
                
                yield return null;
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
}
