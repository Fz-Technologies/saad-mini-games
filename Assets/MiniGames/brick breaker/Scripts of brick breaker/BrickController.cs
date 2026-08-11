namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using System.Collections;

    public enum BrickType
    {
        Normal,      // Green, 1 HP, 10 points
        Medium,      // Yellow, 2 HP, 20 points
        Hard,        // Orange, 3 HP, 30 points
        Unbreakable, // Dark Grey, infinite HP, 0 points
        Explosive,   // Red, 1 HP, 50 points, destroys nearby bricks
        DuplicateBall // Blue, 1 HP, 15 points, duplicates the ball
    }

    public class BrickController : MonoBehaviour
    {
        [Header("Brick Properties")]
        public BrickType brickType = BrickType.Normal;
        
        [Header("Brick Sprites")]
        public Sprite normalSprite;
        public Sprite mediumSprite;
        public Sprite hardSprite;
        public Sprite unbreakableSprite;
        public Sprite explosiveSprite;
        public Sprite duplicateBallSprite;
        
        [Header("Particle Effects")]
        public GameObject hitEffectPrefab; // Light hit effect
        public GameObject destroyEffectPrefab; // Destruction effect
        public GameObject explosionEffectPrefab; // For explosive bricks
        public GameObject duplicateEffectPrefab; // For duplicate ball bricks
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private JuiceEffects juiceEffects;
    
    private int maxHealth;
    private int currentHealth;
    private int pointValue;
    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    
    // Color definitions
    private Color normalColor = new Color(0f, 0.8f, 0.27f, 1f);           // Green #00CC44
    private Color mediumColorFull = new Color(1f, 0.87f, 0f, 1f);         // Yellow #FFDD00
    private Color mediumColorDamaged = new Color(0.67f, 0.53f, 0f, 1f);   // Dark Yellow #AA8800
    private Color hardColor3HP = new Color(1f, 0.4f, 0f, 1f);             // Orange #FF6600
    private Color hardColor2HP = new Color(0.8f, 0.27f, 0f, 1f);          // Dark Orange #CC4400
    private Color hardColor1HP = new Color(0.53f, 0.13f, 0f, 1f);         // Dark Red #882200
    private Color unbreakableColor = new Color(0.33f, 0.33f, 0.33f, 1f); // Dark Grey #555555
    private Color explosiveColor = new Color(1f, 0f, 0f, 1f);             // Bright Red #FF0000
    private Color duplicateBallColor = new Color(0f, 0.5f, 1f, 1f);       // Blue #0080FF
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
    }
    
    void Start()
    {
        // Spawn animation
        StartCoroutine(SpawnAnimation());
    }
    
    IEnumerator SpawnAnimation()
    {
        transform.localScale = Vector3.zero;
        float elapsed = 0f;
        float duration = 0.3f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Elastic ease out
            float scale = Mathf.Sin(t * Mathf.PI * 0.5f);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    public void Initialize(BrickType type)
    {
        brickType = type;
        
        // Load sprites if not assigned
        if (normalSprite == null) LoadSprites();
        
        switch (brickType)
        {
            case BrickType.Normal:
                maxHealth = 1;
                currentHealth = 1;
                pointValue = 10;
                if (normalSprite != null) spriteRenderer.sprite = normalSprite;
                else spriteRenderer.color = normalColor;
                break;
                
            case BrickType.Medium:
                maxHealth = 2;
                currentHealth = 2;
                pointValue = 20;
                if (mediumSprite != null) spriteRenderer.sprite = mediumSprite;
                else spriteRenderer.color = mediumColorFull;
                break;
                
            case BrickType.Hard:
                maxHealth = 3;
                currentHealth = 3;
                pointValue = 30;
                if (hardSprite != null) spriteRenderer.sprite = hardSprite;
                else spriteRenderer.color = hardColor3HP;
                break;
                
            case BrickType.Unbreakable:
                maxHealth = 999;
                currentHealth = 999;
                pointValue = 0;
                if (unbreakableSprite != null) spriteRenderer.sprite = unbreakableSprite;
                else spriteRenderer.color = unbreakableColor;
                break;
                
            case BrickType.Explosive:
                maxHealth = 1;
                currentHealth = 1;
                pointValue = 50;
                if (explosiveSprite != null) spriteRenderer.sprite = explosiveSprite;
                else spriteRenderer.color = explosiveColor;
                break;
                
            case BrickType.DuplicateBall:
                maxHealth = 1;
                currentHealth = 1;
                pointValue = 15;
                if (duplicateBallSprite != null) spriteRenderer.sprite = duplicateBallSprite;
                else spriteRenderer.color = duplicateBallColor;
                break;
        }
    }
    
    void LoadSprites()
    {
        normalSprite = Resources.Load<Sprite>("Sprites/NormalBrick");
        mediumSprite = Resources.Load<Sprite>("Sprites/MediumBrick");
        hardSprite = Resources.Load<Sprite>("Sprites/HardBrick");
        unbreakableSprite = Resources.Load<Sprite>("Sprites/UnbreakableBrick");
        explosiveSprite = Resources.Load<Sprite>("Sprites/ExplosiveBrick");
        duplicateBallSprite = Resources.Load<Sprite>("Sprites/DuplicateBallBrick");
    }
    
        void OnCollisionEnter2D(Collision2D collision)
        {
            BallController ballController = collision.gameObject.GetComponent<BallController>();
            if (ballController != null)
            {
                TakeHit();
            }
        }
        
        public void SetReferences(GameManager gm, WaveManager wm, JuiceEffects je)
        {
            gameManager = gm;
            waveManager = wm;
            juiceEffects = je;
        }
    
    public void TakeHit()
    {
        if (brickType == BrickType.Unbreakable)
        {
            // Play hit effect for unbreakable brick
            PlayHitEffect();
            StartCoroutine(HitPulseAnimation());
            
            if (juiceEffects != null)
            {
                juiceEffects.OnBrickHit(transform.position, false, brickType);
            }
            return; // Unbreakable bricks don't take damage
        }
        
        currentHealth--;
        
        // Play hit effect when damaged but not destroyed
        if (currentHealth > 0)
        {
            PlayHitEffect();
            StartCoroutine(HitPulseAnimation());
            
            if (juiceEffects != null)
            {
                juiceEffects.OnBrickHit(transform.position, false, brickType);
            }
        }
        
        // Update color based on remaining health
        UpdateColor();
        
        if (currentHealth <= 0)
        {
            DestroyBrick();
        }
    }
    
    IEnumerator HitPulseAnimation()
    {
        float elapsed = 0f;
        float duration = 0.15f;
        Vector3 targetScale = originalScale * 1.2f;
        
        // Scale up
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (duration / 2f);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        // Scale back down
        elapsed = 0f;
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (duration / 2f);
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    void UpdateColor()
    {
        // If using sprites, apply a lighter tint to show damage
        // If not using sprites, change to darker colors
        bool usingSprites = (brickType == BrickType.Normal && normalSprite != null) ||
                           (brickType == BrickType.Medium && mediumSprite != null) ||
                           (brickType == BrickType.Hard && hardSprite != null);
        
        switch (brickType)
        {
            case BrickType.Medium:
                if (currentHealth == 1)
                {
                    if (usingSprites)
                    {
                        // Lighten the sprite by tinting it lighter
                        spriteRenderer.color = new Color(1f, 1f, 1f, 0.7f); // Slightly transparent/lighter
                    }
                    else
                    {
                        spriteRenderer.color = mediumColorDamaged;
                    }
                }
                break;
                
            case BrickType.Hard:
                if (currentHealth == 2)
                {
                    if (usingSprites)
                    {
                        // Lighten the sprite
                        spriteRenderer.color = new Color(1f, 1f, 1f, 0.85f);
                    }
                    else
                    {
                        spriteRenderer.color = hardColor2HP;
                    }
                }
                else if (currentHealth == 1)
                {
                    if (usingSprites)
                    {
                        // Lighten the sprite more
                        spriteRenderer.color = new Color(1f, 1f, 1f, 0.6f);
                    }
                    else
                    {
                        spriteRenderer.color = hardColor1HP;
                    }
                }
                break;
        }
    }
    
    void DestroyBrick()
    {
        // Notify juice effects with brick type
        if (juiceEffects != null)
        {
            juiceEffects.OnBrickHit(transform.position, true, brickType);
        }
        
        // Handle explosive bricks
        if (brickType == BrickType.Explosive)
        {
            PlayExplosionEffect();
            ExplodeNearbyBricks();
            
            if (juiceEffects != null)
            {
                juiceEffects.OnExplosion(transform.position);
            }
        }
        // Handle duplicate ball bricks
        else if (brickType == BrickType.DuplicateBall)
        {
            PlayDuplicateEffect();
            DuplicateBall();
        }
        else
        {
            // Play normal destroy effect
            PlayDestroyEffect();
        }
        
        // Notify GameManager
        if (gameManager != null)
        {
            gameManager.OnBrickDestroyed(pointValue);
        }
        
        // Destroy animation
        StartCoroutine(DestroyAnimation());
    }
    
    IEnumerator DestroyAnimation()
    {
        float elapsed = 0f;
        float duration = 0.2f;
        Vector3 startScale = transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            // Fade out
            Color color = spriteRenderer.color;
            color.a = 1f - t;
            spriteRenderer.color = color;
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
    
    void PlayHitEffect()
    {
        // REDUCED particles to fix lag (was 135 total, now 40 total)
        Color particleColor = spriteRenderer.color;
        particleColor.a = 0.7f;
        SimpleParticleSpawner.CreateTinyDustPuff(transform.position, particleColor, 15);
        SimpleParticleSpawner.CreateDustParticles(transform.position, particleColor, 15, 0.05f);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, particleColor, 10, 0.03f);
    }
    
    void PlayDestroyEffect()
    {
        // REDUCED destruction particles (was 330 total, now 80 total)
        Color particleColor = spriteRenderer.color;
        SimpleParticleSpawner.CreateDustParticles(transform.position, particleColor, 30, 0.08f);
        SimpleParticleSpawner.CreateDustParticles(transform.position, particleColor, 20, 0.05f);
        SimpleParticleSpawner.CreateTinyDustPuff(transform.position, particleColor, 20);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, particleColor, 10, 0.04f);
    }
    
    void PlayExplosionEffect()
    {
        // REDUCED explosion particles (was 540 total, now 100 total)
        Color explosionColor = new Color(1f, 0.5f, 0f, 1f);
        Color darkExplosion = new Color(0.8f, 0.3f, 0f, 1f);
        SimpleParticleSpawner.CreateDustParticles(transform.position, explosionColor, 30, 0.1f);
        SimpleParticleSpawner.CreateDustParticles(transform.position, darkExplosion, 25, 0.08f);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, Color.yellow, 25, 0.05f);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, Color.red, 20, 0.06f);
    }
    
    void PlayDuplicateEffect()
    {
        // REDUCED blue sparkly effect (was 315 total, now 80 total)
        Color blueColor = new Color(0.3f, 0.7f, 1f, 1f);
        Color lightBlue = new Color(0.6f, 0.9f, 1f, 1f);
        Color cyan = new Color(0f, 1f, 1f, 1f);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, blueColor, 25, 0.06f);
        SimpleParticleSpawner.CreateSparkParticles(transform.position, cyan, 20, 0.05f);
        SimpleParticleSpawner.CreateDustParticles(transform.position, lightBlue, 20, 0.05f);
        SimpleParticleSpawner.CreateTinyDustPuff(transform.position, blueColor, 15);
    }
    
        private bool isExploding = false; // Prevent chain explosion infinite loop
        
        void ExplodeNearbyBricks()
        {
            // Prevent infinite recursion from chain explosions
            if (isExploding) return;
            isExploding = true;
            
            // Find all bricks within explosion radius
            float explosionRadius = 1.6f;
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            
            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.gameObject != gameObject && hitCollider.gameObject != null)
                {
                    BrickController brick = hitCollider.GetComponent<BrickController>();
                    if (brick != null && brick.brickType != BrickType.Unbreakable && !brick.isExploding)
                    {
                        // For explosive bricks hit by explosion, destroy them instantly without triggering their own explosion
                        if (brick.brickType == BrickType.Explosive)
                        {
                            brick.isExploding = true; // Mark to prevent chain reaction
                            brick.currentHealth = 0;
                            // Just destroy without calling TakeHit() to prevent recursion
                            if (brick.juiceEffects != null)
                            {
                                brick.juiceEffects.OnBrickHit(brick.transform.position, true, brick.brickType);
                            }
                            if (brick.gameManager != null)
                            {
                                brick.gameManager.OnBrickDestroyed(brick.pointValue);
                            }
                            brick.PlayDestroyEffect(); // Show particles but don't explode
                            Destroy(brick.gameObject);
                        }
                        else
                        {
                            // Normal bricks just take damage
                            brick.TakeHit();
                        }
                    }
                }
            }
        }
    
        void DuplicateBall()
        {
            // Find the ball that hit this brick
            BallController[] balls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
            if (balls.Length > 0 && gameManager != null)
            {
                // Use the ball prefab instead of cloning the active ball
                GameObject ballPrefab = gameManager.ballPrefab;
                
                if (ballPrefab != null)
                {
                    // Spawn new ball far away from bricks to avoid immediate collisions
                    Vector3 spawnPos = new Vector3(0f, -4f, 0f); // Spawn near paddle area
                    
                    // Instantiate from prefab (clean state)
                    GameObject newBall = Instantiate(ballPrefab, spawnPos, Quaternion.identity);
                    
                    // Get the ball controller and rigidbody
                    BallController newBallController = newBall.GetComponent<BallController>();
                    Rigidbody2D newRb = newBall.GetComponent<Rigidbody2D>();
                    
                    if (newRb != null && newBallController != null)
                    {
                        // Set references for the new ball
                        newBallController.SetReferences(gameManager, juiceEffects);
                        
                        // Ensure clean state
                        newRb.linearVelocity = Vector2.zero;
                        
                        // Launch in a random upward direction after a tiny delay
                        float randomAngle = Random.Range(-45f, 45f);
                        Vector2 newDirection = Quaternion.Euler(0, 0, randomAngle) * Vector2.up;
                        newDirection = newDirection.normalized;
                        
                        // Set velocity directly
                        newRb.linearVelocity = newDirection * newBallController.speed;
                        
                        Debug.Log($"Ball duplicated from prefab! New ball spawned at {spawnPos} with direction {newDirection}");
                    }
                    
                    // Increase lives when ball is duplicated
                    gameManager.OnBallDuplicated();
                }
                else
                {
                    Debug.LogError("Ball prefab not found! Cannot duplicate ball.");
                }
            }
        }
    }
}
