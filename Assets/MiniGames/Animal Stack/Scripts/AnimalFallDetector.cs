using UnityEngine;

namespace AnimalStack
{
    public class AnimalFallDetector : MonoBehaviour
    {
        private bool hasLanded = false;
        private bool hasFallen = false;
        private float fallOffsetBelowPlatform = 2f; // How far below platform = game over
        private float landingTimer = 0f;
        private float landingDelay = 1.0f; // Increased delay to ensure proper settling
        
        private Rigidbody2D rb;
        private Transform platform;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            
            // Find the platform
            GameObject platformObj = GameObject.Find("PhysicsPlatform");
            if (platformObj != null)
            {
                platform = platformObj.transform;
            }
        }
        
        void Update()
        {
            // Check if animal fell off the platform (relative to platform position)
            float fallThreshold = -5f; // Default if platform not found
            
            if (platform != null)
            {
                // Fall threshold is relative to platform position
                fallThreshold = platform.position.y - fallOffsetBelowPlatform;
            }
            
            if (transform.position.y < fallThreshold && !hasFallen)
            {
                hasFallen = true;
                GameManager.Instance.OnAnimalFellOff();
                Destroy(gameObject, 1f);
            }
            
            // Check if animal has landed and stopped moving
            if (!hasLanded && rb != null)
            {
                // Check if velocity is very low (animal has settled)
                if (rb.linearVelocity.magnitude < 0.1f && Mathf.Abs(rb.angularVelocity) < 0.05f)
                {
                    landingTimer += Time.deltaTime;
                    
                    if (landingTimer >= landingDelay)
                    {
                        hasLanded = true;
                        
                        // STABILIZE: Freeze rotation once settled to prevent tipping
                        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                        
                        // Reduce mass slightly to make it less likely to push others off
                        rb.mass = 0.8f;
                        
                        GameManager.Instance.OnAnimalLanded();
                    }
                }
                else
                {
                    landingTimer = 0f;
                }
            }
        }
    }
}
