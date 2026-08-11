using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Main Menu Game Juice - Adds animations and effects to main menu elements
/// </summary>
public class MainMenuGameJuice : MonoBehaviour
{
    [Header("Game Icons")]
    public List<Transform> gameIcons = new List<Transform>();
    
    [Header("Animation Settings")]
    public float iconFloatAmount = 10f;
    public float iconFloatSpeed = 2f;
    public float iconScalePulse = 0.05f;
    public float iconPulseSpeed = 1.5f;
    
    [Header("Entrance Animation")]
    public float entranceDelay = 0.1f;
    public float entranceDuration = 0.6f;
    public AnimationCurve entranceCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Particle Effects")]
    public GameObject sparkleParticlePrefab;
    
    private Dictionary<RectTransform, Vector2> originalPositions = new Dictionary<RectTransform, Vector2>();
    private Dictionary<Transform, float> randomOffsets = new Dictionary<Transform, float>();
    private bool enableFloating = false;
    
    void Start()
    {
        // Auto-find game icons if not assigned
        if (gameIcons.Count == 0)
        {
            AutoFindGameIcons();
        }
        
        // Store original positions and assign random offsets
        foreach (Transform icon in gameIcons)
        {
            if (icon != null)
            {
                RectTransform rectTransform = icon.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    originalPositions[rectTransform] = rectTransform.anchoredPosition;
                }
                randomOffsets[icon] = Random.Range(0f, Mathf.PI * 2f);
            }
        }
        
        // Start entrance animation
        StartCoroutine(PlayEntranceAnimation());
    }
    
    void AutoFindGameIcons()
    {
        GameObject content = GameObject.Find("Canvas/ScrollView/Content");
        if (content != null)
        {
            foreach (Transform child in content.transform)
            {
                if (child.name.Contains("Icon"))
                {
                    gameIcons.Add(child);
                }
            }
        }
    }
    
    void Update()
    {
        // Only run floating animation after entrance animation completes
        if (!enableFloating) return;
        
        // Continuous floating and pulsing animation
        foreach (Transform icon in gameIcons)
        {
            if (icon != null)
            {
                RectTransform rectTransform = icon.GetComponent<RectTransform>();
                if (rectTransform != null && originalPositions.ContainsKey(rectTransform))
                {
                    float offset = randomOffsets[icon];
                    
                    // Floating motion (sine wave)
                    float floatY = Mathf.Sin(Time.time * iconFloatSpeed + offset) * iconFloatAmount;
                    Vector2 targetPos = originalPositions[rectTransform] + new Vector2(0, floatY);
                    rectTransform.anchoredPosition = targetPos;
                    
                    // Subtle scale pulse
                    float pulse = 1f + Mathf.Sin(Time.time * iconPulseSpeed + offset) * iconScalePulse;
                    icon.localScale = Vector3.one * pulse;
                }
            }
        }
    }
    
    IEnumerator PlayEntranceAnimation()
    {
        // Disable floating during entrance
        enableFloating = false;
        
        // Hide all icons initially
        foreach (Transform icon in gameIcons)
        {
            if (icon != null)
            {
                icon.localScale = Vector3.zero;
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        
        // Animate each icon with delay
        for (int i = 0; i < gameIcons.Count; i++)
        {
            Transform icon = gameIcons[i];
            if (icon != null)
            {
                StartCoroutine(AnimateIconEntrance(icon));
                yield return new WaitForSeconds(entranceDelay);
            }
        }
        
        // Wait for last animation to finish
        yield return new WaitForSeconds(entranceDuration);
        
        // Enable floating animation
        enableFloating = true;
    }
    
    IEnumerator AnimateIconEntrance(Transform icon)
    {
        float elapsed = 0f;
        Vector3 startScale = Vector3.zero;
        Vector3 targetScale = Vector3.one;
        
        // Overshoot animation
        while (elapsed < entranceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / entranceDuration;
            
            // Elastic overshoot
            float scale = Mathf.Lerp(0f, 1f, entranceCurve.Evaluate(t));
            if (t > 0.7f)
            {
                scale += Mathf.Sin((t - 0.7f) * Mathf.PI * 3f) * 0.1f * (1f - t);
            }
            
            icon.localScale = targetScale * scale;
            yield return null;
        }
        
        icon.localScale = targetScale;
    }
    
    /// <summary>
    /// Call this when an icon is clicked to play click animation
    /// </summary>
    public void PlayIconClickAnimation(Transform icon)
    {
        if (icon != null)
        {
            StartCoroutine(IconClickEffect(icon));
        }
    }
    
    IEnumerator IconClickEffect(Transform icon)
    {
        Vector3 originalScale = icon.localScale;
        
        // Quick scale down
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.1f;
            icon.localScale = Vector3.Lerp(originalScale, originalScale * 0.85f, t);
            yield return null;
        }
        
        // Bounce back with overshoot
        elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.2f;
            float scale = Mathf.Lerp(0.85f, 1.1f, t);
            icon.localScale = originalScale * scale;
            yield return null;
        }
        
        // Return to normal
        elapsed = 0f;
        while (elapsed < 0.1f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.1f;
            icon.localScale = Vector3.Lerp(originalScale * 1.1f, originalScale, t);
            yield return null;
        }
        
        icon.localScale = originalScale;
    }
}
