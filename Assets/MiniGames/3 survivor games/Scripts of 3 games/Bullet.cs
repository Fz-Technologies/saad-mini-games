using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 3f;
    
    [Header("Effects")]
    [SerializeField] private GameObject hitParticle;
    [SerializeField] private GameObject muzzleFlash;
    
    [Header("Audio")]
    [SerializeField] private AudioClip enemyHitSound;
    
    private Vector2 direction;
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool hasHit = false;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    private void Start()
    {
        // Spawn muzzle flash at spawn
        if (muzzleFlash != null)
        {
            Instantiate(muzzleFlash, transform.position, transform.rotation);
        }
        
        // Destroy bullet after lifetime
        Destroy(gameObject, lifetime);
    }
    
    private void FixedUpdate()
    {
        // Extra collision check every physics frame to ensure we never miss
        if (hasHit) return;
        
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, 1f);
        foreach (Collider2D col in nearbyColliders)
        {
            // Use component detection instead of tag
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null && !enemy.IsDead() && !hasHit)
            {
                hasHit = true;
                enemy.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
    }
    
    public void Initialize(Vector2 targetDirection)
    {
        direction = targetDirection.normalized;
        
        // Set velocity
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
        
        // Rotate bullet to face direction (adjust -90 if bullet sprite points up by default)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Prevent multiple hits
        if (hasHit) return;
        
        // Check if hit enemy using component detection
        Enemy enemyComponent = collision.GetComponent<Enemy>();
        
        if (enemyComponent != null)
        {
            // ALWAYS HIT - NO RANGE CHECK, NO EXCEPTIONS
            if (!enemyComponent.IsDead())
            {
                hasHit = true;
                
                // Spawn hit particle
                if (hitParticle != null)
                {
                    Instantiate(hitParticle, transform.position, Quaternion.identity);
                }
                
                // Camera shake
                CameraShake.Shake(0.1f, 0.05f);
                
                // Play enemy hit sound
                if (audioSource != null && enemyHitSound != null)
                {
                    audioSource.PlayOneShot(enemyHitSound);
                }
                
                enemyComponent.TakeDamage(damage);
                
                // Immediately destroy bullet
                Destroy(gameObject);
            }
            else
            {
                hasHit = true;
                Destroy(gameObject);
            }
        }
    }
}
