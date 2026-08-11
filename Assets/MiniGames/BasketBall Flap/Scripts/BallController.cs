using UnityEngine;

namespace BasketBallFlap
{
    public class BallController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float flapForce = 5f;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float goalPassSpeedBoost = 3f;
    [SerializeField] private float speedBoostDuration = 0.3f;
    
    [Header("Boundaries")]
    [SerializeField] private float topBoundary = 5f;
    [SerializeField] private float bottomBoundary = -5f;
    [SerializeField] private bool useScreenBasedBoundaries = true;
    
    private float leftBoundary;
    private float rightBoundary;
    
    private Rigidbody2D rb;
    private bool isGameStarted = false;
    private bool isAlive = true;
    private BallJuice ballJuice;
    private bool isSpeedBoosting = false;
    private float speedBoostTimer = 0f;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Disable gravity until game starts
        ballJuice = GetComponent<BallJuice>();
        
        // Calculate screen-based boundaries if enabled
        if (useScreenBasedBoundaries)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                // Get screen boundaries in world space
                Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
                Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));
                
                leftBoundary = bottomLeft.x + 0.5f; // Add padding
                rightBoundary = topRight.x - 0.5f; // Add padding
            }
            else
            {
                // Fallback values
                leftBoundary = -5f;
                rightBoundary = 5f;
            }
        }
        else
        {
            // Use default fixed values
            leftBoundary = -5f;
            rightBoundary = 5f;
        }
    }
    
    private void Update()
    {
        if (!isAlive) return;
        
        // Check for tap input
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            if (!isGameStarted)
            {
                StartGame();
            }
            else
            {
                Flap();
            }
        }
        
        // Handle speed boost
        if (isSpeedBoosting)
        {
            speedBoostTimer += Time.deltaTime;
            if (speedBoostTimer >= speedBoostDuration)
            {
                isSpeedBoosting = false;
                rb.gravityScale = 1f; // Reset to normal gravity
            }
        }
        
        // Check boundaries
        if (isGameStarted)
        {
            CheckBoundaries();
        }
    }
    
    private void StartGame()
    {
        isGameStarted = true;
        rb.gravityScale = 1;
        GameManager.Instance.StartGame();
        Flap();
    }
    
    private void Flap()
    {
        if (GameManager.Instance.UseJump())
        {
            rb.linearVelocity = Vector2.zero;
            rb.linearVelocity = new Vector2(0, flapForce);
            
            // Trigger squash and stretch animation
            if (ballJuice != null)
            {
                ballJuice.TriggerSquash();
            }
            
            // Play bounce sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBounce();
            }
        }
        else
        {
            Die();
        }
    }
    
    private void CheckBoundaries()
    {
        Vector3 pos = transform.position;
        
        // Death zones - top and bottom
        if (pos.y > topBoundary || pos.y < bottomBoundary)
        {
            Die();
            return;
        }
        
        // Side boundaries - just clamp, don't die
        if (pos.x < leftBoundary)
        {
            pos.x = leftBoundary;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            transform.position = pos;
        }
        else if (pos.x > rightBoundary)
        {
            pos.x = rightBoundary;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            transform.position = pos;
        }
    }
    
    private void Die()
    {
        if (!isAlive) return;
        
        isAlive = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        GameManager.Instance.GameOver();
        
        // Play game over sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // When ball collides with goal edges - just play sound, no bounce
        if (isAlive && isGameStarted)
        {
            // Play rim hit sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayRimHit();
            }
        }
    }
    
    public void ResetBall()
    {
        transform.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        isGameStarted = false;
        isAlive = true;
        isSpeedBoosting = false;
    }
    
    public void ReviveBall()
    {
        // Reset position and rotation
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity; // Reset rotation to upright
        
        // Reset physics
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f; // Stop any rotation
        rb.gravityScale = 1f; // Normal gravity
        
        // Reset states
        isAlive = true;
        isSpeedBoosting = false;
        speedBoostTimer = 0f;
    }
    
    public void TriggerGoalPassSpeedBoost()
    {
        isSpeedBoosting = true;
        speedBoostTimer = 0f;
        
        // Increase downward velocity
        float currentYVelocity = rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, currentYVelocity - goalPassSpeedBoost);
        
        // Increase gravity temporarily for faster fall
        rb.gravityScale = 2.5f;
    }
    }
}
