namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Player identifier component for Flappy Dragon mini-game
    /// </summary>
    public class Player : MonoBehaviour { }

    /// <summary>
    /// Flappy Bird style player controller - tap to flap
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(Player))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleEffectsManager particleManager;
        [SerializeField] private Camera mainCamera;

        [Header("Flappy Bird Settings")]
        [SerializeField] private float flapForce = 5f;
        [SerializeField] private float rotationSpeed = 3f;
        [SerializeField] private float maxRotation = 25f;
        [SerializeField] private float minRotation = -90f;

        [Header("Screen Shake Settings")]
        [SerializeField] private float flapShakeDuration = 0.1f;
        [SerializeField] private float flapShakeMagnitude = 0.1f;
        [SerializeField] private float deathShakeDuration = 0.3f;
        [SerializeField] private float deathShakeMagnitude = 0.3f;

        [Header("Boundary Settings")]
        [SerializeField] private float deathBoundaryY = -5f; // Die if player goes below this Y position

    private Rigidbody2D rb;
    private bool isDead = false;
    private bool isFrozen = false; // For revive countdown
    private bool isInvincible = false; // For revive invincibility
    private float invincibilityDuration = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        // Find references if not assigned
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        if (audioManager == null)
        {
            audioManager = FindFirstObjectByType<AudioManager>();
        }
        if (particleManager == null)
        {
            particleManager = FindFirstObjectByType<ParticleEffectsManager>();
        }
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // Reset state
        isDead = false;
        
        // Disable physics until game starts
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        
        // Reset rotation
        transform.rotation = Quaternion.identity;
        
        // Disable trail particles
        if (particleManager != null)
        {
            particleManager.EnableTrail(false);
        }
    }

    private void Update()
    {
        if (gameManager == null) return;

        // Handle invincibility flashing
        if (isInvincible)
        {
            invincibilityDuration -= Time.deltaTime;
            
            if (invincibilityDuration <= 0f)
            {
                isInvincible = false;
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                }
            }
            else
            {
                // Flash white
                if (spriteRenderer != null)
                {
                    float flash = Mathf.PingPong(Time.time * 10f, 1f);
                    spriteRenderer.color = Color.Lerp(originalColor, Color.white, flash);
                }
            }
        }

        // Enable physics when game starts
        if (gameManager.currentState == GameManager.GameState.Playing && rb.bodyType == RigidbodyType2D.Static)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            
            // Enable trail particles
            if (particleManager != null)
            {
                particleManager.EnableTrail(true);
            }
            
            // Give initial upward boost after 0.5 seconds
            Invoke("InitialBoost", 0.5f);
        }

        if (gameManager.currentState != GameManager.GameState.Playing || isDead || isFrozen)
            return;

        // Check boundary death (only if not invincible)
        if (!isInvincible && transform.position.y < deathBoundaryY)
        {
            Debug.Log($"Player fell below boundary ({transform.position.y} < {deathBoundaryY}) - GAME OVER!");
            Die();
            return;
        }

        HandleInput();
        HandleRotation();
    }

    private System.Collections.IEnumerator ScreenShake(float duration, float magnitude)
    {
        if (mainCamera == null) yield break;

        Vector3 originalPos = mainCamera.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCamera.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalPos;
    }

    private void InitialBoost()
    {
        if (!isDead && gameManager != null && gameManager.currentState == GameManager.GameState.Playing)
        {
            rb.linearVelocity = Vector2.up * 2f;
        }
    }

    private void HandleInput()
    {
        // Flap on space, up arrow, or mouse click
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0))
        {
            Flap();
        }
    }

    private void Flap()
    {
        // Reset velocity and add upward force (Flappy Bird style)
        rb.linearVelocity = Vector2.zero;
        rb.linearVelocity = Vector2.up * flapForce;

        // Trigger flap particle effect
        if (particleManager != null)
        {
            particleManager.PlayFlapEffect(transform.position);
        }

        // Add screen shake for juice
        StartCoroutine(ScreenShake(flapShakeDuration, flapShakeMagnitude));

        if (audioManager != null)
        {
            audioManager.PlayJumpSound();
        }
    }

    private void HandleRotation()
    {
        // Rotate based on velocity (like Flappy Bird)
        float angle = 0f;
        
        if (rb.linearVelocity.y > 0)
        {
            // Going up - rotate upward
            angle = Mathf.Lerp(0, maxRotation, rb.linearVelocity.y / flapForce);
        }
        else
        {
            // Falling down - rotate downward
            angle = Mathf.Lerp(0, minRotation, -rb.linearVelocity.y / 10f);
        }

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Skip collision if invincible
        if (isInvincible) return;

        // Component-based detection instead of tags
        if (collision.GetComponent<ObstacleIdentifier>() != null)
        {
            Die();
        }
        else if (collision.GetComponent<CoinIdentifier>() != null)
        {
            Coin coinScript = collision.GetComponent<Coin>();
            if (coinScript != null)
            {
                coinScript.Collect();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Skip collision if invincible
        if (isInvincible) return;

        // Component-based detection instead of tags
        if (collision.gameObject.GetComponent<ObstacleIdentifier>() != null)
        {
            Debug.Log("Hit obstacle via collision - calling Die()");
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        
        Debug.Log("Die() called - setting isDead=true");
        isDead = true;
        isFrozen = true; // Freeze on death
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static; // Stop physics
        
        // Disable trail
        if (particleManager != null)
        {
            particleManager.EnableTrail(false);
            particleManager.PlayDeathExplosion(transform.position);
        }
        
        // Big screen shake on death
        StartCoroutine(ScreenShake(deathShakeDuration, deathShakeMagnitude));
        
        if (gameManager != null)
        {
            Debug.Log("Calling GameManager.GameOver()");
            gameManager.GameOver();
        }
    }

    /// <summary>
    /// Freeze player for revive countdown
    /// </summary>
    public void FreezeForRevive()
    {
        isFrozen = true;
        isDead = false; // No longer dead, but frozen
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        
        // Disable trail
        if (particleManager != null)
        {
            particleManager.EnableTrail(false);
        }
    }

    /// <summary>
    /// Unfreeze player and grant invincibility after revive
    /// </summary>
    public void UnfreezeAndRevive()
    {
        isFrozen = false;
        isDead = false;
        
        // Re-enable physics with upward boost
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = Vector2.up * 3f; // Small upward boost
        
        // Enable trail
        if (particleManager != null)
        {
            particleManager.EnableTrail(true);
        }
        
        // Grant 3 seconds of invincibility
        GrantInvincibility(3f);
        
        Debug.Log("[PlayerController] ✅ Player unfrozen and granted invincibility");
    }

    /// <summary>
    /// Grant temporary invincibility
    /// </summary>
    private void GrantInvincibility(float duration)
    {
        isInvincible = true;
        invincibilityDuration = duration;
        Debug.Log($"[PlayerController] Player is invincible for {duration} seconds");
    }
    }
}
