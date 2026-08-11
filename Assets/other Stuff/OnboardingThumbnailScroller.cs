using UnityEngine;
using System.Collections.Generic;

public class OnboardingThumbnailScroller : MonoBehaviour
{
    [Header("Scroll Settings")]
    public float scrollSpeed = 50f; // Pixels per second
    public float thumbnailWidth = 270f; // Width of each thumbnail
    public float spacing = 30f; // Space between thumbnails
    public bool scrollRight = false; // If true, scrolls right instead of left
    
    private List<RectTransform> thumbnails = new List<RectTransform>();
    private float thumbnailStep; // Width + spacing
    
    void Start()
    {
        // Get all child thumbnails
        foreach (RectTransform child in transform)
        {
            thumbnails.Add(child);
        }
        
        if (thumbnails.Count == 0)
        {
            Debug.LogWarning("No thumbnails found in row!");
            return;
        }
        
        // Calculate step (width + spacing)
        thumbnailStep = thumbnailWidth + spacing;
    }
    
    void Update()
    {
        if (thumbnails.Count == 0) return;
        
        // Determine scroll direction
        float scrollDirection = scrollRight ? 1f : -1f;
        
        // Move all thumbnails smoothly
        foreach (RectTransform thumbnail in thumbnails)
        {
            Vector2 pos = thumbnail.anchoredPosition;
            pos.x += scrollSpeed * scrollDirection * Time.deltaTime;
            thumbnail.anchoredPosition = pos;
            
            // Check if thumbnail has moved too far (off screen)
            float threshold = scrollRight ? 800f : -800f;
            bool shouldWrap = scrollRight ? (pos.x > threshold) : (pos.x < threshold);
            
            if (shouldWrap)
            {
                // Find the opposite extreme thumbnail position
                float extremeX = scrollRight ? 10000f : -10000f;
                foreach (RectTransform other in thumbnails)
                {
                    if (other != thumbnail)
                    {
                        if (scrollRight && other.anchoredPosition.x < extremeX)
                        {
                            extremeX = other.anchoredPosition.x;
                        }
                        else if (!scrollRight && other.anchoredPosition.x > extremeX)
                        {
                            extremeX = other.anchoredPosition.x;
                        }
                    }
                }
                
                // Place this thumbnail on the opposite side with proper spacing
                if (scrollRight)
                {
                    pos.x = extremeX - thumbnailStep;
                }
                else
                {
                    pos.x = extremeX + thumbnailStep;
                }
                thumbnail.anchoredPosition = pos;
            }
        }
    }
}
