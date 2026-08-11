using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Adds juicy animations to the Difficulty Selection Panel
/// </summary>
public class DifficultyPanelAnimations : MonoBehaviour
{
    [Header("References")]
    public GameObject difficultyPanel;
    public RectTransform easyButton;
    public RectTransform mediumButton;
    public RectTransform hardButton;
    public RectTransform backButton;
    public Image panelBackground;
    
    [Header("Animation Settings")]
    public float panelFadeDuration = 0.3f;
    public float buttonSlideDuration = 0.4f;
    public float buttonSlideDistance = 1500f;
    public AnimationCurve slideInCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Idle Animation")]
    public bool enableIdleAnimation = true;
    public float idleFloatAmount = 8f;
    public float idleFloatSpeed = 1.2f;
    
    private Vector3 easyOriginalPos;
    private Vector3 mediumOriginalPos;
    private Vector3 hardOriginalPos;
    private Vector3 backOriginalPos;
    
    private Vector3 easyOriginalScale;
    private Vector3 mediumOriginalScale;
    private Vector3 hardOriginalScale;
    private Vector3 backOriginalScale;
    
    private DifficultyPanelManager panelManager;
    private bool isAnimating = false;
    
    void Start()
    {
        panelManager = GetComponent<DifficultyPanelManager>();
        
        // Auto-find references if not assigned
        if (difficultyPanel == null && panelManager != null)
        {
            difficultyPanel = panelManager.difficultyPanel;
        }
        
        if (difficultyPanel != null)
        {
            if (easyButton == null && panelManager != null && panelManager.easyButton != null)
                easyButton = panelManager.easyButton.GetComponent<RectTransform>();
            if (mediumButton == null && panelManager != null && panelManager.mediumButton != null)
                mediumButton = panelManager.mediumButton.GetComponent<RectTransform>();
            if (hardButton == null && panelManager != null && panelManager.hardButton != null)
                hardButton = panelManager.hardButton.GetComponent<RectTransform>();
            if (backButton == null && panelManager != null && panelManager.closeButton != null)
                backButton = panelManager.closeButton.GetComponent<RectTransform>();
                
            if (panelBackground == null)
                panelBackground = difficultyPanel.GetComponent<Image>();
        }
        
        // Store original positions AND scales
        StoreOriginalPositions();
        
        // Add button hover effects
        AddButtonHoverEffects();
    }
    
    void StoreOriginalPositions()
    {
        if (easyButton != null)
        {
            easyOriginalPos = new Vector3(easyButton.anchoredPosition.x, easyButton.anchoredPosition.y, 0);
            easyOriginalScale = easyButton.localScale;
        }
        if (mediumButton != null)
        {
            mediumOriginalPos = new Vector3(mediumButton.anchoredPosition.x, mediumButton.anchoredPosition.y, 0);
            mediumOriginalScale = mediumButton.localScale;
        }
        if (hardButton != null)
        {
            hardOriginalPos = new Vector3(hardButton.anchoredPosition.x, hardButton.anchoredPosition.y, 0);
            hardOriginalScale = hardButton.localScale;
        }
        if (backButton != null)
        {
            backOriginalPos = new Vector3(backButton.anchoredPosition.x, backButton.anchoredPosition.y, 0);
            backOriginalScale = backButton.localScale;
        }
    }
    
    void Update()
    {
        if (enableIdleAnimation && difficultyPanel != null && difficultyPanel.activeSelf && !isAnimating)
        {
            PlayIdleAnimation();
        }
    }
    
    void PlayIdleAnimation()
    {
        float time = Time.time * idleFloatSpeed;
        
        // Each button floats with different phase
        if (easyButton != null)
        {
            float offsetY = Mathf.Sin(time) * idleFloatAmount;
            easyButton.anchoredPosition = new Vector2(easyOriginalPos.x, easyOriginalPos.y + offsetY);
        }
        
        if (mediumButton != null)
        {
            float offsetY = Mathf.Sin(time + Mathf.PI * 0.66f) * idleFloatAmount;
            mediumButton.anchoredPosition = new Vector2(mediumOriginalPos.x, mediumOriginalPos.y + offsetY);
        }
        
        if (hardButton != null)
        {
            float offsetY = Mathf.Sin(time + Mathf.PI * 1.33f) * idleFloatAmount;
            hardButton.anchoredPosition = new Vector2(hardOriginalPos.x, hardOriginalPos.y + offsetY);
        }
    }
    
    public void ShowPanelAnimated()
    {
        if (difficultyPanel != null)
        {
            // Hide all buttons immediately BEFORE activating panel
            if (easyButton != null)
            {
                easyButton.anchoredPosition = new Vector2(easyOriginalPos.x - buttonSlideDistance, easyOriginalPos.y);
                easyButton.localScale = easyOriginalScale; // Preserve original scale
            }
            if (mediumButton != null)
            {
                mediumButton.anchoredPosition = new Vector2(mediumOriginalPos.x + buttonSlideDistance, mediumOriginalPos.y);
                mediumButton.localScale = mediumOriginalScale; // Preserve original scale
            }
            if (hardButton != null)
            {
                hardButton.anchoredPosition = new Vector2(hardOriginalPos.x - buttonSlideDistance, hardOriginalPos.y);
                hardButton.localScale = hardOriginalScale; // Preserve original scale
            }
            if (backButton != null)
            {
                backButton.localScale = Vector3.zero;
            }
            
            difficultyPanel.SetActive(true);
            
            // Reset all game icons that might be in pressed state
            ResetAllGameIcons();
            
            StartCoroutine(PlayShowAnimation());
        }
    }
    
    void ResetAllGameIcons()
    {
        // Find all game icons and reset them
        MobileGameIconAnimations[] mobileIcons = FindObjectsOfType<MobileGameIconAnimations>();
        foreach (var icon in mobileIcons)
        {
            icon.ForceReset();
        }
        
        GameIconClickEffect[] clickEffects = FindObjectsOfType<GameIconClickEffect>();
        foreach (var effect in clickEffects)
        {
            effect.ForceReset();
        }
    }
    
    /// <summary>
    /// Call this instead of hiding the panel directly
    /// </summary>
    public void HidePanelAnimated()
    {
        StartCoroutine(PlayHideAnimation());
    }
    
    IEnumerator PlayShowAnimation()
    {
        isAnimating = true;
        
        // Start with panel invisible
        if (panelBackground != null)
        {
            Color startColor = panelBackground.color;
            startColor.a = 0f;
            panelBackground.color = startColor;
        }
        
        // Fade in background quickly
        float elapsed = 0f;
        while (elapsed < panelFadeDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (panelFadeDuration * 0.5f);
            if (panelBackground != null)
            {
                Color newColor = panelBackground.color;
                newColor.a = t;
                panelBackground.color = newColor;
            }
            yield return null;
        }
        
        // Now slide in buttons from different directions
        if (easyButton != null)
        {
            StartCoroutine(SlideInFromLeft(easyButton, easyOriginalPos, 0f));
        }
        
        if (mediumButton != null)
        {
            StartCoroutine(SlideInFromRight(mediumButton, mediumOriginalPos, 0.08f));
        }
        
        if (hardButton != null)
        {
            StartCoroutine(SlideInFromLeft(hardButton, hardOriginalPos, 0.16f));
        }
        
        if (backButton != null)
        {
            StartCoroutine(ScaleInButton(backButton, 0.24f));
        }
        
        yield return new WaitForSeconds(buttonSlideDuration * 0.6f);
        isAnimating = false;
    }
    
    IEnumerator SlideInFromLeft(RectTransform button, Vector3 targetPos, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        Vector3 startPos = targetPos + new Vector3(-buttonSlideDistance, 0, 0);
        button.anchoredPosition = startPos;
        // Use the appropriate original scale for this button
        Vector3 targetScale = GetOriginalScale(button);
        button.localScale = targetScale;
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = slideInCurve.Evaluate(elapsed / buttonSlideDuration);
            
            // Smaller, subtler bounce at the end
            float bounce = 0f;
            if (t > 0.9f)
            {
                bounce = Mathf.Sin((t - 0.9f) * Mathf.PI * 10f) * 8f * (1f - t);
            }
            
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.x += bounce;
            button.anchoredPosition = pos;
            
            yield return null;
        }
        
        button.anchoredPosition = targetPos;
        button.localScale = targetScale;
    }
    
    IEnumerator SlideInFromRight(RectTransform button, Vector3 targetPos, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        Vector3 startPos = targetPos + new Vector3(buttonSlideDistance, 0, 0);
        button.anchoredPosition = startPos;
        // Use the appropriate original scale for this button
        Vector3 targetScale = GetOriginalScale(button);
        button.localScale = targetScale;
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = slideInCurve.Evaluate(elapsed / buttonSlideDuration);
            
            // Smaller, subtler bounce at the end
            float bounce = 0f;
            if (t > 0.9f)
            {
                bounce = Mathf.Sin((t - 0.9f) * Mathf.PI * 10f) * 8f * (1f - t);
            }
            
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.x -= bounce;
            button.anchoredPosition = pos;
            
            yield return null;
        }
        
        button.anchoredPosition = targetPos;
        button.localScale = targetScale;
    }
    
    IEnumerator ScaleInButton(RectTransform button, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        button.localScale = Vector3.zero;
        button.anchoredPosition = backOriginalPos;
        
        // Use the appropriate original scale for this button
        Vector3 targetScale = GetOriginalScale(button);
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (buttonSlideDuration * 0.5f);
            
            // Subtle elastic scale in - no overshoot
            float scaleFactor = Mathf.Lerp(0f, 1f, slideInCurve.Evaluate(t));
            if (t > 0.8f)
            {
                scaleFactor += Mathf.Sin((t - 0.8f) * Mathf.PI * 5f) * 0.08f * (1f - t);
            }
            
            button.localScale = targetScale * scaleFactor;
            yield return null;
        }
        
        button.localScale = targetScale;
    }
    
    Vector3 GetOriginalScale(RectTransform button)
    {
        if (button == easyButton) return easyOriginalScale;
        if (button == mediumButton) return mediumOriginalScale;
        if (button == hardButton) return hardOriginalScale;
        if (button == backButton) return backOriginalScale;
        return Vector3.one;
    }
    
    IEnumerator PlayHideAnimation()
    {
        isAnimating = true;
        
        // Slide out buttons faster
        if (easyButton != null)
        {
            StartCoroutine(SlideOutToRight(easyButton, 0f));
        }
        
        if (mediumButton != null)
        {
            StartCoroutine(SlideOutToLeft(mediumButton, 0.03f));
        }
        
        if (hardButton != null)
        {
            StartCoroutine(SlideOutToRight(hardButton, 0.06f));
        }
        
        if (backButton != null)
        {
            StartCoroutine(ScaleOutButton(backButton, 0f));
        }
        
        yield return new WaitForSeconds(buttonSlideDuration * 0.5f);
        
        // Fade out background quickly
        if (panelBackground != null)
        {
            float elapsed = 0f;
            Color startColor = panelBackground.color;
            
            while (elapsed < panelFadeDuration * 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / (panelFadeDuration * 0.5f);
                Color newColor = startColor;
                newColor.a = 1f - t;
                panelBackground.color = newColor;
                yield return null;
            }
        }
        
        if (difficultyPanel != null)
        {
            difficultyPanel.SetActive(false);
        }
        
        // Reset button positions and scales to original for next time
        if (easyButton != null)
        {
            easyButton.anchoredPosition = new Vector2(easyOriginalPos.x, easyOriginalPos.y);
            easyButton.localScale = easyOriginalScale;
        }
        if (mediumButton != null)
        {
            mediumButton.anchoredPosition = new Vector2(mediumOriginalPos.x, mediumOriginalPos.y);
            mediumButton.localScale = mediumOriginalScale;
        }
        if (hardButton != null)
        {
            hardButton.anchoredPosition = new Vector2(hardOriginalPos.x, hardOriginalPos.y);
            hardButton.localScale = hardOriginalScale;
        }
        if (backButton != null)
        {
            backButton.anchoredPosition = new Vector2(backOriginalPos.x, backOriginalPos.y);
            backButton.localScale = backOriginalScale;
        }
        
        isAnimating = false;
    }
    
    IEnumerator SlideOutToRight(RectTransform button, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        Vector3 startPos = button.anchoredPosition;
        Vector3 endPos = startPos + new Vector3(buttonSlideDistance, 0, 0);
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (buttonSlideDuration * 0.5f);
            button.anchoredPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }
    
    IEnumerator SlideOutToLeft(RectTransform button, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        Vector3 startPos = button.anchoredPosition;
        Vector3 endPos = startPos + new Vector3(-buttonSlideDistance, 0, 0);
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration * 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (buttonSlideDuration * 0.5f);
            button.anchoredPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }
    
    IEnumerator ScaleOutButton(RectTransform button, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        float elapsed = 0f;
        while (elapsed < buttonSlideDuration * 0.3f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (buttonSlideDuration * 0.3f);
            button.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t);
            yield return null;
        }
        
        button.localScale = Vector3.zero;
    }
    
    void AddButtonHoverEffects()
    {
        AddTouchEffect(easyButton);
        AddTouchEffect(mediumButton);
        AddTouchEffect(hardButton);
        AddTouchEffect(backButton);
    }
    
    void AddTouchEffect(RectTransform button)
    {
        if (button == null) return;
        
        Button btn = button.GetComponent<Button>();
        if (btn == null) return;
        
        // Add touch effect using Button's event triggers
        UnityEngine.EventSystems.EventTrigger trigger = button.gameObject.GetComponent<UnityEngine.EventSystems.EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        }
        
        // Pointer Down (touch press)
        UnityEngine.EventSystems.EventTrigger.Entry pointerDown = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerDown.eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { OnButtonPress(button); });
        trigger.triggers.Add(pointerDown);
        
        // Pointer Up (touch release)
        UnityEngine.EventSystems.EventTrigger.Entry pointerUp = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerUp.eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { OnButtonRelease(button); });
        trigger.triggers.Add(pointerUp);
    }
    
    void OnButtonPress(RectTransform button)
    {
        StartCoroutine(ButtonPressEffect(button));
    }
    
    void OnButtonRelease(RectTransform button)
    {
        StartCoroutine(ButtonReleaseEffect(button));
    }
    
    IEnumerator ButtonPressEffect(RectTransform button)
    {
        Vector3 originalScale = GetOriginalScale(button);
        
        // Quick squeeze - smaller scale
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.1f;
            button.localScale = Vector3.Lerp(originalScale, originalScale * 0.94f, t);
            yield return null;
        }
    }
    
    IEnumerator ButtonReleaseEffect(RectTransform button)
    {
        Vector3 originalScale = GetOriginalScale(button);
        
        // Gentle bounce back - no overshoot
        float elapsed = 0f;
        while (elapsed < 0.15f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.15f;
            
            // Smooth ease out with tiny bounce
            float scale = Mathf.Lerp(0.94f, 1f, t);
            if (t > 0.7f)
            {
                scale += Mathf.Sin((t - 0.7f) * Mathf.PI * 3f) * 0.02f * (1f - t);
            }
            
            button.localScale = originalScale * scale;
            yield return null;
        }
        
        button.localScale = originalScale;
    }
}
