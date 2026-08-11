using UnityEngine;

public class Gem : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private int gemValue = 1;
    
    [Header("Effects")]
    [SerializeField] private GameObject collectParticle;
    
    [Header("Audio")]
    [SerializeField] private AudioClip[] coinPickupSounds; // Variations
    
    private Vector3 startPosition;
    private float floatOffset;
    private bool isInitialized = false;
    private CircleCollider2D gemCollider;
    private AudioSource audioSource;
    
    private void Awake()
    {
        startPosition = transform.position;
        floatOffset = Random.Range(0f, Mathf.PI * 2f);
        isInitialized = true;
        
        // Disable collider initially to prevent immediate collection
        gemCollider = GetComponent<CircleCollider2D>();
        if (gemCollider != null)
        {
            gemCollider.enabled = false;
        }
    }
    
    private void Start()
    {
        // Enable collider after a short delay
        if (gemCollider != null)
        {
            Invoke("EnableCollider", 0.1f);
        }
        
        // Destroy after lifetime
        Destroy(gameObject, lifetime);
    }
    
    private void EnableCollider()
    {
        if (gemCollider != null)
        {
            gemCollider.enabled = true;
        }
    }
    
    private void Update()
    {
        if (!isInitialized) return;
        
        // Floating animation
        float yOffset = Mathf.Sin((Time.time + floatOffset) * floatSpeed) * floatAmplitude;
        Vector3 newPos = startPosition + new Vector3(0, yOffset, 0);
        transform.position = newPos;
        
        // Rotate slowly
        transform.Rotate(0, 0, 100f * Time.deltaTime);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Use component detection instead of tag or name
        PlayerController playerController = collision.GetComponent<PlayerController>();
        PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
        GemCollector gemCollector = collision.GetComponent<GemCollector>();
        
        if (playerController != null || playerMovement != null || gemCollector != null)
        {
            // Spawn collect particle
            if (collectParticle != null)
            {
                Instantiate(collectParticle, transform.position, Quaternion.identity);
            }
            
            // Play random coin pickup sound
            if (coinPickupSounds != null && coinPickupSounds.Length > 0)
            {
                AudioClip randomPickup = coinPickupSounds[Random.Range(0, coinPickupSounds.Length)];
                if (randomPickup != null)
                {
                    AudioSource.PlayClipAtPoint(randomPickup, transform.position);
                }
            }
            
            // Add to score
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddGems(gemValue);
            }
            
            // Destroy the gem
            Destroy(gameObject);
        }
    }
}
