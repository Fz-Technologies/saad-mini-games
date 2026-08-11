using UnityEngine;

namespace AnimalStack
{
    /// <summary>
    /// Add this to your platform GameObject to ensure optimal stacking physics
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlatformSetup : MonoBehaviour
    {
        void Start()
        {
            // Ensure platform has optimal settings
            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            
            // Create high-friction material for platform
            PhysicsMaterial2D platformMaterial = new PhysicsMaterial2D("PlatformMaterial");
            platformMaterial.friction = 1.0f; // Maximum friction
            platformMaterial.bounciness = 0.0f; // No bounce
            
            collider.sharedMaterial = platformMaterial;
            
            // Make sure it's static (not affected by physics)
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            
            rb.bodyType = RigidbodyType2D.Static; // Platform never moves
            
            Debug.Log("[PlatformSetup] Platform configured with maximum friction for stable stacking!");
        }
    }
}
