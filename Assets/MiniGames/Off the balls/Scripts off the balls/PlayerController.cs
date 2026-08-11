namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Controls the player ball: aiming, launching, slow-mo, jump reset, and visual squish/stretch
    /// SETUP: Attach to a GameObject with Rigidbody2D, CircleCollider2D, and SpriteRenderer
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
    [Header("Physics")]
    public Rigidbody2D rb;
    public float launchForceMultiplier = 50f; // Increased from 20 - much more responsive!
    public float maxLaunchForce = 100f; // Increased from 40 - allows very fast launches
    public float minLaunchForce = 10f; // Minimum force threshold
    
    [Header("Slow Motion")]
    public float slowMotionScale = 0.2f;
    public float normalTimeScale = 1f;
    
    [Header("Jump System")]
    public bool canLaunch = true;
    
    [Header("Visual Juice")]
    public Transform visualTransform; // The sprite child object
    public float maxStretch = 1.5f;
    public float squishAmount = 0.7f;
    public float stretchSpeed = 10f;
    
    [Header("Aiming Line")]
    public LineRenderer aimLine;
    public Color aimLineStartColor = new Color(1f, 1f, 1f, 0.8f); // White transparent
    public Color aimLineEndColor = new Color(1f, 1f, 1f, 0.3f); // More transparent at end
    public float aimLineStartWidth = 0.3f;
    public float aimLineEndWidth = 0.1f;
    
    [Header("Trail Effect")]
    public TrailRenderer trailRenderer;
    
    [Header("Particle Effects")]
    public PlayerParticleController particleController;
    
    [Header("Death Zone")]
    public float deathZoneY = -10f; // Y position below which player dies
    
    [Header("Invincibility")]
    public bool isInvincible = false; // Temporary invincibility after revive
    public float invincibilityDuration = 3f; // 3 seconds of protection
    
    [Header("Manager References")]
    [SerializeField] private GameManager gameManager;
    
    // Private variables
    private Vector2 dragStartPos;
    private Vector2 dragCurrentPos;
    private bool isDragging = false;
    private Camera mainCamera;
    private Vector3 originalScale;
    private bool wasGrounded = false;
    
    // FIXED: Reusable gradient to prevent memory leaks
    private static Gradient s_trailGradient;
    
    static PlayerController()
    {
        // Initialize static gradient once
        s_trailGradient = new Gradient();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        
        // Get particle controller
        if (particleController == null)
        {
            particleController = GetComponent<PlayerParticleController>();
        }
        
        // Get trail renderer
        if (trailRenderer == null)
        {
            trailRenderer = GetComponent<TrailRenderer>();
        }
        
        // Store original scale for squish/stretch
        if (visualTransform != null)
        {
            originalScale = visualTransform.localScale;
        }
        else
        {
            visualTransform = transform;
            originalScale = transform.localScale;
        }
        
        // Setup LineRenderer for aiming
        if (aimLine == null)
        {
            aimLine = gameObject.AddComponent<LineRenderer>();
        }
        
        aimLine.startWidth = aimLineStartWidth;
        aimLine.endWidth = aimLineEndWidth;
        aimLine.material = new Material(Shader.Find("Sprites/Default"));
        aimLine.startColor = aimLineStartColor;
        aimLine.endColor = aimLineEndColor;
        aimLine.positionCount = 2; // Straight line - only 2 points
        aimLine.enabled = false;
        aimLine.sortingOrder = 10; // Draw on top
        aimLine.numCapVertices = 5; // Rounded ends
        aimLine.numCornerVertices = 5; // Smooth corners
        aimLine.alignment = LineAlignment.View; // Always face camera
    }

    private void Update()
    {
        // Update score based on height
        if (gameManager != null)
        {
            gameManager.UpdateScore(transform.position.y);
        }
        
        // Check if player fell below death zone
        if (transform.position.y < deathZoneY)
        {
            DisappearAndDie(); // Use disappear effect
            return;
        }
        
        HandleInput();
        UpdateVisualJuice();
        UpdateAimLine();
        UpdateTrailEffect();
    }

    /// <summary>
    /// Updates trail effect based on velocity
    /// </summary>
    private void UpdateTrailEffect()
    {
        if (trailRenderer == null) return;
        
        // Make trail MUCH more visible when moving fast
        float speed = rb.linearVelocity.magnitude;
        float speedFactor = Mathf.Clamp01(speed / 30f);
        
        // Trail width scales dramatically with speed
        float trailWidth = Mathf.Lerp(0.2f, 1.0f, speedFactor);
        trailRenderer.startWidth = trailWidth;
        trailRenderer.endWidth = 0f; // Taper to zero at end
        
        // Trail time (length) scales dramatically with speed
        trailRenderer.time = Mathf.Lerp(0.4f, 1.5f, speedFactor); // Much longer trail at high speed!
        
        // FIXED: Reuse static gradient instead of creating new one every frame
        s_trailGradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(Color.white, 0f), 
                new GradientColorKey(Color.white, 1f) 
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(0.9f * speedFactor, 0f), // Bright at start
                new GradientAlphaKey(0f, 1f) // Fade to transparent
            }
        );
        trailRenderer.colorGradient = s_trailGradient;
        
        // Set sorting order to render behind player
        trailRenderer.sortingOrder = -1; // Behind player sprite
    }

    /// <summary>
    /// Handles mouse/touch input for aiming and launching
    /// </summary>
    private void HandleInput()
    {
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        
        // Start dragging/aiming
        if (Input.GetMouseButtonDown(0) && canLaunch && (gameManager == null || !gameManager.isGameOver))
        {
            isDragging = true;
            dragStartPos = transform.position; // Always start from ball position
            dragCurrentPos = mouseWorldPos; // Aim towards mouse
            Time.timeScale = slowMotionScale;
        }
        
        // Update drag position - aim line follows mouse
        if (Input.GetMouseButton(0) && isDragging)
        {
            dragCurrentPos = mouseWorldPos;
        }
        
        // Release and launch
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            Time.timeScale = normalTimeScale;
            Launch();
        }
    }

    /// <summary>
    /// Launches the ball based on drag vector
    /// </summary>
    private void Launch()
    {
        // Launch direction is FROM ball TO mouse (where you're dragging)
        Vector2 launchDirection = dragCurrentPos - dragStartPos;
        
        // Calculate force based on drag distance
        float dragDistance = launchDirection.magnitude;
        float launchForce = dragDistance * launchForceMultiplier;
        
        // Clamp the force between min and max
        launchForce = Mathf.Clamp(launchForce, minLaunchForce, maxLaunchForce);
        
        // Only launch if there's a meaningful drag
        if (dragDistance > 0.1f)
        {
            // Reset velocity completely before applying new force for accurate direction
            rb.linearVelocity = Vector2.zero;
            
            // Apply impulse force in the exact direction of the drag
            rb.AddForce(launchDirection.normalized * launchForce, ForceMode2D.Impulse);
            
            // Spawn launch particles
            if (particleController != null)
            {
                particleController.SpawnLaunchParticles();
            }
            
            // Play launch sound
            if (gameManager != null)
            {
                // Access AudioManager through a reference (needs to be added)
                AudioManager audioManager = FindFirstObjectByType<AudioManager>();
                if (audioManager != null)
                {
                    audioManager.PlayPlayerLaunch();
                }
            }
        }
        
        // ALWAYS allow launching again after release (removed canLaunch = false)
        // This allows multiple launches without needing to hit ground
    }

    /// <summary>
    /// Updates the aiming line visualization - straight line from ball to mouse
    /// </summary>
    private void UpdateAimLine()
    {
        if (aimLine == null) return;
        
        if (isDragging)
        {
            aimLine.enabled = true;
            
            Vector2 launchDirection = dragCurrentPos - dragStartPos;
            float dragDistance = launchDirection.magnitude;
            
            // Calculate the actual force that will be applied
            float launchForce = Mathf.Clamp(dragDistance * launchForceMultiplier, minLaunchForce, maxLaunchForce);
            float forcePercent = (launchForce - minLaunchForce) / (maxLaunchForce - minLaunchForce);
            
            // Draw straight line from ball to drag position
            aimLine.SetPosition(0, transform.position);
            aimLine.SetPosition(1, dragCurrentPos);
            
            // White transparent color that scales with power
            float alpha = Mathf.Lerp(0.5f, 0.9f, forcePercent);
            Color lineColor = new Color(1f, 1f, 1f, alpha);
            aimLine.startColor = lineColor;
            aimLine.endColor = new Color(1f, 1f, 1f, alpha * 0.3f); // Fade at end
            
            // Make line thicker for stronger shots
            float lineWidth = Mathf.Lerp(0.1f, 0.35f, forcePercent);
            aimLine.startWidth = lineWidth;
            aimLine.endWidth = lineWidth * 0.3f; // Taper at end
        }
        else
        {
            aimLine.enabled = false;
        }
    }

    /// <summary>
    /// Handles visual squish and stretch based on drag OR velocity
    /// </summary>
    private void UpdateVisualJuice()
    {
        if (visualTransform == null) return;
        
        if (isDragging)
        {
            // Calculate stretch direction (from ball to mouse)
            Vector2 dragVector = dragCurrentPos - dragStartPos;
            float dragMagnitude = Mathf.Clamp01(dragVector.magnitude / 5f);
            
            // Stretch in drag direction, squish perpendicular
            float stretchFactor = 1f + (dragMagnitude * (maxStretch - 1f));
            float squishFactor = 1f - (dragMagnitude * (1f - squishAmount));
            
            // Apply to scale
            Vector3 targetScale = new Vector3(
                originalScale.x * squishFactor,
                originalScale.y * stretchFactor,
                originalScale.z
            );
            
            visualTransform.localScale = Vector3.Lerp(
                visualTransform.localScale,
                targetScale,
                Time.unscaledDeltaTime * stretchSpeed
            );
            
            // Rotate to face drag direction
            if (dragVector.magnitude > 0.1f)
            {
                float angle = Mathf.Atan2(dragVector.y, dragVector.x) * Mathf.Rad2Deg - 90f;
                visualTransform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
        else
        {
            // Squeeze based on velocity when moving
            float speed = rb.linearVelocity.magnitude;
            
            if (speed > 1f)
            {
                // Calculate squeeze based on velocity
                float velocityFactor = Mathf.Clamp01(speed / 30f);
                
                // Stretch in direction of movement, squish perpendicular
                float stretchFactor = 1f + (velocityFactor * (maxStretch - 1f));
                float squishFactor = 1f - (velocityFactor * (1f - squishAmount));
                
                Vector3 targetScale = new Vector3(
                    originalScale.x * squishFactor,
                    originalScale.y * stretchFactor,
                    originalScale.z
                );
                
                visualTransform.localScale = Vector3.Lerp(
                    visualTransform.localScale,
                    targetScale,
                    Time.deltaTime * stretchSpeed
                );
                
                // Rotate to face movement direction
                Vector2 velocity = rb.linearVelocity;
                if (velocity.magnitude > 0.1f)
                {
                    float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f;
                    visualTransform.rotation = Quaternion.Lerp(
                        visualTransform.rotation,
                        Quaternion.Euler(0, 0, angle),
                        Time.deltaTime * stretchSpeed
                    );
                }
            }
            else
            {
                // Return to original scale when slow/stopped
                visualTransform.localScale = Vector3.Lerp(
                    visualTransform.localScale,
                    originalScale,
                    Time.deltaTime * stretchSpeed
                );
                
                visualTransform.rotation = Quaternion.Lerp(
                    visualTransform.rotation,
                    Quaternion.identity,
                    Time.deltaTime * stretchSpeed
                );
            }
        }
    }

    /// <summary>
    /// Resets the player's ability to launch mid-air
    /// </summary>
    public void ResetJump()
    {
        canLaunch = true;
    }

    /// <summary>
    /// Handles player death
    /// </summary>
    private void Die()
    {
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
    }

    /// <summary>
    /// Makes player disappear with scale animation - stays dead until restart
    /// </summary>
    public void DisappearAndDie()
    {
        // Don't die if invincible
        if (isInvincible)
        {
            Debug.Log("[Player] Invincible - ignoring death");
            return;
        }
        
        StartCoroutine(DisappearCoroutine());
    }

    /// <summary>
    /// Grant temporary invincibility after revive
    /// </summary>
    public void GrantInvincibility(float duration)
    {
        StartCoroutine(InvincibilityCoroutine(duration));
    }

    private System.Collections.IEnumerator InvincibilityCoroutine(float duration)
    {
        isInvincible = true;
        Debug.Log($"[Player] Invincibility ON for {duration} seconds");
        
        // Flash effect to show invincibility
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            float elapsed = 0f;
            Color originalColor = sr.color;
            
            while (elapsed < duration)
            {
                // Flash between white and original color
                float flash = Mathf.PingPong(Time.time * 10f, 1f);
                sr.color = Color.Lerp(originalColor, Color.white, flash * 0.5f);
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            sr.color = originalColor;
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }
        
        isInvincible = false;
        Debug.Log("[Player] Invincibility OFF");
    }

    private System.Collections.IEnumerator DisappearCoroutine()
    {
        // Disable controls
        canLaunch = false;
        
        // Disable physics
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        
        // Shrink and fade out
        float duration = 0.5f;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Scale down to zero
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            yield return null;
        }
        
        // Show game over panel but DON'T respawn - player stays dead until restart button pressed
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
    }

    /// <summary>
    /// Collision detection for ground and entities
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only spawn particles if we were in the air (falling/moving)
        float impactSpeed = collision.relativeVelocity.magnitude;
        
        if (impactSpeed > 3f && !wasGrounded) // Only on significant impact
        {
            if (particleController != null)
            {
                particleController.SpawnCollisionParticles();
            }
            
            // Play collision sound
            AudioManager audioManager = FindFirstObjectByType<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlayPlayerCollision();
            }
        }
        
        // Reset jump when hitting ground - component-based detection
        if (collision.gameObject.layer == LayerMask.NameToLayer("Default") || 
            collision.gameObject.name.Contains("Ground"))
        {
            ResetJump();
            wasGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // Track when we leave the ground
        if (collision.gameObject.layer == LayerMask.NameToLayer("Default") || 
            collision.gameObject.name.Contains("Ground"))
        {
            wasGrounded = false;
        }
    }

    /// <summary>
    /// Draws the launch trajectory in the editor
    /// </summary>
    private void OnDrawGizmos()
    {
        if (isDragging && mainCamera != null)
        {
            Gizmos.color = Color.yellow;
            Vector2 launchDirection = dragCurrentPos - dragStartPos;
            Gizmos.DrawLine(transform.position, (Vector2)transform.position + launchDirection);
            
            // Draw a circle at the end to show where you're aiming
            Gizmos.DrawWireSphere(dragCurrentPos, 0.3f);
        }
    }
}

}