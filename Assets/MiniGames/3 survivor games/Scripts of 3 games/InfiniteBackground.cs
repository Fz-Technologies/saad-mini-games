using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform target; // The player
    [SerializeField] private float tileSize = 50f; // Not used anymore, kept for compatibility
    
    private SpriteRenderer spriteRenderer;
    
    private void Start()
    {
        // Find player if not assigned
        if (target == null)
        {
            // Try to find player by tag first
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
            else
            {
                // Fallback: try PlayerController
                PlayerController playerController = FindFirstObjectByType<PlayerController>();
                if (playerController != null)
                {
                    target = playerController.transform;
                }
                else
                {
                    // Fallback: try PlayerMovement
                    PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
                    if (playerMovement != null)
                    {
                        target = playerMovement.transform;
                    }
                }
            }
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void LateUpdate()
    {
        if (target == null) return;
        
        // Simply keep the background centered on the player
        // The tiled sprite renderer will handle the infinite appearance
        Vector3 newPosition = target.position;
        newPosition.z = transform.position.z; // Keep original z position
        transform.position = newPosition;
    }
}
