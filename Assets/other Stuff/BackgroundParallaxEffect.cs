using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adds subtle parallax movement to background elements
/// </summary>
public class BackgroundParallaxEffect : MonoBehaviour
{
    [Header("Parallax Settings")]
    public float parallaxSpeed = 0.5f;
    public float parallaxAmount = 30f;
    
    [Header("Auto-Find Background")]
    public bool autoFindBackground = true;
    public Image backgroundImage;
    
    private Vector2 originalPosition;
    private RectTransform rectTransform;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        if (autoFindBackground && backgroundImage == null)
        {
            Transform bg = transform.Find("background");
            if (bg != null)
            {
                backgroundImage = bg.GetComponent<Image>();
                rectTransform = bg.GetComponent<RectTransform>();
            }
        }
        
        if (rectTransform != null)
        {
            originalPosition = rectTransform.anchoredPosition;
        }
    }
    
    void Update()
    {
        if (rectTransform != null)
        {
            // Create smooth circular motion
            float x = Mathf.Sin(Time.time * parallaxSpeed) * parallaxAmount;
            float y = Mathf.Cos(Time.time * parallaxSpeed * 0.7f) * parallaxAmount * 0.5f;
            
            rectTransform.anchoredPosition = originalPosition + new Vector2(x, y);
        }
    }
}
