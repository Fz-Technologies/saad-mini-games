using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Professional scroll-aware button that prevents accidental clicks during scrolling.
/// This component blocks button clicks when the user is scrolling, providing smooth UX.
/// </summary>
[RequireComponent(typeof(Button))]
public class ScrollAwareButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Scroll Detection")]
    [Tooltip("Minimum drag distance (in pixels) before considering it a scroll")]
    public float scrollThreshold = 8f;
    
    private ScrollRect parentScrollRect;
    private Button button;
    private bool isScrolling = false;
    private bool isPointerDown = false;
    private Vector2 pointerDownPosition;
    private bool hasPassedScrollThreshold = false;
    
    void Awake()
    {
        button = GetComponent<Button>();
        parentScrollRect = GetComponentInParent<ScrollRect>();
        
        if (parentScrollRect == null)
        {
            Debug.LogWarning($"[ScrollAwareButton] No ScrollRect found for {gameObject.name}. This button may not work correctly in a scroll view.");
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        isPointerDown = true;
        isScrolling = false;
        hasPassedScrollThreshold = false;
        pointerDownPosition = eventData.position;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isPointerDown = false;
        
        // If we were scrolling, prevent the button click
        if (isScrolling || hasPassedScrollThreshold)
        {
            // Block the button click
            button.interactable = false;
            // Re-enable after a tiny delay to prevent the click from firing
            Invoke(nameof(ReEnableButton), 0.05f);
        }
        
        isScrolling = false;
        hasPassedScrollThreshold = false;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        // Check if we've moved enough to consider this a scroll
        float dragDistance = Vector2.Distance(pointerDownPosition, eventData.position);
        
        if (dragDistance > scrollThreshold)
        {
            isScrolling = true;
            hasPassedScrollThreshold = true;
            
            // Cancel any button press visual feedback
            if (button != null)
            {
                button.OnPointerExit(eventData);
                if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }
        }
        
        // Always pass to parent ScrollRect
        if (parentScrollRect != null)
        {
            parentScrollRect.OnBeginDrag(eventData);
        }
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // Check if we should start scrolling
        if (!hasPassedScrollThreshold && isPointerDown)
        {
            float dragDistance = Vector2.Distance(pointerDownPosition, eventData.position);
            if (dragDistance > scrollThreshold)
            {
                isScrolling = true;
                hasPassedScrollThreshold = true;
                
                // Cancel button press feedback
                if (button != null)
                {
                    button.OnPointerExit(eventData);
                    if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
                    {
                        EventSystem.current.SetSelectedGameObject(null);
                    }
                }
            }
        }
        
        // Always pass to parent ScrollRect
        if (parentScrollRect != null)
        {
            parentScrollRect.OnDrag(eventData);
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // Always pass to parent ScrollRect
        if (parentScrollRect != null)
        {
            parentScrollRect.OnEndDrag(eventData);
        }
        
        // Reset scrolling state after a tiny delay
        Invoke(nameof(ResetScrollState), 0.1f);
    }
    
    void ReEnableButton()
    {
        if (button != null)
        {
            button.interactable = true;
        }
    }
    
    void ResetScrollState()
    {
        isScrolling = false;
        hasPassedScrollThreshold = false;
    }
    
    void OnDisable()
    {
        // Cancel any pending invokes
        CancelInvoke();
        
        // Reset state
        isScrolling = false;
        isPointerDown = false;
        hasPassedScrollThreshold = false;
    }
}
