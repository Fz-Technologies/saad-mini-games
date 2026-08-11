using UnityEngine;

public class FixPlayerFalling
{
    public static void Execute()
    {
        Debug.Log("=== FIXING PLAYER FALLING ISSUE ===");
        
        // FIX 1: Make sure ground tiles have proper colliders (NOT triggers)
        for (int i = 1; i <= 3; i++)
        {
            GameObject groundTile = GameObject.Find("GroundTile" + i);
            if (groundTile != null)
            {
                BoxCollider2D collider = groundTile.GetComponent<BoxCollider2D>();
                if (collider != null)
                {
                    collider.isTrigger = false; // MUST be solid, not trigger
                    collider.size = new Vector2(10f, 1f); // Match the scale
                    Debug.Log($"✓ GroundTile{i} collider set to SOLID (not trigger)");
                }
                
                // Make sure it's on Ground layer
                groundTile.layer = LayerMask.NameToLayer("Ground");
                
                // Make sure position is correct
                if (i == 1) groundTile.transform.position = new Vector3(-10f, -1f, 0f);
                if (i == 2) groundTile.transform.position = new Vector3(0f, -1f, 0f);
                if (i == 3) groundTile.transform.position = new Vector3(10f, -1f, 0f);
            }
        }
        
        // FIX 2: Make sure Player has proper collider
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            BoxCollider2D playerCollider = player.GetComponent<BoxCollider2D>();
            if (playerCollider != null)
            {
                playerCollider.isTrigger = false; // Player collider should be solid
                playerCollider.size = new Vector2(0.9f, 0.9f);
                playerCollider.offset = Vector2.zero;
                Debug.Log("✓ Player collider set to SOLID");
            }
            
            // Make sure Rigidbody2D is configured correctly
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 3f;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                Debug.Log("✓ Player Rigidbody2D configured");
            }
            
            // Position player above ground
            player.transform.position = new Vector3(-5f, 0.5f, 0f);
            Debug.Log("✓ Player positioned at (-5, 0.5, 0)");
        }
        
        // FIX 3: Configure Physics 2D collision matrix
        // Make sure Ground layer (6) collides with Default layer (0)
        Physics2D.IgnoreLayerCollision(0, 6, false); // Default and Ground SHOULD collide
        Debug.Log("✓ Physics collision enabled between Default and Ground layers");
        
        // FIX 4: Make sure GroundCheck is positioned correctly
        GameObject groundCheck = GameObject.Find("GroundCheck");
        if (groundCheck != null)
        {
            groundCheck.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            Debug.Log("✓ GroundCheck positioned correctly");
        }
        
        Debug.Log("=== ALL FIXES APPLIED ===");
        Debug.Log("Player should now land on ground!");
        Debug.Log("Ground tiles are SOLID (not triggers)");
        Debug.Log("Player collider is SOLID (not trigger)");
    }
}
