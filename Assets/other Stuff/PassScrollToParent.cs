using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Allows UI elements (like buttons) to pass scroll/drag events to parent ScrollRect
/// This enables scrolling even when touching game icons
/// </summary>
public class PassScrollToParent : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private ScrollRect parentScrollRect;
    private bool isDragging = false;

    private void Awake()
    {
        // Find the parent ScrollRect
        parentScrollRect = GetComponentInParent<ScrollRect>();
        
        if (parentScrollRect == null)
        {
            Debug.LogWarning($"[PassScrollToParent] No ScrollRect found in parent of {gameObject.name}");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (parentScrollRect != null)
        {
            isDragging = true;
            parentScrollRect.OnBeginDrag(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (parentScrollRect != null && isDragging)
        {
            parentScrollRect.OnDrag(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (parentScrollRect != null && isDragging)
        {
            isDragging = false;
            parentScrollRect.OnEndDrag(eventData);
        }
    }
}
