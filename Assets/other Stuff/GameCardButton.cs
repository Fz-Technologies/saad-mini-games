using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameCardButton : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    public string sceneName;
    private Vector2 pointerDownPosition;
    private ScrollRect scrollRect;
    private float dragThreshold = 10f; // Pixels moved to consider it a drag (increased from 8)
    private bool isDragging = false;

    private void Start()
    {
        // Find the ScrollRect in parent hierarchy
        scrollRect = GetComponentInParent<ScrollRect>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Record the position where pointer went down
        pointerDownPosition = eventData.position;
        isDragging = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Check if user actually dragged
        float dragDistance = Vector2.Distance(pointerDownPosition, eventData.position);
        isDragging = dragDistance > dragThreshold;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Calculate distance moved from initial touch to release
        float dragDistance = Vector2.Distance(pointerDownPosition, eventData.position);
        
        Debug.Log($"[GameCardButton] drag: {dragDistance:F1}px, isDragging: {isDragging}");
        
        // Only allow click if user didn't drag (simple and reliable)
        if (!isDragging && dragDistance <= dragThreshold)
        {
            Debug.Log($"✅ Card clicked! Scene: {sceneName}");
            
            if (!string.IsNullOrEmpty(sceneName))
            {
                // Check if this is a premium game and user is not subscribed
                PremiumGameLocker locker = GetComponent<PremiumGameLocker>();
                if (locker != null && locker.isPremiumGame)
                {
                    // Let PremiumGameLocker handle the click
                    // It will either show VIP panel or allow access
                    bool isSubscribed = SubscriptionManager.Instance != null && SubscriptionManager.Instance.IsSubscribed();
                    
                    if (!isSubscribed)
                    {
                        Debug.Log("[GameCardButton] Premium game locked - blocking difficulty panel");
                        // Don't show difficulty panel - PremiumGameLocker will show VIP panel
                        return;
                    }
                    
                    Debug.Log("[GameCardButton] Premium game unlocked - showing difficulty panel");
                }

                // Show difficulty panel (for free games or subscribed users)
                if (DifficultyPanelManager.Instance != null)
                {
                    DifficultyPanelManager.Instance.ShowDifficultyPanel(sceneName);
                }
                else
                {
                    // Fallback: load directly if no difficulty panel
                    SceneManager.LoadScene(sceneName);
                }
            }
        }
        else
        {
            Debug.Log($"❌ Click blocked - isDragging: {isDragging}, drag: {dragDistance:F1}px");
        }
    }
}
