using UnityEngine;

namespace FruitMerge
{
    /// <summary>
    /// Individual fruit behavior - handles physics, merging, and visuals
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Fruit : MonoBehaviour
    {
        public FruitData fruitData;
        public bool canMerge = false; // Prevent merging until fruit has settled
        
        private Rigidbody2D rb;
        private CircleCollider2D circleCollider;
        private SpriteRenderer spriteRenderer;
        private bool hasBeenMerged = false;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            circleCollider = GetComponent<CircleCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        public void Initialize(FruitData data, bool isKinematic = false)
        {
            fruitData = data;
            
            // Setup sprite
            if (spriteRenderer != null && data.fruitSprite != null)
            {
                spriteRenderer.sprite = data.fruitSprite;
            }
            
            // Setup physics
            if (rb != null)
            {
                rb.isKinematic = isKinematic;
                rb.gravityScale = 2.5f; // Increased gravity for faster falling
                rb.mass = 1f;
                rb.linearDamping = 0.5f; // Add some air resistance
                rb.angularDamping = 0.5f;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Prevent rotation
            }
            
            // Collider radius is manually set on each prefab variant
            
            // Create physics material for bouncing
            PhysicsMaterial2D bouncyMaterial = new PhysicsMaterial2D("Bouncy");
            bouncyMaterial.bounciness = 0.3f; // Moderate bounce
            bouncyMaterial.friction = 0.4f; // Some friction to slow down rolling
            
            if (circleCollider != null)
            {
                circleCollider.sharedMaterial = bouncyMaterial;
            }
            
            // Keep sprite at native size - don't scale it
            // The collider size should be adjusted in the prefab to match the sprite's natural size
            
            // Disable merging initially
            canMerge = false;
            
            // Enable merging after a short delay (0.3 seconds after drop)
            if (!isKinematic)
            {
                Invoke(nameof(EnableMerging), 0.3f);
            }
        }
        
        private void EnableMerging()
        {
            canMerge = true;
        }
        
        /// <summary>
        /// Drop the fruit (enable physics)
        /// </summary>
        public void Drop()
        {
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.gravityScale = 2.5f; // Strong gravity
            }
            
            // Enable merging after short delay
            Invoke(nameof(EnableMerging), 0.5f);
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryMerge(collision);
        }
        
        private void OnCollisionStay2D(Collision2D collision)
        {
            // Keep checking for merge opportunities while in contact
            TryMerge(collision);
        }
        
        private void TryMerge(Collision2D collision)
        {
            // Check if we hit another fruit
            Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();
            
            if (otherFruit == null) return;
            if (hasBeenMerged || otherFruit.hasBeenMerged) return;
            if (!canMerge || !otherFruit.canMerge) return;
            
            // Check if same fruit type
            if (fruitData.fruitLevel != otherFruit.fruitData.fruitLevel) return;
            
            // Check if watermelon (can't merge watermelons)
            if (fruitData.nextFruit == null) return;
            
            // Only one fruit should handle the merge (the one with lower instanceID)
            if (GetInstanceID() > otherFruit.GetInstanceID()) return;
            
            // Mark both as merged
            hasBeenMerged = true;
            otherFruit.hasBeenMerged = true;
            
            // Calculate merge position (midpoint)
            Vector3 mergePosition = (transform.position + otherFruit.transform.position) / 2f;
            
            // Get fruit color from FruitData
            Color fruitColor = fruitData.particleColor;
            
            // Trigger particle effect with fruit color
            FruitParticleManager.PlayMergeEffect(mergePosition, fruitColor);
            
            // Notify game manager to create new fruit
            FruitMergeGameManager manager = FindObjectOfType<FruitMergeGameManager>();
            if (manager != null)
            {
                manager.OnFruitsMerged(this, otherFruit, mergePosition);
            }
            
            // Destroy both fruits
            Destroy(gameObject);
            Destroy(otherFruit.gameObject);
        }
    }
}
