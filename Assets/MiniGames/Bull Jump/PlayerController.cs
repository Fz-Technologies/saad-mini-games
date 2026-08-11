using UnityEngine;

namespace BullJump
{
public class PlayerController : MonoBehaviour
{
    public bool isBluePlayer = true;
    public float jumpForce = 20f;
    public float respawnDelay = 2f;
    public bool isControlledByAI = false;
    public Sprite jumpSprite;
    public Sprite normalSprite;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded = false;
    private bool isAlive = true;
    private Vector3 startPosition;
    private bool hasJumpedForCurrentAnimal = false;
    
    public bool IsGrounded => isGrounded;
    public bool IsAlive => isAlive;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.gravityScale = 3f;
        startPosition = transform.position;
        
        // Store the current sprite as normal sprite
        if (normalSprite == null && spriteRenderer != null)
        {
            normalSprite = spriteRenderer.sprite;
        }
    }
    
    void Update()
    {
        if (isAlive && !isControlledByAI)
        {
            HandleTouchInput();
        }
    }
    
    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began && isGrounded)
            {
                // Red player can jump anywhere on screen
                if (!isBluePlayer)
                {
                    Jump();
                }
                // Blue player uses right half of screen (but is usually AI controlled)
                else if (isBluePlayer && touch.position.x > Screen.width / 2f)
                {
                    Jump();
                }
            }
        }
        
        // For testing in editor with mouse
        if (Input.GetMouseButtonDown(0) && isGrounded)
        {
            // Red player can jump anywhere on screen
            if (!isBluePlayer)
            {
                Jump();
            }
            // Blue player uses right half of screen
            else if (isBluePlayer && Input.mousePosition.x > Screen.width / 2f)
            {
                Jump();
            }
        }
    }
    
    public void Jump()
    {
        if (!isGrounded || !isAlive) return;
        
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        hasJumpedForCurrentAnimal = true;
        
        // Play jump sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayJump();
        }
        
        // Change sprite to jump sprite
        if (spriteRenderer != null && jumpSprite != null)
        {
            spriteRenderer.sprite = jumpSprite;
        }
    }
    
    public void ResetJumpFlag()
    {
        hasJumpedForCurrentAnimal = false;
    }
    
    public bool HasJumped()
    {
        return hasJumpedForCurrentAnimal;
    }
    
    public void HitByAnimal(Vector2 direction, float force)
    {
        if (!isAlive) return;
        
        isAlive = false;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = direction * force;
        rb.AddTorque(Random.Range(-500f, 500f));
        
        Invoke("Respawn", respawnDelay);
    }
    
    void Respawn()
    {
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        isAlive = true;
        isGrounded = true;
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            
            // Play landing sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayLanding();
            }
            
            // Change sprite back to normal when landing
            if (spriteRenderer != null && normalSprite != null)
            {
                spriteRenderer.sprite = normalSprite;
            }
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
}
