namespace MiniGame_BrickBreaker
{
    using UnityEngine;

    public class BallController : MonoBehaviour
    {
        [Header("Ball Settings")]
        public float speed = 12f;
        public float minVerticalVelocity = 2f;
        public float minAngleDegrees = 15f;
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private JuiceEffects juiceEffects;
    
    private Rigidbody2D rb;
    private Vector3 startPosition;
    private bool isLaunched = false;
    
    // Cached values for optimization
    private float minAngleRadians;
    private float speedSquared;
    private int wallLayer;
    private int killZoneLayer;
    private ContactPoint2D[] contactBuffer = new ContactPoint2D[1]; // Reusable buffer
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        
        // Cache calculations
        minAngleRadians = minAngleDegrees * Mathf.Deg2Rad;
        speedSquared = speed * speed;
        wallLayer = LayerMask.NameToLayer("Wall");
        killZoneLayer = LayerMask.NameToLayer("KillZone");
    }
    
    void FixedUpdate()
    {
        if (!isLaunched) return;
        
        Vector2 vel = rb.linearVelocity;
        
        // Prevent ball from getting stuck in near-horizontal movement
        float absX = Mathf.Abs(vel.x);
        float absY = Mathf.Abs(vel.y);
        float minY = Mathf.Tan(minAngleRadians) * absX;
        
        if (absY < minY || absY < minVerticalVelocity)
        {
            float newY = Mathf.Max(minY, minVerticalVelocity);
            vel.y = vel.y >= 0 ? newY : -newY;
        }
        
        // Maintain constant speed using squared magnitude (faster than normalize)
        float currentSpeedSq = vel.sqrMagnitude;
        if (Mathf.Abs(currentSpeedSq - speedSquared) > 0.1f)
        {
            vel = vel.normalized * speed;
            rb.linearVelocity = vel;
        }
    }
    
    public void Launch()
    {
        isLaunched = true;
        Vector2 launchDirection = new Vector2(0.5f, 1f).normalized;
        rb.linearVelocity = launchDirection * speed;
    }
    
    public void ResetBall()
    {
        if (rb != null)
        {
            isLaunched = false;
            rb.linearVelocity = Vector2.zero;
            transform.position = startPosition;
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject hitObject = collision.gameObject;
        
        // Use contact buffer to avoid allocation
        int contactCount = collision.GetContacts(contactBuffer);
        if (contactCount == 0) return;
        
        Vector2 contactPoint = contactBuffer[0].point;
        
        // Special paddle reflection based on hit position
        PaddleController paddle = hitObject.GetComponent<PaddleController>();
        if (paddle != null)
        {
            float paddleWidth = paddle.paddleHalfWidth * 2f;
            float hitX = transform.position.x - collision.transform.position.x;
            float normalizedHitX = Mathf.Clamp(hitX / paddleWidth, -0.75f, 0.75f);
            
            Vector2 newDirection = new Vector2(normalizedHitX * 2f, 1f).normalized;
            rb.linearVelocity = newDirection * speed;
            
            if (juiceEffects != null)
            {
                juiceEffects.OnPaddleHit(contactPoint);
            }
        }
        // Wall collision optimization
        else if (hitObject.layer == wallLayer || hitObject.CompareTag("Wall"))
        {
            Vector2 vel = rb.linearVelocity;
            
            if (Mathf.Abs(vel.y) < minVerticalVelocity)
            {
                float newY = Random.Range(minVerticalVelocity, minVerticalVelocity * 2f);
                vel.y = vel.y >= 0 ? newY : -newY;
                vel = vel.normalized * speed;
                rb.linearVelocity = vel;
            }
            
            if (juiceEffects != null)
            {
                juiceEffects.OnWallHit(contactPoint);
            }
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == killZoneLayer || other.CompareTag("KillZone"))
        {
            if (gameManager != null)
            {
                gameManager.OnBallLost();
                Destroy(gameObject);
            }
        }
    }
    
    public void SetReferences(GameManager gm, JuiceEffects je)
    {
        gameManager = gm;
        juiceEffects = je;
    }
    }
}
