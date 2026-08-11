using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool noRotation = false; // For zombie survivor mode - move in all directions but no rotation
    
    [Header("References")]
    [SerializeField] private FloatingJoystick joystick;
    
    private Vector2 moveInput;
    private Rigidbody2D rb;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Find joystick if not assigned
        if (joystick == null)
        {
            joystick = FindObjectOfType<FloatingJoystick>();
        }
    }
    
    private void Update()
    {
        // Get input from joystick
        if (joystick != null)
        {
            moveInput = joystick.GetInputDirection();
        }
        
        // Handle rotation based on mode
        if (noRotation)
        {
            // No rotation mode: just flip sprite based on horizontal direction
            if (moveInput.x != 0)
            {
                Vector3 scale = transform.localScale;
                scale.x = moveInput.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
        else
        {
            // Full rotation: rotate to face movement direction
            if (moveInput.magnitude > 0.1f)
            {
                float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle); // No offset - sprite faces right by default
            }
        }
    }
    
    private void FixedUpdate()
    {
        // Apply movement (full directional in both modes)
        Vector2 movement = moveInput * moveSpeed;
        rb.linearVelocity = movement;
    }
}
