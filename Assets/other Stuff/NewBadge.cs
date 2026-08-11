using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple badge component that displays a sprite at a specific position
/// Attach to game cards to show "New" or other badges
/// </summary>
public class NewBadge : MonoBehaviour
{
    [Header("Badge Settings")]
    [Tooltip("Badge sprite to display")]
    public Sprite badgeSprite;

    private Image badgeImage;

    private void Awake()
    {
        SetupBadge();
    }

    /// <summary>
    /// Create the badge Image component if sprite is assigned
    /// </summary>
    private void SetupBadge()
    {
        // Create badge if sprite is assigned
        if (badgeSprite != null && badgeImage == null)
        {
            GameObject badgeObj = new GameObject("NewBadge");
            badgeObj.transform.SetParent(transform, false);
            
            RectTransform badgeRect = badgeObj.AddComponent<RectTransform>();
            badgeRect.anchoredPosition = new Vector2(-128, 148);
            
            badgeImage = badgeObj.AddComponent<Image>();
            badgeImage.sprite = badgeSprite;
            badgeImage.raycastTarget = false;
            badgeImage.SetNativeSize(); // Set to native size
            
            // Place on top
            badgeObj.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// Show the badge
    /// </summary>
    public void ShowBadge()
    {
        if (badgeImage != null)
        {
            badgeImage.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Hide the badge
    /// </summary>
    public void HideBadge()
    {
        if (badgeImage != null)
        {
            badgeImage.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Change the badge sprite at runtime
    /// </summary>
    public void SetBadgeSprite(Sprite newSprite)
    {
        badgeSprite = newSprite;
        if (badgeImage != null)
        {
            badgeImage.sprite = newSprite;
            badgeImage.SetNativeSize();
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Show Badge")]
    private void DebugShowBadge()
    {
        ShowBadge();
    }

    [ContextMenu("Hide Badge")]
    private void DebugHideBadge()
    {
        HideBadge();
    }
#endif
}
