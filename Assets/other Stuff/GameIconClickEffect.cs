using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Mobile-optimized click effect for game icons - no hover, just touch feedback
/// </summary>
[RequireComponent(typeof(Button))]
public class GameIconClickEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, ICancelHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Animation Settings")]
    public float clickScaleDown = 0.88f;
    public float clickDuration = 0.12f;
    public float bounceOvershoot = 1.12f;
    
    [Header("Rotation Effect")]
    public bool enableRotation = true;
    public float rotationAmount = 6f;
    
    [Header("Glow Effect")]
    public bool enableGlow = true;
    public Color glowColor = new Color(1f, 1f, 1f, 0.3f);
    
    [Header("Drag Threshold")]
    public float dragCancelDistance = 5f; // Lower threshold for more sensitive scroll detection
    
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private bool isPressed = false;
    private bool isDragging = false;
    private Vector2 pressPosition;
    private Button button;
    private Coroutine autoResetCoroutine;
    
    private Image glowImage;
    
    void Start()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        
        // Get button component
        button = GetComponent<Button>();
        
        // Create glow effect
        if (enableGlow)
        {
            CreateGlow();
        }
    }
    
    void OnDisable()
    {
        // CRITICAL: Reset state when disabled (when panel opens, etc.)
        ResetToNormalState();
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        // Reset when app is paused/backgrounded
        if (pauseStatus)
        {
            ResetToNormalState();
        }
    }
    
    /// <summary>
    /// Immediately reset to normal state without animation
    /// </summary>
    private void ResetToNormalState()
    {
        isPressed = false;
        isDragging = false;
        StopAllCoroutines();
        
        // Immediate reset
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        
        if (glowImage != null)
        {
            glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0);
        }
        
        // Force button to normal state
        if (button != null)
        {
            button.interactable = true;
            
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
    
    void CreateGlow()
    {
        GameObject glowObj = new GameObject("Glow");
        glowObj.transform.SetParent(transform, false);
        
        RectTransform glowRect = glowObj.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = new Vector2(20, 20);
        glowRect.anchoredPosition = Vector2.zero;
        
        glowImage = glowObj.AddComponent<Image>();
        glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0);
        glowImage.raycastTarget = false;
        
        // Move behind the icon
        glowObj.transform.SetAsFirstSibling();
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isPressed && !isDragging)
        {
            isPressed = true;
            isDragging = false;
            pressPosition = eventData.position;
            StopAllCoroutines();
            StartCoroutine(ScaleDown());
            
            if (glowImage != null)
            {
                StartCoroutine(PulseGlow());
            }
            
            // Start auto-reset timer as a safety fallback (1 second max)
            if (autoResetCoroutine != null)
            {
                StopCoroutine(autoResetCoroutine);
            }
            autoResetCoroutine = StartCoroutine(AutoResetAfterDelay(1f));
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        // Cancel auto-reset timer
        if (autoResetCoroutine != null)
        {
            StopCoroutine(autoResetCoroutine);
            autoResetCoroutine = null;
        }
        
        if (isPressed && !isDragging)
        {
            isPressed = false;
            StopAllCoroutines();
            StartCoroutine(ScaleUp());
            
            // Also force button to normal state to be extra sure
            ForceButtonStateToNormal();
        }
        else if (isDragging)
        {
            // If we were dragging, just reset
            isDragging = false;
            isPressed = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickReset());
        }
        else if (isPressed)
        {
            // Fallback: if pressed but something went wrong, reset
            isPressed = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickReset());
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        // Called when pointer leaves the button area
        if (isPressed || isDragging)
        {
            isPressed = false;
            isDragging = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickReset());
        }
    }
    
    public void OnCancel(BaseEventData eventData)
    {
        // Called when the panel opens or other UI intercepts the touch
        isPressed = false;
        isDragging = false;
        ForceButtonStateToNormal();
        StopAllCoroutines();
        StartCoroutine(QuickReset());
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Called when user starts scrolling - cancel the press immediately
        if (isPressed)
        {
            isDragging = true;
            isPressed = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickReset());
        }
        else
        {
            isDragging = true;
        }
        
        // Pass the drag event to the parent ScrollRect
        ExecuteEvents.Execute(transform.parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
        
        // IMPORTANT: Prevent button click from firing
        if (button != null)
        {
            button.interactable = false;
            StartCoroutine(ReEnableButtonAfterDrag());
        }
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // Check if drag distance exceeds threshold
        if (isPressed && !isDragging)
        {
            float dragDistance = Vector2.Distance(pressPosition, eventData.position);
            if (dragDistance > dragCancelDistance)
            {
                isDragging = true;
                isPressed = false;
                ForceButtonStateToNormal();
                StopAllCoroutines();
                StartCoroutine(QuickReset());
            }
        }
        
        // Pass the drag event to the parent ScrollRect
        ExecuteEvents.Execute(transform.parent.gameObject, eventData, ExecuteEvents.dragHandler);
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // Drag ended, make sure we're reset
        if (isPressed || isDragging)
        {
            isPressed = false;
            isDragging = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickReset());
        }
        
        // Pass the drag event to the parent ScrollRect
        ExecuteEvents.Execute(transform.parent.gameObject, eventData, ExecuteEvents.endDragHandler);
    }
    
    /// <summary>
    /// Re-enable button after drag to prevent accidental clicks
    /// </summary>
    private IEnumerator ReEnableButtonAfterDrag()
    {
        yield return new WaitForSeconds(0.2f);
        if (button != null)
        {
            button.interactable = true;
        }
    }
    
    /// <summary>
    /// Force the Button component to exit pressed state
    /// </summary>
    private void ForceButtonStateToNormal()
    {
        if (button != null)
        {
            // Create a fake exit event to force the button to leave pressed state
            PointerEventData fakePointerData = new PointerEventData(EventSystem.current);
            button.OnPointerExit(fakePointerData);
            
            // Also deselect to make absolutely sure
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
    
    /// <summary>
    /// Automatically reset button if it stays pressed for too long (safety mechanism)
    /// </summary>
    IEnumerator AutoResetAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // If still pressed after delay, force reset
        if (isPressed || isDragging)
        {
            Debug.LogWarning($"[GameIconClickEffect] Button {gameObject.name} stuck in pressed state - auto-resetting");
            ResetToNormalState();
        }
    }
    
    IEnumerator QuickReset()
    {
        // Quick reset to original state
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.localRotation;
        
        while (elapsed < 0.15f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.15f;
            
            transform.localScale = Vector3.Lerp(startScale, originalScale, t);
            transform.localRotation = Quaternion.Lerp(startRotation, originalRotation, t);
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        
        // Fade out glow
        if (glowImage != null)
        {
            glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0);
        }
    }
    
    /// <summary>
    /// Force reset the icon to normal state immediately (called when difficulty panel opens)
    /// </summary>
    public void ForceReset()
    {
        isPressed = false;
        isDragging = false;
        ForceButtonStateToNormal();
        StopAllCoroutines();
        StartCoroutine(QuickReset());
    }
    
    IEnumerator ScaleDown()
    {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = originalScale * clickScaleDown;
        
        while (elapsed < clickDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / clickDuration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            
            if (enableRotation)
            {
                float angle = Mathf.Lerp(0, rotationAmount, t);
                transform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);
            }
            
            yield return null;
        }
        
        transform.localScale = targetScale;
    }
    
    IEnumerator ScaleUp()
    {
        // Phase 1: Bounce to overshoot
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 bounceScale = originalScale * bounceOvershoot;
        
        while (elapsed < clickDuration * 1.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (clickDuration * 1.5f);
            transform.localScale = Vector3.Lerp(startScale, bounceScale, EaseOutBack(t));
            
            if (enableRotation)
            {
                float angle = Mathf.Lerp(rotationAmount, -rotationAmount * 0.2f, t);
                transform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);
            }
            
            yield return null;
        }
        
        // Phase 2: Settle back
        elapsed = 0f;
        while (elapsed < clickDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / clickDuration;
            transform.localScale = Vector3.Lerp(bounceScale, originalScale, t);
            
            if (enableRotation)
            {
                transform.localRotation = Quaternion.Lerp(
                    originalRotation * Quaternion.Euler(0, 0, -rotationAmount * 0.2f),
                    originalRotation,
                    t
                );
            }
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
    }
    
    IEnumerator PulseGlow()
    {
        // Fade in quickly
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.1f;
            Color col = glowColor;
            col.a = t * glowColor.a;
            glowImage.color = col;
            yield return null;
        }
        
        // Hold
        yield return new WaitForSeconds(0.05f);
        
        // Fade out
        elapsed = 0f;
        while (elapsed < 0.3f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.3f;
            Color col = glowColor;
            col.a = (1f - t) * glowColor.a;
            glowImage.color = col;
            yield return null;
        }
        
        glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0);
    }
    
    float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
