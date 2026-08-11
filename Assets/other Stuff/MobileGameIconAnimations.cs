using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Mobile-optimized game icon animations - no hover effects, just touch feedback
/// </summary>
public class MobileGameIconAnimations : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, ICancelHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Idle Animation")]
    public bool enableIdlePulse = true;
    public float pulseSpeed = 2f;
    public float pulseMinScale = 0.95f;
    public float pulseMaxScale = 1.05f;
    
    [Header("Touch Feedback")]
    public float pressDuration = 0.1f;
    public float pressScale = 0.85f;
    public float releaseDuration = 0.3f;
    public float bounceOvershoot = 1.15f;
    
    [Header("Rotation Effect")]
    public bool enableRotationOnPress = true;
    public float rotationAmount = 8f;
    
    [Header("Particle Effect")]
    public bool spawnParticlesOnPress = true;
    public int particleCount = 12;
    public float particleSpeed = 300f;
    public Color particleColor = new Color(1f, 0.85f, 0.2f);
    
    [Header("Drag Threshold")]
    public float dragCancelDistance = 10f; // Cancel press if finger moves more than this
    
    private Vector3 originalScale;
    private Quaternion originalRotation;
    private float idleOffset;
    private bool isPressed = false;
    private bool isAnimating = false;
    private bool isDragging = false;
    private Vector2 pressPosition;
    private Button button;
    
    private UIParticleEffects particleSystem;
    
    void Start()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        
        // Get button component
        button = GetComponent<Button>();
        
        // Random offset for idle animation
        idleOffset = Random.Range(0f, Mathf.PI * 2f);
        
        // Find particle system
        particleSystem = FindObjectOfType<UIParticleEffects>();
    }
    
    void Update()
    {
        // Idle pulse animation (doesn't affect position, only scale)
        if (enableIdlePulse && !isPressed && !isAnimating)
        {
            float pulse = Mathf.Lerp(pulseMinScale, pulseMaxScale, 
                (Mathf.Sin(Time.time * pulseSpeed + idleOffset) + 1f) * 0.5f);
            transform.localScale = originalScale * pulse;
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isPressed && !isDragging)
        {
            isPressed = true;
            isDragging = false;
            pressPosition = eventData.position;
            StopAllCoroutines();
            StartCoroutine(PressAnimation());
            
            // Spawn particles
            if (spawnParticlesOnPress)
            {
                SpawnTapParticles();
            }
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPressed && !isDragging)
        {
            isPressed = false;
            StopAllCoroutines();
            StartCoroutine(ReleaseAnimation());
        }
        else if (isDragging)
        {
            // If we were dragging, just reset
            isDragging = false;
            isPressed = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickResetAnimation());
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
            StartCoroutine(QuickResetAnimation());
        }
    }
    
    public void OnCancel(BaseEventData eventData)
    {
        // Called when the panel opens or other UI intercepts the touch
        if (isPressed || isDragging)
        {
            isPressed = false;
            isDragging = false;
            ForceButtonStateToNormal();
            StopAllCoroutines();
            StartCoroutine(QuickResetAnimation());
        }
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
            StartCoroutine(QuickResetAnimation());
        }
        
        // Pass the drag event to the parent ScrollRect
        ExecuteEvents.Execute(transform.parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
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
                StartCoroutine(QuickResetAnimation());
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
            StartCoroutine(QuickResetAnimation());
        }
        
        // Pass the drag event to the parent ScrollRect
        ExecuteEvents.Execute(transform.parent.gameObject, eventData, ExecuteEvents.endDragHandler);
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
    
    IEnumerator QuickResetAnimation()
    {
        // Quick reset to original state without bounce
        isAnimating = true;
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
        isAnimating = false;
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
        StartCoroutine(QuickResetAnimation());
    }
    
    IEnumerator PressAnimation()
    {
        isAnimating = true;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = originalScale * pressScale;
        
        while (elapsed < pressDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pressDuration;
            
            // Scale down
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            
            // Rotate
            if (enableRotationOnPress)
            {
                float angle = Mathf.Lerp(0, rotationAmount, t);
                transform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);
            }
            
            yield return null;
        }
        
        transform.localScale = targetScale;
        isAnimating = false;
    }
    
    IEnumerator ReleaseAnimation()
    {
        isAnimating = true;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.localRotation;
        
        // Phase 1: Bounce to overshoot
        while (elapsed < releaseDuration * 0.6f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (releaseDuration * 0.6f);
            
            // Ease out elastic
            float scale = Mathf.Lerp(pressScale, bounceOvershoot, EaseOutElastic(t));
            transform.localScale = originalScale * scale;
            
            // Rotate back
            if (enableRotationOnPress)
            {
                float angle = Mathf.Lerp(rotationAmount, -rotationAmount * 0.3f, t);
                transform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);
            }
            
            yield return null;
        }
        
        // Phase 2: Settle to normal
        elapsed = 0f;
        while (elapsed < releaseDuration * 0.4f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (releaseDuration * 0.4f);
            
            float scale = Mathf.Lerp(bounceOvershoot, 1f, t);
            transform.localScale = originalScale * scale;
            
            if (enableRotationOnPress)
            {
                transform.localRotation = Quaternion.Lerp(
                    originalRotation * Quaternion.Euler(0, 0, -rotationAmount * 0.3f),
                    originalRotation,
                    t
                );
            }
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        transform.localRotation = originalRotation;
        isAnimating = false;
    }
    
    float EaseOutElastic(float t)
    {
        float p = 0.3f;
        return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - p / 4f) * (2f * Mathf.PI) / p) + 1f;
    }
    
    void SpawnTapParticles()
    {
        if (particleSystem != null)
        {
            particleSystem.SpawnSparkles(transform.position);
        }
        else
        {
            // Create simple particles locally
            for (int i = 0; i < particleCount; i++)
            {
                GameObject particle = new GameObject("TapParticle");
                particle.transform.SetParent(transform.parent, false);
                particle.transform.position = transform.position;
                
                RectTransform rect = particle.AddComponent<RectTransform>();
                rect.sizeDelta = new Vector2(15, 15);
                
                Image image = particle.AddComponent<Image>();
                image.color = particleColor;
                
                float angle = (360f / particleCount) * i + Random.Range(-15f, 15f);
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );
                
                StartCoroutine(AnimateParticle(rect, direction));
            }
        }
    }
    
    IEnumerator AnimateParticle(RectTransform particle, Vector2 direction)
    {
        float lifetime = 0.6f;
        float elapsed = 0f;
        Vector3 startPos = particle.position;
        Image image = particle.GetComponent<Image>();
        Color startColor = particleColor;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Move outward with deceleration
            float distance = particleSpeed * elapsed * (1f - t * 0.7f);
            particle.position = startPos + (Vector3)(direction * distance);
            
            // Fade out
            if (image != null)
            {
                Color col = startColor;
                col.a = 1f - t;
                image.color = col;
            }
            
            // Scale down
            particle.localScale = Vector3.one * (1f - t * 0.5f);
            
            yield return null;
        }
        
        Destroy(particle.gameObject);
    }
}
