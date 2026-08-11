using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Adds animations to footer buttons (Settings, VIP, Main Menu)
/// </summary>
public class FooterButtonAnimations : MonoBehaviour
{
    [Header("References")]
    public Button settingsButton;
    public Button vipButton;
    public Button mainMenuButton;
    
    [Header("Animation Settings")]
    public float bounceHeight = 20f;
    public float bounceDuration = 0.5f;
    public float bounceDelay = 0.15f;
    
    [Header("Idle Animation")]
    public bool enableIdleAnimation = true;
    public float idleBounceAmount = 5f;
    public float idleBounceSpeed = 1f;
    
    private RectTransform settingsRect;
    private RectTransform vipRect;
    private RectTransform mainMenuRect;
    
    private Vector2 settingsOriginalPos;
    private Vector2 vipOriginalPos;
    private Vector2 mainMenuOriginalPos;
    
    void Start()
    {
        // Auto-find buttons
        if (settingsButton == null)
        {
            GameObject settingsObj = GameObject.Find("Canvas/settings");
            if (settingsObj != null) settingsButton = settingsObj.GetComponent<Button>();
        }
        
        if (vipButton == null)
        {
            GameObject vipObj = GameObject.Find("Canvas/Footer/VIP Panel Button ");
            if (vipObj != null) vipButton = vipObj.GetComponent<Button>();
        }
        
        if (mainMenuButton == null)
        {
            GameObject mainMenuObj = GameObject.Find("Canvas/Footer/MainMenu Button");
            if (mainMenuObj != null) mainMenuButton = mainMenuObj.GetComponent<Button>();
        }
        
        // Get rect transforms
        if (settingsButton != null) settingsRect = settingsButton.GetComponent<RectTransform>();
        if (vipButton != null) vipRect = vipButton.GetComponent<RectTransform>();
        if (mainMenuButton != null) mainMenuRect = mainMenuButton.GetComponent<RectTransform>();
        
        // Store original positions
        if (settingsRect != null) settingsOriginalPos = settingsRect.anchoredPosition;
        if (vipRect != null) vipOriginalPos = vipRect.anchoredPosition;
        if (mainMenuRect != null) mainMenuOriginalPos = mainMenuRect.anchoredPosition;
        
        // Play entrance animation
        StartCoroutine(PlayEntranceAnimation());
        
        // Add hover effects
        AddHoverEffects();
    }
    
    void Update()
    {
        if (enableIdleAnimation)
        {
            PlayIdleAnimation();
        }
    }
    
    void PlayIdleAnimation()
    {
        float time = Time.time * idleBounceSpeed;
        
        if (settingsRect != null)
        {
            float offsetY = Mathf.Sin(time) * idleBounceAmount;
            settingsRect.anchoredPosition = new Vector2(settingsOriginalPos.x, settingsOriginalPos.y + offsetY);
        }
        
        if (vipRect != null)
        {
            float offsetY = Mathf.Sin(time + Mathf.PI * 0.66f) * idleBounceAmount;
            vipRect.anchoredPosition = new Vector2(vipOriginalPos.x, vipOriginalPos.y + offsetY);
        }
        
        if (mainMenuRect != null)
        {
            float offsetY = Mathf.Sin(time + Mathf.PI * 1.33f) * idleBounceAmount;
            mainMenuRect.anchoredPosition = new Vector2(mainMenuOriginalPos.x, mainMenuOriginalPos.y + offsetY);
        }
    }
    
    IEnumerator PlayEntranceAnimation()
    {
        // Hide buttons initially
        if (settingsRect != null) settingsRect.localScale = Vector3.zero;
        if (vipRect != null) vipRect.localScale = Vector3.zero;
        if (mainMenuRect != null) mainMenuRect.localScale = Vector3.zero;
        
        yield return new WaitForSeconds(0.5f);
        
        // Bounce in one by one
        if (settingsRect != null)
        {
            StartCoroutine(BounceIn(settingsRect));
        }
        
        yield return new WaitForSeconds(bounceDelay);
        
        if (vipRect != null)
        {
            StartCoroutine(BounceIn(vipRect));
        }
        
        yield return new WaitForSeconds(bounceDelay);
        
        if (mainMenuRect != null)
        {
            StartCoroutine(BounceIn(mainMenuRect));
        }
    }
    
    IEnumerator BounceIn(RectTransform rect)
    {
        Vector2 originalPos = rect.anchoredPosition;
        Vector2 startPos = originalPos + new Vector2(0, -bounceHeight);
        rect.anchoredPosition = startPos;
        
        float elapsed = 0f;
        
        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bounceDuration;
            
            // Bounce easing
            float bounce = Mathf.Sin(t * Mathf.PI);
            float yPos = Mathf.Lerp(startPos.y, originalPos.y, t);
            
            // Add overshoot
            if (t > 0.5f)
            {
                yPos += Mathf.Sin((t - 0.5f) * Mathf.PI * 2f) * bounceHeight * 0.3f * (1f - t);
            }
            
            rect.anchoredPosition = new Vector2(originalPos.x, yPos);
            
            // Scale in
            float scale = Mathf.Lerp(0f, 1f, t);
            rect.localScale = Vector3.one * scale;
            
            yield return null;
        }
        
        rect.anchoredPosition = originalPos;
        rect.localScale = Vector3.one;
    }
    
    void AddHoverEffects()
    {
        AddButtonHoverEffect(settingsButton);
        AddButtonHoverEffect(vipButton);
        AddButtonHoverEffect(mainMenuButton);
    }
    
    void AddButtonHoverEffect(Button button)
    {
        if (button == null) return;
        
        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }
        
        // Pointer Down (touch press)
        EventTrigger.Entry pointerDown = new EventTrigger.Entry();
        pointerDown.eventID = EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { OnButtonPress(button.transform); });
        trigger.triggers.Add(pointerDown);
        
        // Pointer Up (touch release)
        EventTrigger.Entry pointerUp = new EventTrigger.Entry();
        pointerUp.eventID = EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { OnButtonRelease(button.transform); });
        trigger.triggers.Add(pointerUp);
    }
    
    void OnButtonPress(Transform button)
    {
        StartCoroutine(ButtonPressEffect(button));
    }
    
    void OnButtonRelease(Transform button)
    {
        StartCoroutine(ButtonReleaseEffect(button));
    }
    
    IEnumerator ScaleButton(Transform button, float targetScale, float duration)
    {
        Vector3 startScale = button.localScale;
        Vector3 endScale = Vector3.one * targetScale;
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            button.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }
        
        button.localScale = endScale;
    }
    
    IEnumerator ButtonPressEffect(Transform button)
    {
        Vector3 originalScale = button.localScale;
        
        // Quick squeeze
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.1f;
            button.localScale = Vector3.Lerp(originalScale, originalScale * 0.85f, t);
            yield return null;
        }
    }
    
    IEnumerator ButtonReleaseEffect(Transform button)
    {
        Vector3 originalScale = Vector3.one;
        
        // Bounce back with overshoot
        float elapsed = 0f;
        while (elapsed < 0.25f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.25f;
            float scale = Mathf.Lerp(0.85f, 1.1f, t);
            button.localScale = originalScale * scale;
            yield return null;
        }
        
        // Settle back
        elapsed = 0f;
        while (elapsed < 0.15f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.15f;
            button.localScale = Vector3.Lerp(originalScale * 1.1f, originalScale, t);
            yield return null;
        }
        
        button.localScale = originalScale;
    }
}
