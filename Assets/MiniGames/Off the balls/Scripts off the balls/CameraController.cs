namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Smoothly follows the player and dynamically zooms based on velocity and height
    /// SETUP: Attach to Main Camera
    /// </summary>
    public class CameraController : MonoBehaviour
    {
    [Header("Target")]
    public Transform player;
    
    [Header("Follow Settings")]
    public float smoothSpeed = 8f; // Increased from 5 for faster following
    public Vector3 offset = new Vector3(0, 6, -10); // Player positioned much lower for portrait mode - camera looks up
    public float xFollowAmount = 1f; // Full X follow (changed from 0.3)
    
    [Header("Dynamic Zoom")]
    public float baseOrthographicSize = 5f;
    public float velocityZoomFactor = 0.2f; // Reduced from 0.4
    public float heightZoomFactor = 0.1f; // Increased from 0.08 - more gradual height zoom
    public float maxZoom = 40f; // Increased from 35 - can zoom out even more
    public float minZoom = 3f;
    public float zoomSmoothSpeed = 2f; // Slower, more gradual zoom (reduced from 4)
    
    [Header("Manager References")]
    [SerializeField] private JuiceManager juiceManager;
    
    private Camera cam;
    private Rigidbody2D playerRb;
    private float targetZoom;

    private void Start()
    {
        cam = GetComponent<Camera>();
        
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();
            
            // Initialize camera at correct position immediately
            Vector3 initialPosition = new Vector3(
                player.position.x * xFollowAmount,
                player.position.y,
                transform.position.z
            ) + offset;
            
            transform.position = initialPosition;
        }
        
        targetZoom = baseOrthographicSize;
    }

    private void LateUpdate()
    {
        if (player == null) return;
        
        FollowPlayer();
        UpdateDynamicZoom();
        
        // Update juice manager with new camera position
        if (juiceManager != null)
        {
            juiceManager.UpdateCameraPosition(transform.localPosition);
        }
    }

    /// <summary>
    /// Smoothly follows the player's position
    /// </summary>
    private void FollowPlayer()
    {
        // Calculate desired position - player always centered
        Vector3 desiredPosition = new Vector3(
            player.position.x * xFollowAmount, // Full X follow
            player.position.y, // Full Y follow - player centered
            transform.position.z // Keep Z position
        ) + offset;
        
        // Smoothly interpolate
        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
        
        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Dynamically adjusts camera zoom based on player velocity and height
    /// </summary>
    private void UpdateDynamicZoom()
    {
        if (playerRb == null || cam == null) return;
        
        // Calculate zoom based on velocity magnitude
        float velocityMagnitude = playerRb.linearVelocity.magnitude;
        float velocityZoom = velocityMagnitude * velocityZoomFactor;
        
        // Calculate zoom based on height - MAIN FACTOR
        // The higher you go, the more it zooms out gradually
        float heightAboveGround = Mathf.Max(0, player.position.y);
        float heightZoom = heightAboveGround * heightZoomFactor;
        
        // Combine both factors (height is primary)
        targetZoom = baseOrthographicSize + velocityZoom + heightZoom;
        
        // Clamp zoom
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        
        // Smoothly interpolate to target zoom
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            zoomSmoothSpeed * Time.deltaTime
        );
    }
}

}