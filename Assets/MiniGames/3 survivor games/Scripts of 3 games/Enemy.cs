using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private int health = 1;
    [SerializeField] private int damage = 1;
    [SerializeField] private float separationDistance = 0.3f;
    [SerializeField] private float separationForce = 2f;
    [SerializeField] private bool noRotation = false; // For zombie mode - flip instead of rotate
    
    [Header("Effects")]
    [SerializeField] private GameObject bloodHitEffect;
    [SerializeField] private GameObject deathExplosionEffect;
    [SerializeField] private GameObject damageNumberPrefab;
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private Sprite deathSprite; // Assign wrecked sprite in inspector
    
    [Header("Audio")]
    [SerializeField] private AudioClip zombieDieSound;
    
    [Header("Target")]
    [SerializeField] private Transform target; // Assign player in inspector
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private AudioSource audioSource;
    private bool isDead = false;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    private void Start()
    {
        // Find player if not assigned
        if (target == null)
        {
            // Try to find player by tag first (most reliable)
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
                    else
                    {
                        Debug.LogError($"Enemy {gameObject.name}: Player not found! Enemy will not move.");
                    }
                }
            }
        }
    }
    
    private void FixedUpdate()
    {
        if (target == null || isDead) return;
        
        // Move towards player
        Vector2 directionToPlayer = (target.position - transform.position).normalized;
        
        // Add separation from other enemies
        Vector2 separationVector = CalculateSeparation();
        
        // Combine movement direction with separation
        Vector2 finalDirection = (directionToPlayer + separationVector).normalized;
        rb.linearVelocity = finalDirection * moveSpeed;
        
        // Handle rotation or flipping based on mode
        if (noRotation)
        {
            // No rotation mode: flip sprite based on horizontal direction
            if (directionToPlayer.x != 0)
            {
                Vector3 scale = transform.localScale;
                scale.x = directionToPlayer.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
        else
        {
            // Rotation mode: rotate towards player (head facing player)
            float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle); // No offset - sprite faces right by default
        }
    }
    
    private Vector2 CalculateSeparation()
    {
        Vector2 separation = Vector2.zero;
        int nearbyCount = 0;
        
        // Find all nearby enemies
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, separationDistance);
        
        foreach (Collider2D collider in nearbyColliders)
        {
            if (collider.gameObject == gameObject) continue; // Skip self
            
            Enemy otherEnemy = collider.GetComponent<Enemy>();
            if (otherEnemy != null && !otherEnemy.IsDead())
            {
                // Calculate direction away from other enemy
                Vector2 awayFromOther = (transform.position - collider.transform.position);
                float distance = awayFromOther.magnitude;
                
                if (distance > 0 && distance < separationDistance)
                {
                    // Stronger separation when closer
                    separation += awayFromOther.normalized / distance;
                    nearbyCount++;
                }
            }
        }
        
        if (nearbyCount > 0)
        {
            separation = separation.normalized * separationForce;
        }
        
        return separation;
    }
    
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return; // Prevent multiple deaths
        
        // Spawn blood hit effect
        if (bloodHitEffect != null)
        {
            Instantiate(bloodHitEffect, transform.position, Quaternion.identity);
        }
        
        // Screen shake effect (small)
        StartCoroutine(HitFlash());
        
        health -= damageAmount;
        
        if (health <= 0)
        {
            // Spawn damage number with random value between 10-15
            if (damageNumberPrefab != null)
            {
                int randomDamage = Random.Range(10, 16); // 10 to 15
                
                // Find the Canvas to spawn under
                Canvas canvas = Object.FindFirstObjectByType<Canvas>();
                if (canvas != null)
                {
                    GameObject damageNumObj = Instantiate(damageNumberPrefab, canvas.transform);
                    DamageNumber damageNum = damageNumObj.GetComponent<DamageNumber>();
                    if (damageNum != null)
                    {
                        damageNum.Initialize(randomDamage, transform.position);
                    }
                }
            }
            
            Die();
        }
    }
    
    private System.Collections.IEnumerator HitFlash()
    {
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
        }
    }
    
    private void Die()
    {
        if (isDead) return; // Prevent multiple death calls
        
        isDead = true;
        
        // Play zombie die sound
        if (audioSource != null && zombieDieSound != null)
        {
            audioSource.PlayOneShot(zombieDieSound);
        }
        
        // Disable animator so it doesn't override the death sprite
        if (animator != null)
        {
            animator.enabled = false;
        }
        
        // Stop movement
        rb.linearVelocity = Vector2.zero;
        
        // Disable collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
        
        // Spawn death explosion effect
        if (deathExplosionEffect != null)
        {
            Instantiate(deathExplosionEffect, transform.position, Quaternion.identity);
        }
        
        // Camera shake on death
        CameraShake.Shake(0.2f, 0.15f);
        
        // Spawn gem
        if (gemPrefab != null)
        {
            Vector3 gemPosition = new Vector3(transform.position.x, transform.position.y, 0.5f);
            Instantiate(gemPrefab, gemPosition, Quaternion.identity);
        }
        
        // Scale down animation
        StartCoroutine(DeathAnimation());
    }
    
    private System.Collections.IEnumerator DeathAnimation()
    {
        // Use inspector-assigned death sprite
        if (deathSprite != null && spriteRenderer != null)
        {
            // Reset scale to positive before applying death sprite
            Vector3 currentScale = transform.localScale;
            currentScale.x = Mathf.Abs(currentScale.x);
            transform.localScale = currentScale;
            
            spriteRenderer.sprite = deathSprite;
            
            // Make the death sprite bigger so it's more visible
            transform.localScale = transform.localScale * 1.5f;
        }
        
        // Fade out and scale down - longer duration so it's more visible
        float duration = 1.0f;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Color startColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Scale down
            transform.localScale = Vector3.Lerp(startScale, startScale * 0.3f, t);
            
            // Fade out
            if (spriteRenderer != null)
            {
                Color newColor = startColor;
                newColor.a = Mathf.Lerp(1f, 0f, t);
                spriteRenderer.color = newColor;
            }
            
            yield return null;
        }
        
        // Destroy after animation
        Destroy(gameObject);
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Damage player on collision - handled by PlayerHealth script
    }
    
    public bool IsDead()
    {
        return isDead;
    }
}
