namespace MiniGame_BrickBreaker
{
    using UnityEngine;

    public class PaddleController : MonoBehaviour
    {
        [Header("Paddle Settings")]
        public float speed = 10f;
        public float paddleHalfWidth = 1.5f;
        
        [Header("Boundaries")]
        public bool autoCalculateBoundaries = true;
        public float leftBoundary = -12f;
        public float rightBoundary = 12f;
        
        [Header("Particle Effects")]
        public GameObject ballHitEffectPrefab;
    
    private Rigidbody2D rb;
    private Camera mainCamera;
    private bool mouseHasMoved = false;
    
    // Cached values for optimization
    private float leftClamp;
    private float rightClamp;
    private Vector2 newPosition;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        
        if (autoCalculateBoundaries && mainCamera != null)
        {
            float cameraHeight = mainCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * mainCamera.aspect;
            
            leftBoundary = -cameraWidth / 2f;
            rightBoundary = cameraWidth / 2f;
            
            Debug.Log($"Paddle boundaries: Left={leftBoundary}, Right={rightBoundary}");
        }
        
        // Pre-calculate clamp values
        leftClamp = leftBoundary + paddleHalfWidth;
        rightClamp = rightBoundary - paddleHalfWidth;
    }
    
    void Update()
    {
        HandleInput();
    }
    
    void HandleInput()
    {
        float targetX = transform.position.x;
        
        // Mouse/Touch input - only move if mouse button is held down
        if (Input.GetMouseButton(0))
        {
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            targetX = mouseWorldPos.x;
            mouseHasMoved = true;
        }
        
        // Keyboard input (overrides mouse if keys are pressed)
        float horizontalInput = Input.GetAxis("Horizontal");
        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            targetX = transform.position.x + horizontalInput * speed * Time.deltaTime;
            mouseHasMoved = false;
        }
        
        // Clamp position to boundaries
        targetX = Mathf.Clamp(targetX, leftClamp, rightClamp);
        
        // Move paddle
        if (rb != null)
        {
            newPosition.x = targetX;
            newPosition.y = transform.position.y;
            rb.MovePosition(newPosition);
        }
        else
        {
            transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        BallController ballController = collision.gameObject.GetComponent<BallController>();
        if (ballController != null)
        {
            // MASSIVELY INCREASED particle effects for extreme juice!
            Vector3 hitPosition = collision.contacts[0].point;
            Color dustColor = new Color(1f, 1f, 1f, 0.8f);
            Color goldColor = new Color(1f, 0.9f, 0.3f);
            
            // Triple the particles!
            SimpleParticleSpawner.CreateTinyDustPuff(hitPosition, dustColor, 70);
            SimpleParticleSpawner.CreateDustParticles(hitPosition, dustColor, 50, 0.04f);
            SimpleParticleSpawner.CreateSparkParticles(hitPosition, goldColor, 60, 0.03f);
            SimpleParticleSpawner.CreateSparkParticles(hitPosition, Color.white, 40, 0.02f);
        }
    }
    }
}
