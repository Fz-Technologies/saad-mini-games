using UnityEngine;
using UnityEngine.UI;

public class HealthBarFollowPlayer : MonoBehaviour
{
    [SerializeField] private bool followPlayer = true; // Toggle to enable/disable following
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset = new Vector3(0f, -0.3f, 0f);
    
    private Camera mainCamera;
    private RectTransform rectTransform;
    private Canvas parentCanvas;
    private Vector2 initialAnchoredPosition; // Store initial position
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;
        parentCanvas = GetComponentInParent<Canvas>();
        
        // Store the initial anchored position set in the editor
        initialAnchoredPosition = rectTransform.anchoredPosition;
    }
    
    private void Start()
    {
        // Only find player if follow is enabled
        if (followPlayer)
        {
            // Find player if not assigned
            if (player == null)
            {
                PlayerController playerController = FindFirstObjectByType<PlayerController>();
                if (playerController != null)
                {
                    player = playerController.transform;
                }
            }
        }
        else
        {
            // If not following, restore the initial position
            rectTransform.anchoredPosition = initialAnchoredPosition;
        }
    }
    
    private void LateUpdate()
    {
        // Only follow if enabled
        if (!followPlayer)
        {
            return;
        }
        
        if (player == null || mainCamera == null) return;
        
        // Convert world position to screen position
        Vector3 worldPosition = player.position + offset;
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);
        
        // Make sure it's in front of the camera
        if (screenPosition.z > 0)
        {
            // Update health bar position
            rectTransform.position = screenPosition;
        }
    }
}
