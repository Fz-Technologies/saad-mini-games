using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Professional game icon animator with smooth press feedback and scroll-aware behavior.
/// Designed for mobile touch interfaces with proper scroll detection.
/// </summary>
[RequireComponent(typeof(Button))]
public class GameIconAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Press Animation")]
    [Tooltip("Scale multiplier when pressed (0.9 = 90% of original size)")]
    public float pressScale = 0.9f;
    
    [Tooltip("Duration of press animation in seconds")]
    public float pressDuration = 0.1f;
    
    [Tooltip("Overshoot scale for bounce effect (1.08 = 108% of original size)")]
    public float bounceScale = 1.08f;
    
    [Tooltip("Duration of release bounce animation")]
    public float bounceDuration = 0.25f;
    
    [Header("Press Rotation")]
    [Tooltip("Enable subtle rotation on press")]
    public bool enableRotation = true;
    
    [Tooltip("Rotation angle in degrees")]
    public float rotationAngle = 4f;
    
    [Header("Idle Animation")]
    [Tooltip("Enable gentle breathing/pulse effect when idle")]
    public bool enableIdlePulse = true;
    
    [Tooltip("Speed of idle pulse animation")]
    public float idlePulseSpeed = 1.5f;
    
    [Tooltip("Scale range for idle pulse (0.98 to 1.02 = 98% to 102%)")]
    public Vector2 idlePulseRange = new Vector2(0.98f, 1.02f);
    
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private Button button;
    private bool isPressed = false;
    private bool isAnimating = false;
    private float idleTimeOffset;
    private ScrollAwareButton scrollAwareButton;
    
    void Awake()
    {
        button = GetComponent<Button>();
        scrollAwareButton = GetComponent<ScrollAwareButton>();
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        
        // Random offset for idle animation so all icons don't pulse in sync
        idleTimeOffset = Random.Range(0f, Mathf.PI * 2f);
    }
    
    void Update()
    {
        // Only play idle pulse when not pressed and not animating
        if (enableIdlePulse && !isPressed && !isAnimating && button != null && button.interactable)
        {
            float pulse = Mathf.Lerp(
                idlePulseRange.x, 
                idlePulseRange.y, 
                (Mathf.Sin(Time.time * idlePulseSpeed + idleTimeOffset) + 1f) * 0.5f
            );
            
            transform.localScale = originalScale * pulse;
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isPressed && button != null && button.interactable)
        {
            isPressed = true;
            StopAllCoroutines();
            StartCoroutine(PressAnimation());
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPressed)
        {
            isPressed = false;
            StopAllCoroutines();
            StartCoroutine(ReleaseAnimation());
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        // Reset to normal when pointer exits (finger moves away)
        if (isPressed)
        {
            isPressed = false;
            StopAllCoroutines();
            StartCoroutine(QuickResetAnimation());
        }
    }
    
    void OnDisable()
    {
        // Immediately reset when disabled
        isPressed = false;
        isAnimating = false;
        StopAllCoroutines();
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
    }
    
    /// <summary>
    /// Public method to force immediate reset (e.g., when panel opens)
    /// </summary>
    public void ForceReset()
    {
        isPressed = false;
        StopAllCoroutines();
        StartCoroutine(QuickResetAnimation());
    }
    
    IEnumerator PressAnimation()
    {
        isAnimating = true;
        
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.localRotation;
        Vector3 targetScale = originalScale * pressScale;
        Quaternion targetRotation = enableRotation ? 
            originalRotation * Quaternion.Euler(0, 0, rotationAngle) : 
            originalRotation;
        
        while (elapsed < pressDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / pressDuration);
            
            // Smooth ease out
            float smoothT = 1f - Mathf.Pow(1f - t, 3f);
            
            transform.localScale = Vector3.Lerp(startScale, targetScale, smoothT);
            
            if (enableRotation)
            {
                transform.localRotation = Quaternion.Lerp(startRotation, targetRotation, smoothT);
            }
            
            yield return null;
        }
        
        transform.localScale = targetScale;
        transform.localRotation = targetRotation;
        
        isAnimating = false;
    }
    
    IEnumerator ReleaseAnimation()
    {
        isAnimating = true;
        
        // Phase 1: Bounce to overshoot
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.localRotation;
        Vector3 bounceTargetScale = originalScale * bounceScale;
        Quaternion bounceTargetRotation = enableRotation ? 
            originalRotation * Quaternion.Euler(0, 0, -rotationAngle * 0.3f) : 
            originalRotation;
        
        float phase1Duration = bounceDuration * 0.5f;
        
        while (elapsed < phase1Duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / phase1Duration);
            
            // Ease out cubic
            float smoothT = 1f - Mathf.Pow(1f - t, 3f);
            
            transform.localScale = Vector3.Lerp(startScale, bounceTargetScale, smoothT);
            
            if (enableRotation)
            {
                transform.localRotation = Quaternion.Lerp(startRotation, bounceTargetRotation, smoothT);
            }
            
            yield return null;
        }
        
        // Phase 2: Settle back to normal
        elapsed = 0f;
        float phase2Duration = bounceDuration * 0.5f;
        
        while (elapsed < phase2Duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / phase2Duration);
            
            // Ease in-out
            float smoothT = t < 0.5f ? 
                2f * t * t : 
                1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
            
            transform.localScale = Vector3.Lerp(bounceTargetScale, originalScale, smoothT);
            
            if (enableRotation)
            {
                transform.localRotation = Quaternion.Lerp(bounceTargetRotation, originalRotation, smoothT);
            }
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        
        isAnimating = false;
    }
    
    IEnumerator QuickResetAnimation()
    {
        isAnimating = true;
        
        float elapsed = 0f;
        float duration = 0.15f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.localRotation;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            // Smooth ease out
            float smoothT = 1f - Mathf.Pow(1f - t, 2f);
            
            transform.localScale = Vector3.Lerp(startScale, originalScale, smoothT);
            transform.localRotation = Quaternion.Lerp(startRotation, originalRotation, smoothT);
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        
        isAnimating = false;
    }
}
